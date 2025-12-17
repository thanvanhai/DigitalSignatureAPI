using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalSignatureAPI.Models.Entities
{
    [Table("doc_workflow_history")]
    public class WorkflowHistory
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("workflow_id")]
        public int WorkflowId { get; set; }

        [Column("user_id")]
        public int? UserId { get; set; }

        [Column("user_name")]
        [MaxLength(255)]
        public string UserName { get; set; }

        [Required]
        [Column("action")]
        [MaxLength(100)]
        public string Action { get; set; } // "created", "started", "signed", "rejected", "completed", "cancelled"

        [Column("action_description")]
        public string ActionDescription { get; set; }

        [Column("step_order")]
        public int? StepOrder { get; set; }

        [Column("old_status")]
        [MaxLength(50)]
        public string OldStatus { get; set; }

        [Column("new_status")]
        [MaxLength(50)]
        public string NewStatus { get; set; }

        [Column("ip_address")]
        [MaxLength(45)]
        public string IpAddress { get; set; }

        [Column("user_agent")]
        [MaxLength(500)]
        public string UserAgent { get; set; }

        [Column("metadata")]
        public string Metadata { get; set; } // JSON string

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        [ForeignKey("WorkflowId")]
        public virtual SignatureWorkflow Workflow { get; set; }
    }
}
