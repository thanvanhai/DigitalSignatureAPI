namespace DigitalSignatureAPI.Models.DTOs
{
    public class CreateWorkflowRequest
    {
        public int DocumentId { get; set; }
        public string WorkflowName { get; set; }
        public string WorkflowType { get; set; } // "sequential", "parallel"
        public DateTime? Deadline { get; set; }
        public string Notes { get; set; }
        public List<WorkflowSignerRequest> Signers { get; set; }
    }

    public class WorkflowSignerRequest
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public int StepOrder { get; set; }
        public string ActionType { get; set; } // "sign", "review", "approve"
        public string SignatureProvider { get; set; }
    }

    public class WorkflowResponse
    {
        public int Id { get; set; }
        public int DocumentId { get; set; }
        public string WorkflowName { get; set; }
        public string Status { get; set; }
        public string WorkflowType { get; set; }
        public int CurrentStep { get; set; }
        public int TotalSteps { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? Deadline { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<WorkflowSignerResponse> Signers { get; set; }
    }

    public class WorkflowSignerResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public int StepOrder { get; set; }
        public string ActionType { get; set; }
        public string Status { get; set; }
        public string SignatureProvider { get; set; }
        public DateTime? SignedAt { get; set; }
        public string Comments { get; set; }
    }

    public class SignDocumentRequest
    {
        public int WorkflowId { get; set; }
        public int SignerId { get; set; }
        public string SignatureProvider { get; set; }
        public string SignatureData { get; set; }
        public string Comments { get; set; }
    }

    public class RejectDocumentRequest
    {
        public int WorkflowId { get; set; }
        public int SignerId { get; set; }
        public string RejectionReason { get; set; }
    }

    public class WorkflowHistoryResponse
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string UserName { get; set; }
        public string Action { get; set; }
        public string ActionDescription { get; set; }
        public int? StepOrder { get; set; }
        public string OldStatus { get; set; }
        public string NewStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
