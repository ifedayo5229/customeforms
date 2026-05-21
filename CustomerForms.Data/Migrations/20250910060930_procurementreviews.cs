using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CustomerForms.Data.Migrations
{
    public partial class procurementreviews : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JCCAllComments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JCCId = table.Column<long>(type: "bigint", nullable: false),
                    VendorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcurementReviewId = table.Column<long>(type: "bigint", nullable: false),
                    ReviewStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReviewEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JCCAllComments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JCCProcumentReviewQuestions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Question = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JCCProcumentReviewQuestions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JCCProcurementReviewRatingResponses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VendorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcurementReviewId = table.Column<long>(type: "bigint", nullable: false),
                    ReviewStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReviewEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcurementQuestion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcurementQuestionId = table.Column<long>(type: "bigint", nullable: false),
                    Rating = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JCCProcurementReviewRatingResponses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JCCProcurementReviews",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VendorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VendorSapNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReviewEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NumberOfPOs = table.Column<long>(type: "bigint", nullable: false),
                    NumberOfApprovedJCC = table.Column<long>(type: "bigint", nullable: false),
                    TotalJCCAmount = table.Column<double>(type: "float", nullable: false),
                    ProcurementAverage = table.Column<double>(type: "float", nullable: false),
                    EndUserAverage = table.Column<double>(type: "float", nullable: false),
                    OverallAverage = table.Column<double>(type: "float", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReviewedBy = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JCCProcurementReviews", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JCCAllComments");

            migrationBuilder.DropTable(
                name: "JCCProcumentReviewQuestions");

            migrationBuilder.DropTable(
                name: "JCCProcurementReviewRatingResponses");

            migrationBuilder.DropTable(
                name: "JCCProcurementReviews");
        }
    }
}
