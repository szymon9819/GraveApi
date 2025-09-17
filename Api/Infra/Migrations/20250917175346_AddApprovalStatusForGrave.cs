using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class AddApprovalStatusForGrave : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "lng",
                schema: "identity",
                table: "Graves",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "lat",
                schema: "identity",
                table: "Graves",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovalStatus",
                schema: "identity",
                table: "Graves",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Graves_CemeteryId_ApprovalStatus",
                schema: "identity",
                table: "Graves",
                columns: new[] { "CemeteryId", "ApprovalStatus" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Graves_CemeteryId_ApprovalStatus",
                schema: "identity",
                table: "Graves");

            migrationBuilder.DropColumn(
                name: "ApprovalStatus",
                schema: "identity",
                table: "Graves");

            migrationBuilder.AlterColumn<double>(
                name: "lng",
                schema: "identity",
                table: "Graves",
                type: "double precision",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.AlterColumn<double>(
                name: "lat",
                schema: "identity",
                table: "Graves",
                type: "double precision",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double precision");
        }
    }
}
