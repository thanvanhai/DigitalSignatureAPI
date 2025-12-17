using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalSignatureAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "doc_documents",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    document_number = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    document_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    created_by = table.Column<int>(type: "int", nullable: false),
                    department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    original_file_path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    signed_file_path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    metadata = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doc_documents", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "doc_attachments",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    document_id = table.Column<int>(type: "int", nullable: false),
                    file_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    file_path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    file_type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    file_size = table.Column<long>(type: "bigint", nullable: false),
                    uploaded_by = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doc_attachments", x => x.id);
                    table.ForeignKey(
                        name: "FK_doc_attachments_doc_documents_document_id",
                        column: x => x.document_id,
                        principalTable: "doc_documents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "doc_signed_documents",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    document_id = table.Column<int>(type: "int", nullable: false),
                    workflow_id = table.Column<int>(type: "int", nullable: false),
                    signer_id = table.Column<int>(type: "int", nullable: false),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    user_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    signature_provider = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    certificate_serial = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    certificate_issuer = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    certificate_subject = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    signature_value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    signature_algorithm = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    signed_hash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    timestamp_authority = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ip_address = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    location = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    signature_image_path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    verification_status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    metadata = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doc_signed_documents", x => x.id);
                    table.ForeignKey(
                        name: "FK_doc_signed_documents_doc_documents_document_id",
                        column: x => x.document_id,
                        principalTable: "doc_documents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "doc_workflows",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    document_id = table.Column<int>(type: "int", nullable: false),
                    workflow_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    workflow_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    current_step = table.Column<int>(type: "int", nullable: false),
                    total_steps = table.Column<int>(type: "int", nullable: false),
                    created_by = table.Column<int>(type: "int", nullable: false),
                    started_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    completed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                    notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doc_workflows", x => x.id);
                    table.ForeignKey(
                        name: "FK_doc_workflows_doc_documents_document_id",
                        column: x => x.document_id,
                        principalTable: "doc_documents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "doc_workflow_history",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    workflow_id = table.Column<int>(type: "int", nullable: false),
                    user_id = table.Column<int>(type: "int", nullable: true),
                    user_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    action_description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    step_order = table.Column<int>(type: "int", nullable: true),
                    old_status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    new_status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ip_address = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    user_agent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    metadata = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doc_workflow_history", x => x.id);
                    table.ForeignKey(
                        name: "FK_doc_workflow_history_doc_workflows_workflow_id",
                        column: x => x.workflow_id,
                        principalTable: "doc_workflows",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "doc_workflow_signers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    workflow_id = table.Column<int>(type: "int", nullable: false),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    user_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    user_email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    step_order = table.Column<int>(type: "int", nullable: false),
                    action_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    signature_provider = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    signed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    signature_data = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    rejection_reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    comments = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    notified_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doc_workflow_signers", x => x.id);
                    table.ForeignKey(
                        name: "FK_doc_workflow_signers_doc_workflows_workflow_id",
                        column: x => x.workflow_id,
                        principalTable: "doc_workflows",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_doc_attachments_document_id",
                table: "doc_attachments",
                column: "document_id");

            migrationBuilder.CreateIndex(
                name: "IX_doc_documents_created_by",
                table: "doc_documents",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_doc_documents_document_number",
                table: "doc_documents",
                column: "document_number");

            migrationBuilder.CreateIndex(
                name: "IX_doc_documents_status",
                table: "doc_documents",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_doc_signed_documents_document_id",
                table: "doc_signed_documents",
                column: "document_id");

            migrationBuilder.CreateIndex(
                name: "IX_doc_workflow_history_workflow_id",
                table: "doc_workflow_history",
                column: "workflow_id");

            migrationBuilder.CreateIndex(
                name: "IX_doc_workflow_signers_status",
                table: "doc_workflow_signers",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_doc_workflow_signers_user_id",
                table: "doc_workflow_signers",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_doc_workflow_signers_workflow_id",
                table: "doc_workflow_signers",
                column: "workflow_id");

            migrationBuilder.CreateIndex(
                name: "IX_doc_workflows_document_id",
                table: "doc_workflows",
                column: "document_id");

            migrationBuilder.CreateIndex(
                name: "IX_doc_workflows_status",
                table: "doc_workflows",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "doc_attachments");

            migrationBuilder.DropTable(
                name: "doc_signed_documents");

            migrationBuilder.DropTable(
                name: "doc_workflow_history");

            migrationBuilder.DropTable(
                name: "doc_workflow_signers");

            migrationBuilder.DropTable(
                name: "doc_workflows");

            migrationBuilder.DropTable(
                name: "doc_documents");
        }
    }
}
