using Microsoft.EntityFrameworkCore.Migrations;

namespace CustomerForms.Data.Migrations
{
    public partial class updatingmodels : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdditionalEmailtoRate",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PendingWith",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdditionalEmailtoRate",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "PendingWith",
                table: "JCCRequests");
        }
    }
}
