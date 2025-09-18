using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrderTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Cemeteries_CemeteryId",
                schema: "identity",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_CemeteryId",
                schema: "identity",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CemeteryId",
                schema: "identity",
                table: "Orders");

            migrationBuilder.AlterColumn<Guid>(
                name: "GraveId",
                schema: "identity",
                table: "Orders",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "GraveId",
                schema: "identity",
                table: "Orders",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "CemeteryId",
                schema: "identity",
                table: "Orders",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CemeteryId",
                schema: "identity",
                table: "Orders",
                column: "CemeteryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Cemeteries_CemeteryId",
                schema: "identity",
                table: "Orders",
                column: "CemeteryId",
                principalSchema: "identity",
                principalTable: "Cemeteries",
                principalColumn: "Id");
        }
    }
}
