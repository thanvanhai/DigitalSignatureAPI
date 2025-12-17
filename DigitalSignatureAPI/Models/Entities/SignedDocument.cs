using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalSignatureAPI.Models.Entities
{
    [Table("doc_signed_documents")]
    public class SignedDocument
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("document_id")]
        public int DocumentId { get; set; }

        [Required]
        [Column("workflow_id")]
        public int WorkflowId { get; set; }

        [Required]
        [Column("signer_id")]
        public int SignerId { get; set; } // WorkflowSigner ID

        [Required]
        [Column("user_id")]
        public int UserId { get; set; } // Laravel User ID

        [Column("user_name")]
        [MaxLength(255)]
        public string UserName { get; set; }

        [Required]
        [Column("signature_provider")]
        [MaxLength(50)]
        public string SignatureProvider { get; set; }

        [Column("certificate_serial")]
        [MaxLength(255)]
        public string CertificateSerial { get; set; }

        [Column("certificate_issuer")]
        [MaxLength(255)]
        public string CertificateIssuer { get; set; }

        [Column("certificate_subject")]
        [MaxLength(255)]
        public string CertificateSubject { get; set; }

        [Column("signature_value")]
        public string SignatureValue { get; set; }

        [Column("signature_algorithm")]
        [MaxLength(100)]
        public string SignatureAlgorithm { get; set; }

        [Column("signed_hash")]
        [MaxLength(500)]
        public string SignedHash { get; set; }

        [Column("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [Column("timestamp_authority")]
        [MaxLength(255)]
        public string TimestampAuthority { get; set; }

        [Column("ip_address")]
        [MaxLength(45)]
        public string IpAddress { get; set; }

        [Column("location")]
        [MaxLength(255)]
        public string Location { get; set; }

        [Column("signature_image_path")]
        [MaxLength(500)]
        public string SignatureImagePath { get; set; }

        [Column("verification_status")]
        [MaxLength(50)]
        public string VerificationStatus { get; set; } // "valid", "invalid", "unknown"

        [Column("metadata")]
        public string Metadata { get; set; } // JSON string

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; }
    }
}
