using Microsoft.EntityFrameworkCore.Migrations;

namespace CustomerForms.Data.Migrations
{
    public partial class updatetable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "JCCRatingQuestions");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CategoryId",
                table: "JCCRatingQuestions",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
