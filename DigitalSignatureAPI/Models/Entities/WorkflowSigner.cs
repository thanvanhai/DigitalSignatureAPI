using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalSignatureAPI.Models.Entities
{
    [Table("doc_workflow_signers")]
    public class WorkflowSigner
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("workflow_id")]
        public int WorkflowId { get; set; }

        [Required]
        [Column("user_id")]
        public int UserId { get; set; } // Laravel User ID

        [Column("user_name")]
        [MaxLength(255)]
        public string UserName { get; set; }

        [Column("user_email")]
        [MaxLength(255)]
        public string UserEmail { get; set; }

        [Required]
        [Column("step_order")]
        public int StepOrder { get; set; }

        [Required]
        [Column("action_type")]
        [MaxLength(50)]
        public string ActionType { get; set; } // "sign", "review", "approve", "reject"

        [Required]
        [Column("status")]
        [MaxLength(50)]
        public string Status { get; set; } // "pending", "signed", "rejected", "skipped"

        [Column("signature_provider")]
        [MaxLength(50)]
        public string SignatureProvider { get; set; } // "viettel", "vnpt", "mobile_id"

        [Column("signed_at")]
        public DateTime? SignedAt { get; set; }

        [Column("signature_data")]
        public string SignatureData { get; set; } // JSON string

        [Column("rejection_reason")]
        public string RejectionReason { get; set; }

        [Column("comments")]
        public string Comments { get; set; }

        [Column("notified_at")]
        public DateTime? NotifiedAt { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        [ForeignKey("WorkflowId")]
        public virtual SignatureWorkflow Workflow { get; set; }
    }
}
