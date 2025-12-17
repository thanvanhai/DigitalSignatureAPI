using DigitalSignatureAPI.Data;
using DigitalSignatureAPI.Models.DTOs;
using DigitalSignatureAPI.Models.Entities;
using DigitalSignatureAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DigitalSignatureAPI.Services.Implementations
{
    public class WorkflowService : IWorkflowService
    {
        private readonly AppDbContext _context;

        public WorkflowService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<WorkflowResponse>> CreateWorkflowAsync(CreateWorkflowRequest request, int userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var document = await _context.Documents.FindAsync(request.DocumentId);
                if (document == null || document.DeletedAt != null)
                    return ApiResponse<WorkflowResponse>.ErrorResponse("Document not found");

                var workflow = new SignatureWorkflow
                {
                    DocumentId = request.DocumentId,
                    WorkflowName = request.WorkflowName,
                    WorkflowType = request.WorkflowType,
                    Status = "pending",
                    CurrentStep = 1,
                    TotalSteps = request.Signers.Count,
                    CreatedBy = userId,
                    Deadline = request.Deadline,
                    Notes = request.Notes,
                    CreatedAt = DateTime.UtcNow
                };

                _context.SignatureWorkflows.Add(workflow);
                await _context.SaveChangesAsync();

                foreach (var signerReq in request.Signers)
                {
                    var signer = new WorkflowSigner
                    {
                        WorkflowId = workflow.Id,
                        UserId = signerReq.UserId,
                        UserName = signerReq.UserName,
                        UserEmail = signerReq.UserEmail,
                        StepOrder = signerReq.StepOrder,
                        ActionType = signerReq.ActionType,
                        Status = "pending",
                        SignatureProvider = signerReq.SignatureProvider,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.WorkflowSigners.Add(signer);
                }

                await _context.SaveChangesAsync();

                var history = new WorkflowHistory
                {
                    WorkflowId = workflow.Id,
                    UserId = userId,
                    Action = "created",
                    ActionDescription = $"Workflow '{workflow.WorkflowName}' created",
                    NewStatus = "pending",
                    CreatedAt = DateTime.UtcNow
                };
                _context.WorkflowHistory.Add(history);
                await _context.SaveChangesAsync();

                document.Status = "pending";
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var response = await GetWorkflowByIdAsync(workflow.Id);
                return response;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ApiResponse<WorkflowResponse>.ErrorResponse($"Error creating workflow: {ex.Message}");
            }
        }

        public async Task<ApiResponse<WorkflowResponse>> GetWorkflowByIdAsync(int id)
        {
            try
            {
                var workflow = await _context.SignatureWorkflows
                    .Include(w => w.Signers)
                    .FirstOrDefaultAsync(w => w.Id == id);

                if (workflow == null)
                    return ApiResponse<WorkflowResponse>.ErrorResponse("Workflow not found");

                var response = MapToWorkflowResponse(workflow);
                return ApiResponse<WorkflowResponse>.SuccessResponse(response);
            }
            catch (Exception ex)
            {
                return ApiResponse<WorkflowResponse>.ErrorResponse($"Error retrieving workflow: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<WorkflowResponse>>> GetWorkflowsByDocumentIdAsync(int documentId)
        {
            try
            {
                var workflows = await _context.SignatureWorkflows
                    .Include(w => w.Signers)
                    .Where(w => w.DocumentId == documentId)
                    .OrderByDescending(w => w.CreatedAt)
                    .ToListAsync();

                var response = workflows.Select(MapToWorkflowResponse).ToList();
                return ApiResponse<List<WorkflowResponse>>.SuccessResponse(response);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<WorkflowResponse>>.ErrorResponse($"Error retrieving workflows: {ex.Message}");
            }
        }

        public async Task<ApiResponse<PaginatedResponse<WorkflowResponse>>> GetPendingWorkflowsAsync(int userId, int page, int pageSize)
        {
            try
            {
                var query = _context.WorkflowSigners
                    .Where(s => s.UserId == userId && s.Status == "pending")
                    .Select(s => s.WorkflowId)
                    .Distinct();

                var workflowIds = await query.ToListAsync();

                var workflowQuery = _context.SignatureWorkflows
                    .Include(w => w.Signers)
                    .Include(w => w.Document)
                    .Where(w => workflowIds.Contains(w.Id) && w.Status == "in_progress");

                var totalCount = await workflowQuery.CountAsync();
                var workflows = await workflowQuery
                    .OrderBy(w => w.Deadline ?? DateTime.MaxValue)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var data = workflows.Select(MapToWorkflowResponse).ToList();

                var paginatedResponse = new PaginatedResponse<WorkflowResponse>
                {
                    Data = data,
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                    HasPrevious = page > 1,
                    HasNext = page < (int)Math.Ceiling(totalCount / (double)pageSize)
                };

                return ApiResponse<PaginatedResponse<WorkflowResponse>>.SuccessResponse(paginatedResponse);
            }
            catch (Exception ex)
            {
                return ApiResponse<PaginatedResponse<WorkflowResponse>>.ErrorResponse($"Error retrieving pending workflows: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> StartWorkflowAsync(int workflowId, int userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var workflow = await _context.SignatureWorkflows.FindAsync(workflowId);
                if (workflow == null)
                    return ApiResponse<bool>.ErrorResponse("Workflow not found");

                if (workflow.Status != "pending")
                    return ApiResponse<bool>.ErrorResponse("Workflow has already been started");

                workflow.Status = "in_progress";
                workflow.StartedAt = DateTime.UtcNow;
                workflow.UpdatedAt = DateTime.UtcNow;

                var history = new WorkflowHistory
                {
                    WorkflowId = workflowId,
                    UserId = userId,
                    Action = "started",
                    ActionDescription = "Workflow started",
                    OldStatus = "pending",
                    NewStatus = "in_progress",
                    CreatedAt = DateTime.UtcNow
                };
                _context.WorkflowHistory.Add(history);

                var document = await _context.Documents.FindAsync(workflow.DocumentId);
                if (document != null)
                {
                    document.Status = "signing";
                    document.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Workflow started successfully");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ApiResponse<bool>.ErrorResponse($"Error starting workflow: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> SignDocumentAsync(SignDocumentRequest request, int userId, string ipAddress)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var workflow = await _context.SignatureWorkflows
                    .Include(w => w.Signers)
                    .Include(w => w.Document)
                    .FirstOrDefaultAsync(w => w.Id == request.WorkflowId);

                if (workflow == null)
                    return ApiResponse<bool>.ErrorResponse("Workflow not found");

                var signer = workflow.Signers.FirstOrDefault(s => s.Id == request.SignerId && s.UserId == userId);
                if (signer == null)
                    return ApiResponse<bool>.ErrorResponse("Signer not found or unauthorized");

                if (signer.Status != "pending")
                    return ApiResponse<bool>.ErrorResponse("Document has already been signed or rejected");

                if (workflow.WorkflowType == "sequential" && signer.StepOrder != workflow.CurrentStep)
                    return ApiResponse<bool>.ErrorResponse("Not your turn to sign");

                signer.Status = "signed";
                signer.SignedAt = DateTime.UtcNow;
                signer.SignatureData = request.SignatureData;
                signer.Comments = request.Comments;
                signer.UpdatedAt = DateTime.UtcNow;

                var signedDoc = new SignedDocument
                {
                    DocumentId = workflow.DocumentId,
                    WorkflowId = workflow.Id,
                    SignerId = signer.Id,
                    UserId = userId,
                    UserName = signer.UserName,
                    SignatureProvider = request.SignatureProvider,
                    IpAddress = ipAddress,
                    Timestamp = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };
                _context.SignedDocuments.Add(signedDoc);

                var history = new WorkflowHistory
                {
                    WorkflowId = workflow.Id,
                    UserId = userId,
                    UserName = signer.UserName,
                    Action = "signed",
                    ActionDescription = $"{signer.UserName} signed the document",
                    StepOrder = signer.StepOrder,
                    OldStatus = "pending",
                    NewStatus = "signed",
                    IpAddress = ipAddress,
                    CreatedAt = DateTime.UtcNow
                };
                _context.WorkflowHistory.Add(history);

                var allSigned = workflow.Signers.All(s => s.Status == "signed" || s.Id == signer.Id);
                if (allSigned)
                {
                    workflow.Status = "completed";
                    workflow.CompletedAt = DateTime.UtcNow;
                    workflow.Document.Status = "completed";

                    var completionHistory = new WorkflowHistory
                    {
                        WorkflowId = workflow.Id,
                        Action = "completed",
                        ActionDescription = "All signatures completed",
                        OldStatus = "in_progress",
                        NewStatus = "completed",
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.WorkflowHistory.Add(completionHistory);
                }
                else if (workflow.WorkflowType == "sequential")
                {
                    workflow.CurrentStep++;
                }

                workflow.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Document signed successfully");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ApiResponse<bool>.ErrorResponse($"Error signing document: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> RejectDocumentAsync(RejectDocumentRequest request, int userId, string ipAddress)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var workflow = await _context.SignatureWorkflows
                    .Include(w => w.Signers)
                    .Include(w => w.Document)
                    .FirstOrDefaultAsync(w => w.Id == request.WorkflowId);

                if (workflow == null)
                    return ApiResponse<bool>.ErrorResponse("Workflow not found");

                var signer = workflow.Signers.FirstOrDefault(s => s.Id == request.SignerId && s.UserId == userId);
                if (signer == null)
                    return ApiResponse<bool>.ErrorResponse("Signer not found or unauthorized");

                if (signer.Status != "pending")
                    return ApiResponse<bool>.ErrorResponse("Document has already been processed");

                signer.Status = "rejected";
                signer.RejectionReason = request.RejectionReason;
                signer.UpdatedAt = DateTime.UtcNow;

                workflow.Status = "rejected";
                workflow.UpdatedAt = DateTime.UtcNow;
                workflow.Document.Status = "rejected";

                var history = new WorkflowHistory
                {
                    WorkflowId = workflow.Id,
                    UserId = userId,
                    UserName = signer.UserName,
                    Action = "rejected",
                    ActionDescription = $"{signer.UserName} rejected the document: {request.RejectionReason}",
                    StepOrder = signer.StepOrder,
                    OldStatus = workflow.Status,
                    NewStatus = "rejected",
                    IpAddress = ipAddress,
                    CreatedAt = DateTime.UtcNow
                };
                _context.WorkflowHistory.Add(history);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Document rejected successfully");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ApiResponse<bool>.ErrorResponse($"Error rejecting document: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> CancelWorkflowAsync(int workflowId, int userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var workflow = await _context.SignatureWorkflows
                    .Include(w => w.Document)
                    .FirstOrDefaultAsync(w => w.Id == workflowId);

                if (workflow == null)
                    return ApiResponse<bool>.ErrorResponse("Workflow not found");

                if (workflow.Status == "completed" || workflow.Status == "rejected")
                    return ApiResponse<bool>.ErrorResponse("Cannot cancel completed or rejected workflow");

                workflow.Status = "cancelled";
                workflow.UpdatedAt = DateTime.UtcNow;
                workflow.Document.Status = "cancelled";

                var history = new WorkflowHistory
                {
                    WorkflowId = workflowId,
                    UserId = userId,
                    Action = "cancelled",
                    ActionDescription = "Workflow cancelled",
                    OldStatus = workflow.Status,
                    NewStatus = "cancelled",
                    CreatedAt = DateTime.UtcNow
                };
                _context.WorkflowHistory.Add(history);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Workflow cancelled successfully");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ApiResponse<bool>.ErrorResponse($"Error cancelling workflow: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<WorkflowHistoryResponse>>> GetWorkflowHistoryAsync(int workflowId)
        {
            try
            {
                var history = await _context.WorkflowHistory
                    .Where(h => h.WorkflowId == workflowId)
                    .OrderBy(h => h.CreatedAt)
                    .ToListAsync();

                var response = history.Select(h => new WorkflowHistoryResponse
                {
                    Id = h.Id,
                    UserId = h.UserId,
                    UserName = h.UserName,
                    Action = h.Action,
                    ActionDescription = h.ActionDescription,
                    StepOrder = h.StepOrder,
                    OldStatus = h.OldStatus,
                    NewStatus = h.NewStatus,
                    CreatedAt = h.CreatedAt
                }).ToList();

                return ApiResponse<List<WorkflowHistoryResponse>>.SuccessResponse(response);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<WorkflowHistoryResponse>>.ErrorResponse($"Error retrieving workflow history: {ex.Message}");
            }
        }

        private WorkflowResponse MapToWorkflowResponse(SignatureWorkflow workflow)
        {
            return new WorkflowResponse
            {
                Id = workflow.Id,
                DocumentId = workflow.DocumentId,
                WorkflowName = workflow.WorkflowName,
                Status = workflow.Status,
                WorkflowType = workflow.WorkflowType,
                CurrentStep = workflow.CurrentStep,
                TotalSteps = workflow.TotalSteps,
                CreatedBy = workflow.CreatedBy,
                StartedAt = workflow.StartedAt,
                CompletedAt = workflow.CompletedAt,
                Deadline = workflow.Deadline,
                CreatedAt = workflow.CreatedAt,
                Signers = workflow.Signers?.Select(s => new WorkflowSignerResponse
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    UserName = s.UserName,
                    UserEmail = s.UserEmail,
                    StepOrder = s.StepOrder,
                    ActionType = s.ActionType,
                    Status = s.Status,
                    SignatureProvider = s.SignatureProvider,
                    SignedAt = s.SignedAt,
                    Comments = s.Comments
                }).OrderBy(s => s.StepOrder).ToList()
            };
        }
    }
}
