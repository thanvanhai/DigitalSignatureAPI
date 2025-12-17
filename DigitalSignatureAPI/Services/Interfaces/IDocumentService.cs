using DigitalSignatureAPI.Models.DTOs;

namespace DigitalSignatureAPI.Services.Interfaces
{
    public interface IDocumentService
    {
        Task<ApiResponse<DocumentResponse>> CreateDocumentAsync(
            CreateDocumentRequest request, List<IFormFile> files, int userId);

        Task<ApiResponse<DocumentResponse>> GetDocumentByIdAsync(int id);

        /// ✅ THÊM tham số department
        Task<ApiResponse<PaginatedResponse<DocumentResponse>>> GetDocumentsAsync(
            int page, int pageSize, string status, string documentType, string department, int? userId);

        Task<ApiResponse<DocumentResponse>> UpdateDocumentAsync(
            int id, UpdateDocumentRequest request, List<IFormFile> files, List<int> deleteAttachmentIds, int userId);

        Task<ApiResponse<bool>> DeleteDocumentAsync(int id, int userId);

        Task<ApiResponse<DocumentAttachmentResponse>> UploadAttachmentAsync(
            int documentId, IFormFile file, int userId);

        Task<ApiResponse<bool>> DeleteAttachmentAsync(int attachmentId, int userId);
    }
}