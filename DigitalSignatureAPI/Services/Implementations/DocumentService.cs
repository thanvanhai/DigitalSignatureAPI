using DigitalSignatureAPI.Data;
using DigitalSignatureAPI.Models.DTOs;
using DigitalSignatureAPI.Models.Entities;
using DigitalSignatureAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DigitalSignatureAPI.Services.Implementations
{
    public class DocumentService : IDocumentService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DocumentService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        /// <summary>
        /// ✅ TẠO DOCUMENT + UPLOAD FILES (nếu có)
        /// </summary>
        public async Task<ApiResponse<DocumentResponse>> CreateDocumentAsync(
    CreateDocumentRequest request, List<IFormFile> files, int userId)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(request.Title))
                    return ApiResponse<DocumentResponse>.ErrorResponse("Tiêu đề không được để trống");

                if (string.IsNullOrWhiteSpace(request.DocumentType))
                    return ApiResponse<DocumentResponse>.ErrorResponse("Loại văn bản không được để trống");

                // Tạo document
                var document = new Document
                {
                    Title = request.Title,
                    Description = request.Description,
                    DocumentNumber = request.DocumentNumber,
                    DocumentType = request.DocumentType,
                    Priority = request.Priority ?? "medium",
                    Department = request.Department,
                    Status = "draft",
                    CreatedBy = userId,
                    Metadata = request.Metadata,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Documents.Add(document);

                // ✅ THÊM LOG TRƯỚC KHI SAVE
                Console.WriteLine("=== SAVING DOCUMENT ===");
                Console.WriteLine($"Title: {document.Title}");
                Console.WriteLine($"CreatedBy: {document.CreatedBy}");
                Console.WriteLine($"DocumentType: {document.DocumentType}");

                await _context.SaveChangesAsync();

                // Upload files (nếu có)
                if (files != null && files.Any())
                {
                    foreach (var file in files)
                    {
                        if (file.Length > 0)
                        {
                            // Validate file size (max 10MB)
                            if (file.Length > 10 * 1024 * 1024)
                            {
                                return ApiResponse<DocumentResponse>.ErrorResponse(
                                    $"File {file.FileName} vượt quá 10MB");
                            }

                            // Validate file type
                            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".xlsx", ".xls" };
                            var extension = Path.GetExtension(file.FileName).ToLower();
                            if (!allowedExtensions.Contains(extension))
                            {
                                return ApiResponse<DocumentResponse>.ErrorResponse(
                                    $"File {file.FileName} không đúng định dạng. Chỉ chấp nhận: PDF, DOC, DOCX, XLS, XLSX");
                            }

                            // Save file
                            var uploadsFolder = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, "uploads", "attachments");
                            Directory.CreateDirectory(uploadsFolder);

                            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
                            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            // Create attachment record
                            var attachment = new DocumentAttachment
                            {
                                DocumentId = document.Id,
                                FileName = file.FileName,
                                FilePath = $"/uploads/attachments/{uniqueFileName}",
                                FileType = file.ContentType,
                                FileSize = file.Length,
                                UploadedBy = userId,
                                CreatedAt = DateTime.UtcNow
                            };

                            _context.DocumentAttachments.Add(attachment);
                        }
                    }

                    // ✅ THÊM LOG TRƯỚC KHI SAVE ATTACHMENTS
                    Console.WriteLine($"=== SAVING {files.Count} ATTACHMENTS ===");
                    await _context.SaveChangesAsync();
                }

                // Load lại document với attachments
                var createdDocument = await _context.Documents
                    .Include(d => d.Attachments)
                    .Include(d => d.Workflows)
                        .ThenInclude(w => w.Signers)
                    .FirstOrDefaultAsync(d => d.Id == document.Id);

                var response = MapToDocumentResponse(createdDocument);
                return ApiResponse<DocumentResponse>.SuccessResponse(response, "Document created successfully");
            }
            catch (DbUpdateException dbEx)
            {
                // ✅ LOG CHI TIẾT LỖI DATABASE
                Console.WriteLine("=== DATABASE UPDATE EXCEPTION ===");
                Console.WriteLine($"Message: {dbEx.Message}");
                Console.WriteLine($"Inner Exception: {dbEx.InnerException?.Message}");
                Console.WriteLine($"Stack Trace: {dbEx.StackTrace}");

                var errorMessage = $"Database error: {dbEx.InnerException?.Message ?? dbEx.Message}";
                return ApiResponse<DocumentResponse>.ErrorResponse(errorMessage);
            }
            catch (Exception ex)
            {
                // ✅ LOG CHI TIẾT LỖI KHÁC
                Console.WriteLine("=== GENERAL EXCEPTION ===");
                Console.WriteLine($"Type: {ex.GetType().Name}");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                return ApiResponse<DocumentResponse>.ErrorResponse($"Error creating document: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        /// <summary>
        /// ✅ LẤY CHI TIẾT DOCUMENT
        /// </summary>
        public async Task<ApiResponse<DocumentResponse>> GetDocumentByIdAsync(int id)
        {
            try
            {
                var document = await _context.Documents
                    .Include(d => d.Attachments)
                    .Include(d => d.Workflows)
                        .ThenInclude(w => w.Signers)
                    .FirstOrDefaultAsync(d => d.Id == id && d.DeletedAt == null);

                if (document == null)
                    return ApiResponse<DocumentResponse>.ErrorResponse("Document not found");

                var response = MapToDocumentResponse(document);
                return ApiResponse<DocumentResponse>.SuccessResponse(response);
            }
            catch (Exception ex)
            {
                return ApiResponse<DocumentResponse>.ErrorResponse($"Error retrieving document: {ex.Message}");
            }
        }

        /// <summary>
        /// ✅ LẤY DANH SÁCH DOCUMENTS (có phân trang + filter)
        /// </summary>
        // <summary>
        /// ✅ LẤY DANH SÁCH DOCUMENTS (có phân trang + filter)
        /// </summary>
        public async Task<ApiResponse<PaginatedResponse<DocumentResponse>>> GetDocumentsAsync(
            int page, int pageSize, string status, string documentType, string department, int? userId)
        {
            try
            {
                var query = _context.Documents
                    .Include(d => d.Attachments)
                    .Where(d => d.DeletedAt == null);

                // Apply filters
                if (!string.IsNullOrEmpty(status))
                    query = query.Where(d => d.Status == status);

                if (!string.IsNullOrEmpty(documentType))
                    query = query.Where(d => d.DocumentType == documentType);

                // ✅ THÊM filter theo department
                if (!string.IsNullOrEmpty(department))
                    query = query.Where(d => d.Department == department);

                if (userId.HasValue)
                    query = query.Where(d => d.CreatedBy == userId.Value);

                var totalCount = await query.CountAsync();
                var documents = await query
                    .OrderByDescending(d => d.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var data = documents.Select(MapToDocumentResponse).ToList();

                var paginatedResponse = new PaginatedResponse<DocumentResponse>
                {
                    Data = data,
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                    HasPrevious = page > 1,
                    HasNext = page < (int)Math.Ceiling(totalCount / (double)pageSize)
                };

                return ApiResponse<PaginatedResponse<DocumentResponse>>.SuccessResponse(paginatedResponse);
            }
            catch (Exception ex)
            {
                return ApiResponse<PaginatedResponse<DocumentResponse>>.ErrorResponse($"Error retrieving documents: {ex.Message}");
            }
        }

        /// <summary>
        /// ✅ UPDATE DOCUMENT + UPLOAD/DELETE FILES
        /// </summary>
        public async Task<ApiResponse<DocumentResponse>> UpdateDocumentAsync(
            int id, UpdateDocumentRequest request, List<IFormFile> files, List<int> deleteAttachmentIds, int userId)
        {
            try
            {
                var document = await _context.Documents
                    .Include(d => d.Attachments)
                    .Include(d => d.Workflows)
                        .ThenInclude(w => w.Signers)
                    .FirstOrDefaultAsync(d => d.Id == id && d.DeletedAt == null);

                if (document == null)
                    return ApiResponse<DocumentResponse>.ErrorResponse("Document not found");

                // Kiểm tra quyền
                if (document.CreatedBy != userId)
                    return ApiResponse<DocumentResponse>.ErrorResponse("Bạn không có quyền chỉnh sửa văn bản này");

                // Kiểm tra trạng thái
                if (document.Status == "completed" || document.Status == "cancelled")
                    return ApiResponse<DocumentResponse>.ErrorResponse(
                        "Không thể chỉnh sửa văn bản đã hoàn thành hoặc đã hủy");

                // Update thông tin
                if (!string.IsNullOrWhiteSpace(request.Title))
                    document.Title = request.Title;
                if (!string.IsNullOrEmpty(request.Description))
                    document.Description = request.Description;
                if (!string.IsNullOrEmpty(request.Status))
                    document.Status = request.Status;
                if (!string.IsNullOrEmpty(request.Priority))
                    document.Priority = request.Priority;
                if (!string.IsNullOrEmpty(request.Department))
                    document.Department = request.Department;
                if (!string.IsNullOrEmpty(request.Metadata))
                    document.Metadata = request.Metadata;

                document.UpdatedAt = DateTime.UtcNow;

                // ✅ Xóa attachments (nếu có)
                if (deleteAttachmentIds != null && deleteAttachmentIds.Any())
                {
                    var attachmentsToDelete = document.Attachments
                        .Where(a => deleteAttachmentIds.Contains(a.Id))
                        .ToList();

                    foreach (var att in attachmentsToDelete)
                    {
                        // Xóa file vật lý
                        var filePath = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath,
                            att.FilePath.TrimStart('/'));
                        if (File.Exists(filePath))
                            File.Delete(filePath);

                        // Xóa record trong DB
                        _context.DocumentAttachments.Remove(att);
                    }
                }

                // ✅ Upload files mới (nếu có)
                if (files != null && files.Any())
                {
                    foreach (var file in files)
                    {
                        if (file.Length > 0)
                        {
                            // Validate file size
                            if (file.Length > 10 * 1024 * 1024)
                            {
                                return ApiResponse<DocumentResponse>.ErrorResponse(
                                    $"File {file.FileName} vượt quá 10MB");
                            }

                            // Validate file type
                            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".xlsx", ".xls" };
                            var extension = Path.GetExtension(file.FileName).ToLower();
                            if (!allowedExtensions.Contains(extension))
                            {
                                return ApiResponse<DocumentResponse>.ErrorResponse(
                                    $"File {file.FileName} không đúng định dạng");
                            }

                            // Save file
                            var uploadsFolder = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath,
                                "uploads", "attachments");
                            Directory.CreateDirectory(uploadsFolder);

                            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
                            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            // Create attachment record
                            var attachment = new DocumentAttachment
                            {
                                DocumentId = document.Id,
                                FileName = file.FileName,
                                FilePath = $"/uploads/attachments/{uniqueFileName}",
                                FileType = file.ContentType,
                                FileSize = file.Length,
                                UploadedBy = userId,
                                CreatedAt = DateTime.UtcNow
                            };

                            _context.DocumentAttachments.Add(attachment);
                        }
                    }
                }

                await _context.SaveChangesAsync();

                var response = MapToDocumentResponse(document);
                return ApiResponse<DocumentResponse>.SuccessResponse(response, "Document updated successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<DocumentResponse>.ErrorResponse($"Error updating document: {ex.Message}");
            }
        }

        /// <summary>
        /// ✅ XÓA DOCUMENT (soft delete)
        /// </summary>
        public async Task<ApiResponse<bool>> DeleteDocumentAsync(int id, int userId)
        {
            try
            {
                var document = await _context.Documents
                    .Include(d => d.Workflows)
                    .FirstOrDefaultAsync(d => d.Id == id && d.DeletedAt == null);

                if (document == null)
                    return ApiResponse<bool>.ErrorResponse("Document not found");

                // Kiểm tra quyền
                if (document.CreatedBy != userId)
                    return ApiResponse<bool>.ErrorResponse("Bạn không có quyền xóa văn bản này");

                // Không cho xóa nếu đang có workflow đang chạy
                if (document.Workflows != null && document.Workflows.Any(w => w.Status == "in_progress"))
                    return ApiResponse<bool>.ErrorResponse(
                        "Không thể xóa văn bản đang có luồng ký đang thực hiện");

                // Soft delete
                document.DeletedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Document deleted successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse($"Error deleting document: {ex.Message}");
            }
        }

        /// <summary>
        /// ✅ UPLOAD FILE RIÊNG (sau khi đã tạo document)
        /// </summary>
        public async Task<ApiResponse<DocumentAttachmentResponse>> UploadAttachmentAsync(
            int documentId, IFormFile file, int userId)
        {
            try
            {
                var document = await _context.Documents.FindAsync(documentId);
                if (document == null || document.DeletedAt != null)
                    return ApiResponse<DocumentAttachmentResponse>.ErrorResponse("Document not found");

                // Validate file size
                if (file.Length > 10 * 1024 * 1024)
                    return ApiResponse<DocumentAttachmentResponse>.ErrorResponse("File vượt quá 10MB");

                // Validate file type
                var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".xlsx", ".xls" };
                var extension = Path.GetExtension(file.FileName).ToLower();
                if (!allowedExtensions.Contains(extension))
                    return ApiResponse<DocumentAttachmentResponse>.ErrorResponse(
                        "File không đúng định dạng. Chỉ chấp nhận: PDF, DOC, DOCX, XLS, XLSX");

                // Save file
                var uploadsFolder = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, "uploads", "attachments");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var attachment = new DocumentAttachment
                {
                    DocumentId = documentId,
                    FileName = file.FileName,
                    FilePath = $"/uploads/attachments/{uniqueFileName}",
                    FileType = file.ContentType,
                    FileSize = file.Length,
                    UploadedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.DocumentAttachments.Add(attachment);
                await _context.SaveChangesAsync();

                var response = new DocumentAttachmentResponse
                {
                    Id = attachment.Id,
                    FileName = attachment.FileName,
                    FilePath = attachment.FilePath,
                    FileType = attachment.FileType,
                    FileSize = attachment.FileSize,
                    UploadedBy = attachment.UploadedBy,
                    CreatedAt = attachment.CreatedAt
                };

                return ApiResponse<DocumentAttachmentResponse>.SuccessResponse(response, "Attachment uploaded successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<DocumentAttachmentResponse>.ErrorResponse($"Error uploading attachment: {ex.Message}");
            }
        }

        /// <summary>
        /// ✅ XÓA FILE ĐÍNH KÈM
        /// </summary>
        public async Task<ApiResponse<bool>> DeleteAttachmentAsync(int attachmentId, int userId)
        {
            try
            {
                var attachment = await _context.DocumentAttachments
                    .Include(a => a.Document)
                    .FirstOrDefaultAsync(a => a.Id == attachmentId);

                if (attachment == null)
                    return ApiResponse<bool>.ErrorResponse("Attachment not found");

                // Kiểm tra quyền
                if (attachment.Document.CreatedBy != userId)
                    return ApiResponse<bool>.ErrorResponse("Bạn không có quyền xóa file này");

                // Xóa file vật lý
                var filePath = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath,
                    attachment.FilePath.TrimStart('/'));
                if (File.Exists(filePath))
                    File.Delete(filePath);

                // Xóa record trong DB
                _context.DocumentAttachments.Remove(attachment);
                await _context.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Attachment deleted successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse($"Error deleting attachment: {ex.Message}");
            }
        }

        /// <summary>
        /// ✅ MAP ENTITY TO DTO
        /// </summary>
        private DocumentResponse MapToDocumentResponse(Document document)
        {
            return new DocumentResponse
            {
                Id = document.Id,
                Title = document.Title,
                Description = document.Description,
                DocumentNumber = document.DocumentNumber,
                DocumentType = document.DocumentType,
                Status = document.Status,
                Priority = document.Priority,
                CreatedBy = document.CreatedBy,
                Department = document.Department,
                OriginalFilePath = document.OriginalFilePath,
                SignedFilePath = document.SignedFilePath,
                CreatedAt = document.CreatedAt,
                UpdatedAt = document.UpdatedAt,
                Attachments = document.Attachments?.Select(a => new DocumentAttachmentResponse
                {
                    Id = a.Id,
                    FileName = a.FileName,
                    FilePath = a.FilePath,
                    FileType = a.FileType,
                    FileSize = a.FileSize,
                    UploadedBy = a.UploadedBy,
                    CreatedAt = a.CreatedAt
                }).ToList(),
                Workflows = document.Workflows?.Select(w => new WorkflowResponse
                {
                    Id = w.Id,
                    DocumentId = w.DocumentId,
                    WorkflowName = w.WorkflowName,
                    Status = w.Status,
                    WorkflowType = w.WorkflowType,
                    CurrentStep = w.CurrentStep,
                    TotalSteps = w.TotalSteps,
                    CreatedBy = w.CreatedBy,
                    StartedAt = w.StartedAt,
                    CompletedAt = w.CompletedAt,
                    Deadline = w.Deadline,
                    CreatedAt = w.CreatedAt
                }).ToList()
            };
        }
    }
}