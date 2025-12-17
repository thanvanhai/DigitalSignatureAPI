using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalSignatureAPI.Models.Entities
{
    [Table("doc_documents")]
    public class Document
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("title")]
        [MaxLength(500)]
        public string Title { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Required]
        [Column("document_number")]
        [MaxLength(100)]
        public string DocumentNumber { get; set; }

        [Required]
        [Column("document_type")]
        [MaxLength(50)]
        public string DocumentType { get; set; } // "incoming", "outgoing", "internal"

        [Required]
        [Column("status")]
        [MaxLength(50)]
        public string Status { get; set; } // "draft", "pending", "signing", "completed", "rejected"

        [Column("priority")]
        [MaxLength(20)]
        public string Priority { get; set; } // "low", "medium", "high", "urgent"

        [Required]
        [Column("created_by")]
        public int CreatedBy { get; set; } // Laravel User ID

        [Column("department")]
        [MaxLength(200)]
        public string Department { get; set; }

        [Column("original_file_path")]
        [MaxLength(500)]
        public string? OriginalFilePath { get; set; }

        [Column("signed_file_path")]
        [MaxLength(500)]
        public string? SignedFilePath { get; set; }

        [Column("metadata")]
        public string? Metadata { get; set; } // JSON string

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("deleted_at")]
        public DateTime? DeletedAt { get; set; }

        // Navigation properties
        public virtual ICollection<DocumentAttachment> Attachments { get; set; }
        public virtual ICollection<SignatureWorkflow> Workflows { get; set; }
        public virtual ICollection<SignedDocument> SignedDocuments { get; set; }
    }
}
