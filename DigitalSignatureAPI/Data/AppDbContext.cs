using DigitalSignatureAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DigitalSignatureAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Document> Documents { get; set; }
        public DbSet<DocumentAttachment> DocumentAttachments { get; set; }
        public DbSet<SignatureWorkflow> SignatureWorkflows { get; set; }
        public DbSet<WorkflowSigner> WorkflowSigners { get; set; }
        public DbSet<WorkflowHistory> WorkflowHistory { get; set; }
        public DbSet<SignedDocument> SignedDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Document relationships
            modelBuilder.Entity<Document>()
                .HasMany(d => d.Attachments)
                .WithOne(a => a.Document)
                .HasForeignKey(a => a.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Document>()
                .HasMany(d => d.Workflows)
                .WithOne(w => w.Document)
                .HasForeignKey(w => w.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Workflow relationships
            modelBuilder.Entity<SignatureWorkflow>()
                .HasMany(w => w.Signers)
                .WithOne(s => s.Workflow)
                .HasForeignKey(s => s.WorkflowId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SignatureWorkflow>()
                .HasMany(w => w.History)
                .WithOne(h => h.Workflow)
                .HasForeignKey(h => h.WorkflowId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            modelBuilder.Entity<Document>()
                .HasIndex(d => d.DocumentNumber);

            modelBuilder.Entity<Document>()
                .HasIndex(d => d.Status);

            modelBuilder.Entity<Document>()
                .HasIndex(d => d.CreatedBy);

            modelBuilder.Entity<SignatureWorkflow>()
                .HasIndex(w => w.Status);

            modelBuilder.Entity<WorkflowSigner>()
                .HasIndex(s => s.UserId);

            modelBuilder.Entity<WorkflowSigner>()
                .HasIndex(s => s.Status);
        }
    }
}
