using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmailPlatformInfrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddStalwartWebhookEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StalwartWebhookEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EventId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    EventType = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    QueueId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    EmailJobId = table.Column<Guid>(type: "uuid", nullable: true),
                    Payload = table.Column<string>(type: "jsonb", nullable: true),
                    IsProcessed = table.Column<bool>(type: "boolean", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ProcessingError = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReceivedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StalwartWebhookEvents", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StalwartWebhookEvents_EmailJobId",
                table: "StalwartWebhookEvents",
                column: "EmailJobId");

            migrationBuilder.CreateIndex(
                name: "IX_StalwartWebhookEvents_EventId",
                table: "StalwartWebhookEvents",
                column: "EventId",
                unique: true,
                filter: "\"EventId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_StalwartWebhookEvents_IsProcessed",
                table: "StalwartWebhookEvents",
                column: "IsProcessed");

            migrationBuilder.CreateIndex(
                name: "IX_StalwartWebhookEvents_QueueId",
                table: "StalwartWebhookEvents",
                column: "QueueId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StalwartWebhookEvents");
        }
    }
}
