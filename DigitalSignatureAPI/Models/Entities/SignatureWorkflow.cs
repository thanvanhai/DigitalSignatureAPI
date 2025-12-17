using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalSignatureAPI.Models.Entities
{
    [Table("doc_workflows")]
    public class SignatureWorkflow
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("document_id")]
        public int DocumentId { get; set; }

        [Required]
        [Column("workflow_name")]
        [MaxLength(255)]
        public string WorkflowName { get; set; }

        [Required]
        [Column("status")]
        [MaxLength(50)]
        public string Status { get; set; } // "pending", "in_progress", "completed", "rejected", "cancelled"

        [Column("workflow_type")]
        [MaxLength(50)]
        public string WorkflowType { get; set; } // "sequential", "parallel"

        [Column("current_step")]
        public int CurrentStep { get; set; } = 1;

        [Column("total_steps")]
        public int TotalSteps { get; set; }

        [Column("created_by")]
        public int CreatedBy { get; set; }

        [Column("started_at")]
        public DateTime? StartedAt { get; set; }

        [Column("completed_at")]
        public DateTime? CompletedAt { get; set; }

        [Column("deadline")]
        public DateTime? Deadline { get; set; }

        [Column("notes")]
        public string Notes { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; }
        public virtual ICollection<WorkflowSigner> Signers { get; set; }
        public virtual ICollection<WorkflowHistory> History { get; set; }
    }
}
