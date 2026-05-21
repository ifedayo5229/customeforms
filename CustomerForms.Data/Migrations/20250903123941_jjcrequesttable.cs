using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CustomerForms.Data.Migrations
{
    public partial class jjcrequesttable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeName",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FunctionName",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAdditionalRatingRequired",
                table: "JCCRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "JobEndDate",
                table: "JCCRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationName",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "EmployeeName",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "FunctionName",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "IsAdditionalRatingRequired",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "JobEndDate",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "LocationName",
                table: "JCCRequests");
        }
    }
}
