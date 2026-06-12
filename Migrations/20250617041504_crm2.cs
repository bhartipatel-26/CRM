using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM.Migrations
{
    /// <inheritdoc />
    public partial class crm2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Createdby",
                table: "Employeedetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Createdon",
                table: "Employeedetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Updatedby",
                table: "Employeedetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Updatedon",
                table: "Employeedetails",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Createdby",
                table: "Employeedetails");

            migrationBuilder.DropColumn(
                name: "Createdon",
                table: "Employeedetails");

            migrationBuilder.DropColumn(
                name: "Updatedby",
                table: "Employeedetails");

            migrationBuilder.DropColumn(
                name: "Updatedon",
                table: "Employeedetails");
        }
    }
}
