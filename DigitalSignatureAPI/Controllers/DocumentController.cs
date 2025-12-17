using DigitalSignatureAPI.Models.DTOs;
using DigitalSignatureAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DigitalSignatureAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _documentService;

        public DocumentsController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        /// <summary>
        /// ✅ TẠO DOCUMENT + UPLOAD FILE (nếu có)
        /// Dùng multipart/form-data để nhận cả JSON data + files
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateDocument([FromForm] CreateDocumentWithFilesRequest request)
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { success = false, message = "User not authenticated" });

            var documentRequest = new CreateDocumentRequest
            {
                Title = request.Title,
                Description = request.Description,
                DocumentNumber = request.DocumentNumber,
                DocumentType = request.DocumentType,
                Priority = request.Priority,
                Department = request.Department,
                Metadata = request.Metadata
            };

            var result = await _documentService.CreateDocumentAsync(documentRequest, request.Files, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDocument(int id)
        {
            var result = await _documentService.GetDocumentByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetDocuments(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string status = null,
            [FromQuery] string documentType = null,
            [FromQuery] string department = null,
            [FromQuery] int? userId = null)
        {
            var result = await _documentService.GetDocumentsAsync(
                page, pageSize, status, documentType, department, userId);
            return Ok(result);
        }

        /// <summary>
        /// ✅ UPDATE DOCUMENT + UPLOAD/DELETE FILE
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDocument(int id, [FromForm] UpdateDocumentWithFilesRequest request)
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { success = false, message = "User not authenticated" });

            var updateRequest = new UpdateDocumentRequest
            {
                Title = request.Title,
                Description = request.Description,
                Status = request.Status,
                Priority = request.Priority,
                Department = request.Department,
                Metadata = request.Metadata
            };

            var result = await _documentService.UpdateDocumentAsync(
                id, updateRequest, request.Files, request.DeleteAttachmentIds, userId);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { success = false, message = "User not authenticated" });

            var result = await _documentService.DeleteDocumentAsync(id, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// ✅ UPLOAD FILE RIÊNG sau khi đã tạo document
        /// </summary>
        [HttpPost("{documentId}/attachments")]
        public async Task<IActionResult> UploadAttachment(int documentId, IFormFile file)
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { success = false, message = "User not authenticated" });

            if (file == null || file.Length == 0)
                return BadRequest(new { success = false, message = "No file uploaded" });

            var result = await _documentService.UploadAttachmentAsync(documentId, file, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("attachments/{attachmentId}")]
        public async Task<IActionResult> DeleteAttachment(int attachmentId)
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { success = false, message = "User not authenticated" });

            var result = await _documentService.DeleteAttachmentAsync(attachmentId, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}