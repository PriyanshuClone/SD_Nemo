using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddGroupTennatEmployee : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_TenantTDSSubscription_CompanyBranches_BranchID",
            //    schema: "dbo",
            //    table: "TenantTDSSubscription");

            //migrationBuilder.DropTable(
            //    name: "Weeklyoff",
            //    schema: "dbo");

            //migrationBuilder.DropTable(
            //    name: "TblAttendenceModuleSetup",
            //    schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeContactDetailes_Email",
                schema: "dbo",
                table: "EmployeeContactDetailes");

            //migrationBuilder.RenameTable(
            //    name: "TenantTDSSubscription",
            //    schema: "dbo",
            //    newName: "TenantTDSSubscriptions",
            //    newSchema: "dbo");

            //migrationBuilder.RenameIndex(
            //    name: "IX_TenantTDSSubscription_BranchID",
            //    schema: "dbo",
            //    table: "TenantTDSSubscriptions",
            //    newName: "IX_TenantTDSSubscriptions_BranchID");

            migrationBuilder.AlterColumn<string>(
                name: "ShiftName",
                schema: "dbo",
                table: "Shifts",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PayHeadTemplateName",
                schema: "dbo",
                table: "PayHeadTemplates",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PayHeadName",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PayHeadGroupName",
                schema: "dbo",
                table: "PayHeadGroups",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "LeaveTypeName",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "GroupTenant",
                schema: "dbo",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeCode",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "DepartmentName",
                schema: "dbo",
                table: "Departments",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CompanyGroupName",
                schema: "dbo",
                table: "CompanyGroups",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CompanyBranchName",
                schema: "dbo",
                table: "CompanyBranches",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            //migrationBuilder.AddColumn<Guid>(
            //    name: "LeaveTypeMasterId",
            //    schema: "dbo",
            //    table: "TenantTDSSubscriptions",
            //    type: "uniqueidentifier",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "SchemaName",
            //    schema: "dbo",
            //    table: "TenantTDSSubscriptions",
            //    type: "nvarchar(max)",
            //    nullable: false,
            //    defaultValue: "");

            //migrationBuilder.AddColumn<int>(
            //    name: "Year",
            //    schema: "dbo",
            //    table: "TenantTDSSubscriptions",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.AddPrimaryKey(
            //    name: "PK_TenantTDSSubscriptions",
            //    schema: "dbo",
            //    table: "TenantTDSSubscriptions",
            //    column: "TenantTDSSubscriptionID");

            migrationBuilder.CreateIndex(
                name: "IX_Shifts_ShiftName",
                schema: "dbo",
                table: "Shifts",
                column: "ShiftName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplates_PayHeadTemplateName",
                schema: "dbo",
                table: "PayHeadTemplates",
                column: "PayHeadTemplateName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PayHeads_PayHeadName",
                schema: "dbo",
                table: "PayHeads",
                column: "PayHeadName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadGroups_PayHeadGroupName",
                schema: "dbo",
                table: "PayHeadGroups",
                column: "PayHeadGroupName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeaveTypeMasters_LeaveTypeName",
                schema: "dbo",
                table: "LeaveTypeMasters",
                column: "LeaveTypeName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeContactDetailes_Email",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_EmployeeCode",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "EmployeeCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departments_DepartmentName",
                schema: "dbo",
                table: "Departments",
                column: "DepartmentName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyGroups_CompanyGroupName",
                schema: "dbo",
                table: "CompanyGroups",
                column: "CompanyGroupName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyBranches_CompanyBranchName",
                schema: "dbo",
                table: "CompanyBranches",
                column: "CompanyBranchName",
                unique: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_TenantTDSSubscriptions_LeaveTypeMasterId",
            //    schema: "dbo",
            //    table: "TenantTDSSubscriptions",
            //    column: "LeaveTypeMasterId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_TenantTDSSubscriptions_CompanyBranches_BranchID",
            //    schema: "dbo",
            //    table: "TenantTDSSubscriptions",
            //    column: "BranchID",
            //    principalSchema: "dbo",
            //    principalTable: "CompanyBranches",
            //    principalColumn: "CompanyBranchId",
            //    onDelete: ReferentialAction.Cascade);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_TenantTDSSubscriptions_LeaveTypeMasters_LeaveTypeMasterId",
            //    schema: "dbo",
            //    table: "TenantTDSSubscriptions",
            //    column: "LeaveTypeMasterId",
            //    principalSchema: "dbo",
            //    principalTable: "LeaveTypeMasters",
            //    principalColumn: "LeavetypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TenantTDSSubscriptions_CompanyBranches_BranchID",
                schema: "dbo",
                table: "TenantTDSSubscriptions");

            migrationBuilder.DropForeignKey(
                name: "FK_TenantTDSSubscriptions_LeaveTypeMasters_LeaveTypeMasterId",
                schema: "dbo",
                table: "TenantTDSSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_Shifts_ShiftName",
                schema: "dbo",
                table: "Shifts");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadTemplates_PayHeadTemplateName",
                schema: "dbo",
                table: "PayHeadTemplates");

            migrationBuilder.DropIndex(
                name: "IX_PayHeads_PayHeadName",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadGroups_PayHeadGroupName",
                schema: "dbo",
                table: "PayHeadGroups");

            migrationBuilder.DropIndex(
                name: "IX_LeaveTypeMasters_LeaveTypeName",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeContactDetailes_Email",
                schema: "dbo",
                table: "EmployeeContactDetailes");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeBasicDetailes_EmployeeCode",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropIndex(
                name: "IX_Departments_DepartmentName",
                schema: "dbo",
                table: "Departments");

            migrationBuilder.DropIndex(
                name: "IX_CompanyGroups_CompanyGroupName",
                schema: "dbo",
                table: "CompanyGroups");

            migrationBuilder.DropIndex(
                name: "IX_CompanyBranches_CompanyBranchName",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TenantTDSSubscriptions",
                schema: "dbo",
                table: "TenantTDSSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_TenantTDSSubscriptions_LeaveTypeMasterId",
                schema: "dbo",
                table: "TenantTDSSubscriptions");

            migrationBuilder.DropColumn(
                name: "GroupTenant",
                schema: "dbo",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "LeaveTypeMasterId",
                schema: "dbo",
                table: "TenantTDSSubscriptions");

            migrationBuilder.DropColumn(
                name: "SchemaName",
                schema: "dbo",
                table: "TenantTDSSubscriptions");

            migrationBuilder.DropColumn(
                name: "Year",
                schema: "dbo",
                table: "TenantTDSSubscriptions");

            migrationBuilder.RenameTable(
                name: "TenantTDSSubscriptions",
                schema: "dbo",
                newName: "TenantTDSSubscription",
                newSchema: "dbo");

            migrationBuilder.RenameIndex(
                name: "IX_TenantTDSSubscriptions_BranchID",
                schema: "dbo",
                table: "TenantTDSSubscription",
                newName: "IX_TenantTDSSubscription_BranchID");

            migrationBuilder.AlterColumn<string>(
                name: "ShiftName",
                schema: "dbo",
                table: "Shifts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "PayHeadTemplateName",
                schema: "dbo",
                table: "PayHeadTemplates",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "PayHeadName",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "PayHeadGroupName",
                schema: "dbo",
                table: "PayHeadGroups",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "LeaveTypeName",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeCode",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "DepartmentName",
                schema: "dbo",
                table: "Departments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CompanyGroupName",
                schema: "dbo",
                table: "CompanyGroups",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CompanyBranchName",
                schema: "dbo",
                table: "CompanyBranches",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateTable(
                name: "TblAttendenceModuleSetup",
                schema: "dbo",
                columns: table => new
                {
                    TempId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.UniqueConstraint("AK_TblAttendenceModuleSetup_TempId1", x => x.TempId1);
                });

            migrationBuilder.CreateTable(
                name: "Weeklyoff",
                schema: "dbo",
                columns: table => new
                {
                    AttendenceModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchemaName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    weeklyoffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "FK_Weeklyoff_TblAttendenceModuleSetup_AttendenceModuleId",
                        column: x => x.AttendenceModuleId,
                        principalSchema: "dbo",
                        principalTable: "TblAttendenceModuleSetup",
                        principalColumn: "TempId1",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeContactDetailes_Email",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                column: "Email");

            migrationBuilder.AddForeignKey(
                name: "FK_TenantTDSSubscription_CompanyBranches_BranchID",
                schema: "dbo",
                table: "TenantTDSSubscription",
                column: "BranchID",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
