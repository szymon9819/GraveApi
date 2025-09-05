using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class AddNestedTypeForCemeteryEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Graves_Cemeteries_CemeteryId1",
                table: "Graves");

            migrationBuilder.DropIndex(
                name: "IX_Graves_CemeteryId1",
                table: "Graves");

            migrationBuilder.DropIndex(
                name: "IX_Cemeteries_Name_City",
                table: "Cemeteries");

            migrationBuilder.DropColumn(
                name: "CemeteryId1",
                table: "Graves");

            migrationBuilder.RenameColumn(
                name: "lng",
                table: "Cemeteries",
                newName: "Longitude");

            migrationBuilder.RenameColumn(
                name: "lat",
                table: "Cemeteries",
                newName: "Latitude");

            migrationBuilder.AlterColumn<string>(
                name: "Street",
                table: "Cemeteries",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.CreateIndex(
                name: "IX_Cemeteries_City",
                table: "Cemeteries",
                column: "City");

            migrationBuilder.CreateIndex(
                name: "IX_Cemeteries_Name",
                table: "Cemeteries",
                column: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cemeteries_City",
                table: "Cemeteries");

            migrationBuilder.DropIndex(
                name: "IX_Cemeteries_Name",
                table: "Cemeteries");

            migrationBuilder.RenameColumn(
                name: "Longitude",
                table: "Cemeteries",
                newName: "lng");

            migrationBuilder.RenameColumn(
                name: "Latitude",
                table: "Cemeteries",
                newName: "lat");

            migrationBuilder.AddColumn<Guid>(
                name: "CemeteryId1",
                table: "Graves",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Street",
                table: "Cemeteries",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Graves_CemeteryId1",
                table: "Graves",
                column: "CemeteryId1");

            migrationBuilder.CreateIndex(
                name: "IX_Cemeteries_Name_City",
                table: "Cemeteries",
                columns: new[] { "Name", "City" });

            migrationBuilder.AddForeignKey(
                name: "FK_Graves_Cemeteries_CemeteryId1",
                table: "Graves",
                column: "CemeteryId1",
                principalTable: "Cemeteries",
                principalColumn: "Id");
        }
    }
}
