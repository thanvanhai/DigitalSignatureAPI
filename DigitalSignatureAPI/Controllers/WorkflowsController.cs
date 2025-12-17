using DigitalSignatureAPI.Models;
using DigitalSignatureAPI.Models.DTOs;
using DigitalSignatureAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DigitalSignatureAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkflowsController : ControllerBase
    {
        private readonly IWorkflowService _workflowService;

        public WorkflowsController(IWorkflowService workflowService)
        {
            _workflowService = workflowService;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        private string GetIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }

        [HttpPost]
        public async Task<IActionResult> CreateWorkflow([FromBody] CreateWorkflowRequest request)
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { success = false, message = "User not authenticated" });

            var result = await _workflowService.CreateWorkflowAsync(request, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkflow(int id)
        {
            var result = await _workflowService.GetWorkflowByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("document/{documentId}")]
        public async Task<IActionResult> GetWorkflowsByDocument(int documentId)
        {
            var result = await _workflowService.GetWorkflowsByDocumentIdAsync(documentId);
            return Ok(result);
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingWorkflows([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { success = false, message = "User not authenticated" });

            var result = await _workflowService.GetPendingWorkflowsAsync(userId, page, pageSize);
            return Ok(result);
        }

        [HttpPost("{id}/start")]
        public async Task<IActionResult> StartWorkflow(int id)
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { success = false, message = "User not authenticated" });

            var result = await _workflowService.StartWorkflowAsync(id, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("sign")]
        public async Task<IActionResult> SignDocument([FromBody] SignDocumentRequest request)
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { success = false, message = "User not authenticated" });

            var ipAddress = GetIpAddress();
            var result = await _workflowService.SignDocumentAsync(request, userId, ipAddress);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("reject")]
        public async Task<IActionResult> RejectDocument([FromBody] RejectDocumentRequest request)
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { success = false, message = "User not authenticated" });

            var ipAddress = GetIpAddress();
            var result = await _workflowService.RejectDocumentAsync(request, userId, ipAddress);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> CancelWorkflow(int id)
        {
            var userId = GetUserId();
            if (userId == 0)
                return Unauthorized(new { success = false, message = "User not authenticated" });

            var result = await _workflowService.CancelWorkflowAsync(id, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}/history")]
        public async Task<IActionResult> GetWorkflowHistory(int id)
        {
            var result = await _workflowService.GetWorkflowHistoryAsync(id);
            return Ok(result);
        }
    }
}
