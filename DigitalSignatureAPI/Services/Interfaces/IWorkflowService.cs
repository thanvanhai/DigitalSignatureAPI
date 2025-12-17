using DigitalSignatureAPI.Models.DTOs;

namespace DigitalSignatureAPI.Services.Interfaces
{
    public interface IWorkflowService
    {
        Task<ApiResponse<WorkflowResponse>> CreateWorkflowAsync(CreateWorkflowRequest request, int userId);
        Task<ApiResponse<WorkflowResponse>> GetWorkflowByIdAsync(int id);
        Task<ApiResponse<List<WorkflowResponse>>> GetWorkflowsByDocumentIdAsync(int documentId);
        Task<ApiResponse<PaginatedResponse<WorkflowResponse>>> GetPendingWorkflowsAsync(int userId, int page, int pageSize);
        Task<ApiResponse<bool>> StartWorkflowAsync(int workflowId, int userId);
        Task<ApiResponse<bool>> SignDocumentAsync(SignDocumentRequest request, int userId, string ipAddress);
        Task<ApiResponse<bool>> RejectDocumentAsync(RejectDocumentRequest request, int userId, string ipAddress);
        Task<ApiResponse<bool>> CancelWorkflowAsync(int workflowId, int userId);
        Task<ApiResponse<List<WorkflowHistoryResponse>>> GetWorkflowHistoryAsync(int workflowId);
    }
}
