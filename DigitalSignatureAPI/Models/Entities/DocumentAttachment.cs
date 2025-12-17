using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalSignatureAPI.Models.Entities
{
    [Table("doc_attachments")]
    public class DocumentAttachment
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("document_id")]
        public int DocumentId { get; set; }

        [Required]
        [Column("file_name")]
        [MaxLength(255)]
        public string FileName { get; set; }

        [Required]
        [Column("file_path")]
        [MaxLength(500)]
        public string FilePath { get; set; }

        [Required]
        [Column("file_type")]
        [MaxLength(100)]
        public string FileType { get; set; }

        [Column("file_size")]
        public long FileSize { get; set; }

        [Column("uploaded_by")]
        public int UploadedBy { get; set; } // Laravel User ID

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; }
    }

}
