using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CustomerForms.Data.Migrations
{
    public partial class HRBPApprovers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdministrationLevelOfAfterSaleService",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "DeliveryTimeliness",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "NumberOfComplaints",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "QualityJobExecutionLevelOfAdherance",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "ResponseTime",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "SafVendorSAPNumberdherance",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "ServiceRatingVerificationRequired",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "TechnicalCapabilityLevelOfKnowledge",
                table: "JCCRequests");

            migrationBuilder.AlterColumn<string>(
                name: "VendorCategory",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "JCCHRBPPlantApprovers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Plant = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationId = table.Column<long>(type: "bigint", nullable: false),
                    HRBPToApproveEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JCCHRBPPlantApprovers", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JCCHRBPPlantApprovers");

            migrationBuilder.AlterColumn<int>(
                name: "VendorCategory",
                table: "JCCRequests",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AdministrationLevelOfAfterSaleService",
                table: "JCCRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DeliveryTimeliness",
                table: "JCCRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfComplaints",
                table: "JCCRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "QualityJobExecutionLevelOfAdherance",
                table: "JCCRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ResponseTime",
                table: "JCCRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SafVendorSAPNumberdherance",
                table: "JCCRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "ServiceRatingVerificationRequired",
                table: "JCCRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TechnicalCapabilityLevelOfKnowledge",
                table: "JCCRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
