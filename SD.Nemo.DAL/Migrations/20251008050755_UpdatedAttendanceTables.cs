using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class UpdatedAttendanceTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceRegularizationRequests_RegularizationTypeMasters_RegularizationTypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeAttendances_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeAttendances");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeleaveDetails_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "EmployeeleaveDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeLeavesTakens_EmployeeAllowedLeaves_EmployeeAllowedLeavesId",
                schema: "dbo",
                table: "EmployeeLeavesTakens");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveApplys_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveTypeMasters_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropTable(
                name: "EmployeeAllowedLeaves",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LeaveRequestStatuses",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LeaveSettingMasters",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Weeklyoffs",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LeavesPolicies",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "AttendenceModuleSetups",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LeavesType",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_LeaveTypeMasters_EmployeeId",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropIndex(
                name: "IX_LeaveApplys_LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeLeavesTakens_EmployeeAllowedLeavesId",
                schema: "dbo",
                table: "EmployeeLeavesTakens");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceRegularizationRequests_LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceRegularizationRequests_LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropColumn(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropColumn(
                name: "EmployeeAllowedLeavesId",
                schema: "dbo",
                table: "EmployeeLeavesTakens");

            migrationBuilder.DropColumn(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "RegularizationTypeName",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.RenameColumn(
                name: "LeavetypeName",
                schema: "dbo",
                table: "LeaveTypeMasters",
                newName: "LeaveTypeName");

            migrationBuilder.RenameColumn(
                name: "LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys",
                newName: "LeaveTypeMasterId");

            migrationBuilder.RenameIndex(
                name: "IX_LeaveApplys_LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys",
                newName: "IX_LeaveApplys_LeaveTypeMasterId");

            migrationBuilder.RenameColumn(
                name: "LeavetypeId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                newName: "LeaveYearId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeleaveDetails_LeavetypeId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                newName: "IX_EmployeeleaveDetails_LeaveYearId");

            migrationBuilder.RenameColumn(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeAttendances",
                newName: "LeaveYearId");

            migrationBuilder.RenameColumn(
                name: "Statu",
                schema: "dbo",
                table: "EmployeeAttendances",
                newName: "Status");

            //migrationBuilder.RenameIndex(
            //    name: "IX_EmployeeAttendances_UtilityFinancialYearId",
            //    schema: "dbo",
            //    table: "EmployeeAttendances",
            //    newName: "IX_EmployeeAttendances_LeaveYearId");

            migrationBuilder.RenameColumn(
                name: "DateOfRegularization",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                newName: "StartDate");

            migrationBuilder.AddColumn<int>(
                name: "AccrualDay",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "AccrualFrequency",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ProRatedAccrual",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ProbationLeaveAccrual",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "ProbationPeriod",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "RegularLeaveAccrual",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<Guid>(
                name: "EmployeeAttendanceId",
                schema: "dbo",
                table: "LeaveApplys",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LeaveTypeMasterId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "RegularizationTypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "ApprovedBy",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeleaveDetails_LeaveTypeMasterId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                column: "LeaveTypeMasterId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceRegularizationRequests_RegularizationTypeMasters_RegularizationTypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                column: "RegularizationTypeId",
                principalSchema: "dbo",
                principalTable: "RegularizationTypeMasters",
                principalColumn: "RegularizationTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeAttendances_LeaveYears_LeaveYearId",
                schema: "dbo",
                table: "EmployeeAttendances",
                column: "LeaveYearId",
                principalSchema: "dbo",
                principalTable: "LeaveYears",
                principalColumn: "LeaveYearId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeleaveDetails_LeaveTypeMasters_LeaveTypeMasterId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                column: "LeaveTypeMasterId",
                principalSchema: "dbo",
                principalTable: "LeaveTypeMasters",
                principalColumn: "LeavetypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeleaveDetails_LeaveYears_LeaveYearId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                column: "LeaveYearId",
                principalSchema: "dbo",
                principalTable: "LeaveYears",
                principalColumn: "LeaveYearId");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "EmployeeAttendanceId",
                principalSchema: "dbo",
                principalTable: "EmployeeAttendances",
                principalColumn: "EmployeeAttendanceId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveApplys_LeaveTypeMasters_LeaveTypeMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "LeaveTypeMasterId",
                principalSchema: "dbo",
                principalTable: "LeaveTypeMasters",
                principalColumn: "LeavetypeId");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceRegularizationRequests_RegularizationTypeMasters_RegularizationTypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeAttendances_LeaveYears_LeaveYearId",
                schema: "dbo",
                table: "EmployeeAttendances");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeleaveDetails_LeaveTypeMasters_LeaveTypeMasterId",
                schema: "dbo",
                table: "EmployeeleaveDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeleaveDetails_LeaveYears_LeaveYearId",
                schema: "dbo",
                table: "EmployeeleaveDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveApplys_LeaveTypeMasters_LeaveTypeMasterId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveTypeMasters_EmployeeBasicDetailes_EmployeeBasicDetailEmployeeId",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropTable(
                name: "ExternalApiConfigs",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SandBoxAPIResponses",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "TenantTDSSubscriptions",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "SandBoxAPIRequests",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_LeaveTypeMasters_EmployeeBasicDetailEmployeeId",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeleaveDetails_LeaveTypeMasterId",
                schema: "dbo",
                table: "EmployeeleaveDetails");

            migrationBuilder.DropColumn(
                name: "AccrualDay",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropColumn(
                name: "AccrualFrequency",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropColumn(
                name: "EmployeeBasicDetailEmployeeId",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropColumn(
                name: "ProRatedAccrual",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropColumn(
                name: "ProbationLeaveAccrual",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropColumn(
                name: "ProbationPeriod",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropColumn(
                name: "RegularLeaveAccrual",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropColumn(
                name: "LeaveTypeMasterId",
                schema: "dbo",
                table: "EmployeeleaveDetails");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "EndDate",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.RenameColumn(
                name: "LeaveTypeName",
                schema: "dbo",
                table: "LeaveTypeMasters",
                newName: "LeavetypeName");

            migrationBuilder.RenameColumn(
                name: "LeaveTypeMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                newName: "LeavetypeId");

            migrationBuilder.RenameIndex(
                name: "IX_LeaveApplys_LeaveTypeMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                newName: "IX_LeaveApplys_LeavetypeId");

            migrationBuilder.RenameColumn(
                name: "LeaveYearId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                newName: "LeavetypeId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeleaveDetails_LeaveYearId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                newName: "IX_EmployeeleaveDetails_LeavetypeId");

            migrationBuilder.RenameColumn(
                name: "Status",
                schema: "dbo",
                table: "EmployeeAttendances",
                newName: "Statu");

            migrationBuilder.RenameColumn(
                name: "LeaveYearId",
                schema: "dbo",
                table: "EmployeeAttendances",
                newName: "UtilityFinancialYearId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeAttendances_LeaveYearId",
                schema: "dbo",
                table: "EmployeeAttendances",
                newName: "IX_EmployeeAttendances_UtilityFinancialYearId");

            migrationBuilder.RenameColumn(
                name: "StartDate",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                newName: "DateOfRegularization");

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeId",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "EmployeeAttendanceId",
                schema: "dbo",
                table: "LeaveApplys",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeAllowedLeavesId",
                schema: "dbo",
                table: "EmployeeLeavesTakens",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "RegularizationTypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RegularizationTypeName",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "AttendenceModuleSetups",
                schema: "dbo",
                columns: table => new
                {
                    AttendenceModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FlexibleWeeklyOff = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WorkWeekEnd = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WorkWeekStart = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendenceModuleSetups", x => x.AttendenceModuleId);
                    table.ForeignKey(
                        name: "FK_AttendenceModuleSetups_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LeaveRequestStatuses",
                schema: "dbo",
                columns: table => new
                {
                    LeaveRequestid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegularizationRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegularizationTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApproverStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateofApprover = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveRequestStatuses", x => x.LeaveRequestid);
                    table.ForeignKey(
                        name: "FK_LeaveRequestStatuses_AttendanceRegularizationRequests_RegularizationRequestId",
                        column: x => x.RegularizationRequestId,
                        principalSchema: "dbo",
                        principalTable: "AttendanceRegularizationRequests",
                        principalColumn: "RegularizationRequestId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LeaveRequestStatuses_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LeaveRequestStatuses_RegularizationTypeMasters_RegularizationTypeId",
                        column: x => x.RegularizationTypeId,
                        principalSchema: "dbo",
                        principalTable: "RegularizationTypeMasters",
                        principalColumn: "RegularizationTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LeaveSettingMasters",
                schema: "dbo",
                columns: table => new
                {
                    LeaveSettingMasterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccrualDay = table.Column<int>(type: "int", nullable: false),
                    AccrualFrequency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LeaveType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProRatedAccrual = table.Column<int>(type: "int", nullable: false),
                    ProbationLeaveAccrual = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProbationPeriod = table.Column<int>(type: "int", nullable: false),
                    RegularLeaveAccrual = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveSettingMasters", x => x.LeaveSettingMasterId);
                    table.ForeignKey(
                        name: "FK_LeaveSettingMasters_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LeavesTypes",
                schema: "dbo",
                columns: table => new
                {
                    LeavesTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LeaveDisplayname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LeaveTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeavesTypes", x => x.LeavesTypeId);
                });

            migrationBuilder.CreateTable(
                name: "Weeklyoffs",
                schema: "dbo",
                columns: table => new
                {
                    weeklyoffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AttendenceModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WeeklyOffDay = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Weeklyoffs", x => x.weeklyoffId);
                    table.ForeignKey(
                        name: "FK_Weeklyoffs_AttendenceModuleSetups_AttendenceModuleId",
                        column: x => x.AttendenceModuleId,
                        principalSchema: "dbo",
                        principalTable: "AttendenceModuleSetups",
                        principalColumn: "AttendenceModuleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LeavesPolicies",
                schema: "dbo",
                columns: table => new
                {
                    LeavesPolicyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LeavesTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Frequency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoOfLeavesAllowed = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeavesPolicies", x => x.LeavesPolicyId);
                    table.ForeignKey(
                        name: "FK_LeavesPolicies_LeavesTypes_LeavesTypeId",
                        column: x => x.LeavesTypeId,
                        principalSchema: "dbo",
                        principalTable: "LeavesTypes",
                        principalColumn: "LeavesTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAllowedLeaves",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeAllowedLeavesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LeavesPolicyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeAllowedLeaves", x => x.EmployeeAllowedLeavesId);
                    table.ForeignKey(
                        name: "FK_EmployeeAllowedLeaves_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeAllowedLeaves_LeavesPolicies_LeavesPolicyId",
                        column: x => x.LeavesPolicyId,
                        principalSchema: "dbo",
                        principalTable: "LeavesPolicies",
                        principalColumn: "LeavesPolicyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LeaveTypeMasters_EmployeeId",
                schema: "dbo",
                table: "LeaveTypeMasters",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveApplys_LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "LeaveSettingMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLeavesTakens_EmployeeAllowedLeavesId",
                schema: "dbo",
                table: "EmployeeLeavesTakens",
                column: "EmployeeAllowedLeavesId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRegularizationRequests_LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                column: "LeaveSettingMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRegularizationRequests_LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                column: "LeavetypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendenceModuleSetups_CompanyBranchId",
                schema: "dbo",
                table: "AttendenceModuleSetups",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAllowedLeaves_EmployeeId",
                schema: "dbo",
                table: "EmployeeAllowedLeaves",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAllowedLeaves_LeavesPolicyId",
                schema: "dbo",
                table: "EmployeeAllowedLeaves",
                column: "LeavesPolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequestStatuses_EmployeeId",
                schema: "dbo",
                table: "LeaveRequestStatuses",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequestStatuses_RegularizationRequestId",
                schema: "dbo",
                table: "LeaveRequestStatuses",
                column: "RegularizationRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequestStatuses_RegularizationTypeId",
                schema: "dbo",
                table: "LeaveRequestStatuses",
                column: "RegularizationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveSettingMasters_CompanyBranchId",
                schema: "dbo",
                table: "LeaveSettingMasters",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_LeavesPolicies_LeavesTypeId",
                schema: "dbo",
                table: "LeavesPolicies",
                column: "LeavesTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Weeklyoffs_AttendenceModuleId",
                schema: "dbo",
                table: "Weeklyoffs",
                column: "AttendenceModuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                column: "LeaveSettingMasterId",
                principalSchema: "dbo",
                principalTable: "LeaveSettingMasters",
                principalColumn: "LeaveSettingMasterId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                column: "LeavetypeId",
                principalSchema: "dbo",
                principalTable: "LeaveTypeMasters",
                principalColumn: "LeavetypeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceRegularizationRequests_RegularizationTypeMasters_RegularizationTypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                column: "RegularizationTypeId",
                principalSchema: "dbo",
                principalTable: "RegularizationTypeMasters",
                principalColumn: "RegularizationTypeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeAttendances_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeAttendances",
                column: "UtilityFinancialYearId",
                principalSchema: "dbo",
                principalTable: "UtilityFinancialYears",
                principalColumn: "UtilityFinancialYearId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeleaveDetails_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                column: "LeavetypeId",
                principalSchema: "dbo",
                principalTable: "LeaveTypeMasters",
                principalColumn: "LeavetypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeLeavesTakens_EmployeeAllowedLeaves_EmployeeAllowedLeavesId",
                schema: "dbo",
                table: "EmployeeLeavesTakens",
                column: "EmployeeAllowedLeavesId",
                principalSchema: "dbo",
                principalTable: "EmployeeAllowedLeaves",
                principalColumn: "EmployeeAllowedLeavesId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "EmployeeAttendanceId",
                principalSchema: "dbo",
                principalTable: "EmployeeAttendances",
                principalColumn: "EmployeeAttendanceId");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "LeaveSettingMasterId",
                principalSchema: "dbo",
                principalTable: "LeaveSettingMasters",
                principalColumn: "LeaveSettingMasterId");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveApplys_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "LeavetypeId",
                principalSchema: "dbo",
                principalTable: "LeaveTypeMasters",
                principalColumn: "LeavetypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveTypeMasters_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "LeaveTypeMasters",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
