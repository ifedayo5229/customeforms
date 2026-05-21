using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CustomerForms.Data.Migrations
{
    public partial class @new : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HRBPApproval",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "HeadUfUnitApproval",
                table: "JCCRequests");

            migrationBuilder.RenameColumn(
                name: "LineManagerInitial",
                table: "JCCRequests",
                newName: "PendingWithDesignation");

            migrationBuilder.RenameColumn(
                name: "HeadOfUnitPlantManagerComment",
                table: "JCCRequests",
                newName: "LineManagerEmail");

            migrationBuilder.RenameColumn(
                name: "HRBPDate",
                table: "JCCRequests",
                newName: "LineManagerApprovalDate");

            migrationBuilder.RenameColumn(
                name: "HRBPComment",
                table: "JCCRequests",
                newName: "LineManagerApprovalStatus");

            migrationBuilder.AddColumn<string>(
                name: "HRBPApprovalComment",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "HRBPApprovalDate",
                table: "JCCRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "HRBPApprovalStatus",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeadOfUnitApprovalComment",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "HeadOfUnitApprovalDate",
                table: "JCCRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "HeadOfUnitApprovalStatus",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastApprovalComment",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastApprovedByDesignation",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LineManagerApprovalComment",
                table: "JCCRequests",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HRBPApprovalComment",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "HRBPApprovalDate",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "HRBPApprovalStatus",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "HeadOfUnitApprovalComment",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "HeadOfUnitApprovalDate",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "HeadOfUnitApprovalStatus",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "LastApprovalComment",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "LastApprovedByDesignation",
                table: "JCCRequests");

            migrationBuilder.DropColumn(
                name: "LineManagerApprovalComment",
                table: "JCCRequests");

            migrationBuilder.RenameColumn(
                name: "PendingWithDesignation",
                table: "JCCRequests",
                newName: "LineManagerInitial");

            migrationBuilder.RenameColumn(
                name: "LineManagerEmail",
                table: "JCCRequests",
                newName: "HeadOfUnitPlantManagerComment");

            migrationBuilder.RenameColumn(
                name: "LineManagerApprovalStatus",
                table: "JCCRequests",
                newName: "HRBPComment");

            migrationBuilder.RenameColumn(
                name: "LineManagerApprovalDate",
                table: "JCCRequests",
                newName: "HRBPDate");

            migrationBuilder.AddColumn<bool>(
                name: "HRBPApproval",
                table: "JCCRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HeadUfUnitApproval",
                table: "JCCRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
