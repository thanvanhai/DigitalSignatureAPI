using DigitalSignatureAPI.Models.DTOs;
using System.ComponentModel.DataAnnotations;

namespace DigitalSignatureAPI.Models.DTOs
{
    /// <summary>
    /// ✅ Request tạo document KÈM FILES (Multipart)
    /// </summary>
    public class CreateDocumentWithFilesRequest
    {
        [Required(ErrorMessage = "Tiêu đề là bắt buộc")]
        [StringLength(255, ErrorMessage = "Tiêu đề không được vượt quá 255 ký tự")]
        public string Title { get; set; }

        public string Description { get; set; }
        public string DocumentNumber { get; set; }

        [Required(ErrorMessage = "Loại văn bản là bắt buộc")]
        public string DocumentType { get; set; }

        public string Priority { get; set; }
        public string Department { get; set; }

        /// <summary>
        /// ✅ KHÔNG required - có thể null
        /// </summary>
        public string? Metadata { get; set; }

        /// <summary>
        /// ✅ KHÔNG required - có thể null hoặc empty
        /// Danh sách files đính kèm
        /// </summary>
        public List<IFormFile> Files { get; set; }
    }

    /// <summary>
    /// ✅ Request update document KÈM FILES
    /// </summary>
    public class UpdateDocumentWithFilesRequest
    {
        [StringLength(255)]
        public string Title { get; set; }

        public string Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public string Department { get; set; }
        public string? Metadata { get; set; }

        /// <summary>
        /// Files mới cần upload (có thể null)
        /// </summary>
        public List<IFormFile> Files { get; set; }

        /// <summary>
        /// IDs của attachments cần xóa (có thể null)
        /// </summary>
        public List<int> DeleteAttachmentIds { get; set; }
    }

    /// <summary>
    /// ✅ Request tạo document KHÔNG FILE (JSON)
    /// </summary>
    public class CreateDocumentRequest
    {
        [Required(ErrorMessage = "Tiêu đề là bắt buộc")]
        [StringLength(255)]
        public string Title { get; set; }

        public string Description { get; set; }
        public string DocumentNumber { get; set; }

        [Required(ErrorMessage = "Loại văn bản là bắt buộc")]
        public string DocumentType { get; set; }

        public string Priority { get; set; }
        public string Department { get; set; }
        public string? Metadata { get; set; }
    }

    public class UpdateDocumentRequest
    {
        [StringLength(255)]
        public string Title { get; set; }

        public string Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public string Department { get; set; }
        public string? Metadata { get; set; }
    }

    public class DocumentResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string DocumentNumber { get; set; }
        public string DocumentType { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public int CreatedBy { get; set; }
        public string Department { get; set; }
        public string? OriginalFilePath { get; set; }
        public string? SignedFilePath { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<DocumentAttachmentResponse> Attachments { get; set; }
        public List<WorkflowResponse> Workflows { get; set; }
    }

    public class DocumentAttachmentResponse
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }
        public int UploadedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class UploadAttachmentRequest
    {
        public int DocumentId { get; set; }
        public IFormFile File { get; set; }
    }
}