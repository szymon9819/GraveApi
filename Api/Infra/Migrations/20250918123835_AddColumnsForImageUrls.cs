using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnsForImageUrls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Note",
                schema: "identity",
                table: "Orders",
                type: "character varying(2048)",
                maxLength: 2048,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AfterPhotoUrl",
                schema: "identity",
                table: "Orders",
                type: "character varying(2048)",
                maxLength: 2048,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovalDeadlineUtc",
                schema: "identity",
                table: "Orders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BeforePhotoUrl",
                schema: "identity",
                table: "Orders",
                type: "character varying(2048)",
                maxLength: 2048,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedUtc",
                schema: "identity",
                table: "Orders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartedUtc",
                schema: "identity",
                table: "Orders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ApprovalDeadlineUtc",
                schema: "identity",
                table: "Orders",
                column: "ApprovalDeadlineUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_ApprovalDeadlineUtc",
                schema: "identity",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "AfterPhotoUrl",
                schema: "identity",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ApprovalDeadlineUtc",
                schema: "identity",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "BeforePhotoUrl",
                schema: "identity",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CompletedUtc",
                schema: "identity",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "StartedUtc",
                schema: "identity",
                table: "Orders");

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                schema: "identity",
                table: "Orders",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(2048)",
                oldMaxLength: 2048,
                oldNullable: true);
        }
    }
}
