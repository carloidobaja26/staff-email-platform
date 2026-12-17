using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmailPlatformInfrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailJobForeignKeyToStalwartWebhookEvent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_StalwartWebhookEvents",
                table: "StalwartWebhookEvents");

            migrationBuilder.RenameTable(
                name: "StalwartWebhookEvents",
                newName: "stalwart_webhook_events");

            migrationBuilder.RenameIndex(
                name: "IX_StalwartWebhookEvents_QueueId",
                table: "stalwart_webhook_events",
                newName: "IX_stalwart_webhook_events_QueueId");

            migrationBuilder.RenameIndex(
                name: "IX_StalwartWebhookEvents_IsProcessed",
                table: "stalwart_webhook_events",
                newName: "IX_stalwart_webhook_events_IsProcessed");

            migrationBuilder.RenameIndex(
                name: "IX_StalwartWebhookEvents_EventId",
                table: "stalwart_webhook_events",
                newName: "IX_stalwart_webhook_events_EventId");

            migrationBuilder.RenameIndex(
                name: "IX_StalwartWebhookEvents_EmailJobId",
                table: "stalwart_webhook_events",
                newName: "IX_stalwart_webhook_events_EmailJobId");

            migrationBuilder.AlterColumn<Guid>(
                name: "EmailJobId",
                table: "stalwart_webhook_events",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_stalwart_webhook_events",
                table: "stalwart_webhook_events",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_stalwart_webhook_events_email_jobs_EmailJobId",
                table: "stalwart_webhook_events",
                column: "EmailJobId",
                principalTable: "email_jobs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_stalwart_webhook_events_email_jobs_EmailJobId",
                table: "stalwart_webhook_events");

            migrationBuilder.DropPrimaryKey(
                name: "PK_stalwart_webhook_events",
                table: "stalwart_webhook_events");

            migrationBuilder.RenameTable(
                name: "stalwart_webhook_events",
                newName: "StalwartWebhookEvents");

            migrationBuilder.RenameIndex(
                name: "IX_stalwart_webhook_events_QueueId",
                table: "StalwartWebhookEvents",
                newName: "IX_StalwartWebhookEvents_QueueId");

            migrationBuilder.RenameIndex(
                name: "IX_stalwart_webhook_events_IsProcessed",
                table: "StalwartWebhookEvents",
                newName: "IX_StalwartWebhookEvents_IsProcessed");

            migrationBuilder.RenameIndex(
                name: "IX_stalwart_webhook_events_EventId",
                table: "StalwartWebhookEvents",
                newName: "IX_StalwartWebhookEvents_EventId");

            migrationBuilder.RenameIndex(
                name: "IX_stalwart_webhook_events_EmailJobId",
                table: "StalwartWebhookEvents",
                newName: "IX_StalwartWebhookEvents_EmailJobId");

            migrationBuilder.AlterColumn<Guid>(
                name: "EmailJobId",
                table: "StalwartWebhookEvents",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StalwartWebhookEvents",
                table: "StalwartWebhookEvents",
                column: "Id");
        }
    }
}
