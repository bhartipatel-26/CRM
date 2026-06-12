using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM.Migrations
{
    /// <inheritdoc />
    public partial class letter1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Letters",
                newName: "CreatedOn");

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Letters",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Letters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Letters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Letters",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Letters_CompanyId",
                table: "Letters",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Letters_Companys_CompanyId",
                table: "Letters",
                column: "CompanyId",
                principalTable: "Companys",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Letters_Companys_CompanyId",
                table: "Letters");

            migrationBuilder.DropIndex(
                name: "IX_Letters_CompanyId",
                table: "Letters");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Letters");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Letters");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Letters");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Letters");

            migrationBuilder.RenameColumn(
                name: "CreatedOn",
                table: "Letters",
                newName: "CreatedAt");
        }
    }
}
