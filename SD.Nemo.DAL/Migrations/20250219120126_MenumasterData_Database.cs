using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class MenumasterData_Database : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "Status" },
                values: new object[,]
                {
                    { new Guid("12fa1336-63f0-4ac0-8fcf-006ee1297141"), "User Roles And Permissions", "userRolesAndPermissions", null, "/userRolesAndPermissions", "Testing", 1 },
                    { new Guid("22144069-4752-4c14-af1c-000beeb4f11c"), "Employee", "Employee", null, "/employee", "Testing", 1 },
                    { new Guid("2586cdc2-a5ec-4b6f-ad39-3e8751d39622"), "Pay", "Pay", null, "/perquisites", "Testing", 1 },
                    { new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"), "Bonus", "Bonus", null, "/bonus", "Testing", 1 },
                    { new Guid("96c848a7-e087-43ec-ad31-a67fa5904bcf"), "Salary", "Salary", null, "/salary", "Testing", 1 },
                    { new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "Income Tax", "IncomeTax", null, "/investment", "Testing", 1 },
                    { new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"), "Reimbursement", "Reimbursement", null, "/reimbursement", "Testing", 1 },
                    { new Guid("adc1ec46-6c68-410a-b198-a128ab856b31"), "Loan", "Loan", null, "/loan", "Testing", 1 },
                    { new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "Attendance & Leave", "Attendance & Leave", null, "/attendance", "Testing", 1 },
                    { new Guid("d4769139-c09e-4284-9083-9f79740c118a"), "Reports", "Reports", null, "/Reports", "Testing", 1 },
                    { new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "Master", "Master", null, "/master", "Testing", 1 },
                    { new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"), "Settings", "Settings", null, "/company", "Testing", 1 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "Status" },
                values: new object[,]
                {
                    { new Guid("0fd66e6f-2a64-468c-b5fb-6f3516e41011"), "Investment Section", "InvestmentSection", new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "/investment/investment", "Testing", 1 },
                    { new Guid("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"), "Upload", "Upload", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employee/addEmployeeAttendance", "Testing", 1 },
                    { new Guid("22244069-4752-4c14-af1c-000beeb4f11c"), "List", "List", new Guid("22144069-4752-4c14-af1c-000beeb4f11c"), "/employee/employeesList", "Testing", 1 },
                    { new Guid("22344069-4752-4c14-af1c-000beeb4f11c"), "CTC", "CTC", new Guid("22144069-4752-4c14-af1c-000beeb4f11c"), "/employee/employeeCTC", "Testing", 1 },
                    { new Guid("22444069-4752-4c14-af1c-000beeb4f11c"), "Supervisor", "Supervisor", new Guid("22144069-4752-4c14-af1c-000beeb4f11c"), "/employee/supervisor", "Testing", 1 },
                    { new Guid("2686cdc2-a5ec-4b6f-ad39-3e8751d39622"), "Perquisite", "Perquisite", new Guid("2586cdc2-a5ec-4b6f-ad39-3e8751d39622"), "/perquisites/perquisiteHead", "Testing", 1 },
                    { new Guid("38e2bbca-b8c8-428f-939d-03871711d808"), "Other Sources Of Income Head", "OtherSourcesOfIncomeHead", new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "/investment/otherSourcesOfIncomeHead", "Testing", 1 },
                    { new Guid("494cad6f-030b-4d89-9f2a-d24025e256d3"), "Role Master", "RoleMaster", new Guid("12fa1336-63f0-4ac0-8fcf-006ee1297141"), "/userRolesAndPermissions/roles", "Testing", 1 },
                    { new Guid("4a7c9836-103d-4f48-ae19-b5d0cc4ce313"), "Reimberment Type", "reimbursementType", new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"), "/reimbursement/reimbursement-list", "Testing", 1 },
                    { new Guid("5363ce6f-3e23-4a46-9db3-25e2ab750888"), "SourceMaster", "SourceMaster", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/source-master", "Testing", 1 },
                    { new Guid("7c410b14-e4ce-4807-94e5-f061240b0f7c"), "LeaveMasterSetting", "LeaveMasterSetting", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/leavemaster-list", "Testing", 1 },
                    { new Guid("7ca4ca7a-adde-4f79-bbb9-4a8d25396d33"), "Investment Option", "InvestmentOption", new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "/investment/investmentOption", "Testing", 1 },
                    { new Guid("8192f58e-1f96-4c34-8068-73f68a0cf4aa"), "Other Sources Of Income Amount", "OtherSourcesOfIncomeAmount", new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "/investment/otherSourcesOfIncomeAmount", "Testing", 1 },
                    { new Guid("8b35e287-cc2d-438a-b2e6-eeb45f233c70"), "SupervisorAttendanceDashboard", "SupervisorAttendanceDashboard", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/supervisor-attedance-leave-dashboard", "Testing", 1 },
                    { new Guid("8fd3abad-5d17-485a-b192-c91521820bc4"), "Configuration", "Configuration", new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"), "/bonus/bonus-list", "Testing", 1 },
                    { new Guid("8fd3abad-5d17-485a-b192-c91521820bc5"), "BonusRules", "BonusRules", new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"), "/bonus/bonus-rate-list", "Testing", 1 },
                    { new Guid("8fd3abad-5d17-485a-b192-c91521820bc6"), "Employee Eligibility", "EmployeeEligibility", new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"), "/bonus/employee-eligibility-list", "Testing", 1 },
                    { new Guid("8fd3abad-5d17-485a-b192-c91521820bc7"), "Management Bonus Report", "ManagementBonusReport", new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"), "/bonus/management-bonus-report", "Testing", 1 },
                    { new Guid("8fd3abad-5d17-485a-b192-c91521820bc8"), "Statutory Bonus", "StatutoryBonus", new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"), "/bonus/statutory-bonus-report", "Testing", 1 },
                    { new Guid("8fd3abad-5d17-485a-b192-c91521820bc9"), "Bonus Freeze", "BonusFreeze", new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"), "/bonus/bonus-freeze-list", "Testing", 1 },
                    { new Guid("904bb248-7963-449e-9eb6-d8dfbec79e8e"), "View", "View", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employee/employeeAttendance", "Testing", 1 },
                    { new Guid("929e181f-7cb1-433c-9c0e-4910570765da"), "LeaveMaster", "LeaveMaster", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/leave-master-list", "Testing", 1 },
                    { new Guid("934d66ea-ddb6-4ccc-a416-a302951cb6ae"), "Loan List", "LoanList", new Guid("adc1ec46-6c68-410a-b198-a128ab856b31"), "loan/loan", "Testing", 1 },
                    { new Guid("94fe850f-d059-48f2-8c2d-6833d256962b"), "Approval", "Approval", new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"), "/reimbursement/ApproveReimbusementRequest", "Testing", 1 },
                    { new Guid("95c848a7-e087-43ec-ad31-a67fa5904bcf"), "Salary Freeze", "SalaryFreeze", new Guid("96c848a7-e087-43ec-ad31-a67fa5904bcf"), "/salary/salaryFreezeList", "Testing", 1 },
                    { new Guid("97c848a7-e087-43ec-ad31-a67fa5904bcf"), "Salary Defination", "SalaryDefination", new Guid("96c848a7-e087-43ec-ad31-a67fa5904bcf"), "/salary/salaryy", "Testing", 1 },
                    { new Guid("98c848a7-e087-43ec-ad31-a67fa5904bcf"), "Salary Slip", "SalarySlip", new Guid("96c848a7-e087-43ec-ad31-a67fa5904bcf"), "/salary/salarySlip", "Testing", 1 },
                    { new Guid("99c848a7-e087-43ec-ad31-a67fa5904bcf"), "Salary Report", "SalaryReport", new Guid("96c848a7-e087-43ec-ad31-a67fa5904bcf"), "/salary/reportsalary", "Testing", 1 },
                    { new Guid("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"), "RegularizationMaster", "RegularizationMaster", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/regularization-list", "Testing", 1 },
                    { new Guid("a40d4470-4277-4f37-9dc8-8499408806a8"), "MenuMaster", "MenuMaster", new Guid("12fa1336-63f0-4ac0-8fcf-006ee1297141"), "//MenuMaster/MenuMasterList", "Testing", 1 },
                    { new Guid("b478a86d-ec26-4a63-94b2-0beb8b5be8dc"), "MIS Report", "Reimbursement MIS", new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"), "/reimbursement/mis-report", "Testing", 1 },
                    { new Guid("b557182d-0b0e-4119-b177-153a22ef9b3a"), "Reimbersament Limit", "reimbursementLimit", new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"), "/reimbursement/ReimbursementLimitComponen", "Testing", 1 },
                    { new Guid("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"), "MenuRole", "MenuRole", new Guid("12fa1336-63f0-4ac0-8fcf-006ee1297141"), "/MenuMaster/MenuRoleMapping", "Testing", 1 },
                    { new Guid("d3769139-c09e-4284-9083-9f79740c118a"), "Basic", "Basic", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), "/payRoll/salaryreport", "Testing", 1 },
                    { new Guid("d3d6b137-8187-4841-8825-c0536965c55e"), "EmployeeAttendanceDashboard", "EmployeeAttendanceDashboard", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/employee-attedance-dashboard", "Testing", 1 },
                    { new Guid("d5769139-c09e-4284-9083-9f79740c118a"), "Education", "Education", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), "/employee/educationDetailreport", "Testing", 1 },
                    { new Guid("d6769139-c09e-4284-9083-9f79740c118a"), "Contact", "Contact", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), "/employee/contactListReport", "Testing", 1 },
                    { new Guid("d7769139-c09e-4284-9083-9f79740c118a"), "Family", "Family", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), "/employee/familyDetailReport", "Testing", 1 },
                    { new Guid("d7833f80-6e5a-4442-85fe-7b59b4d8abd6"), "Investment Amount", "InvestmentAmount", new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "/investment/itInvestmentAmount", "Testing", 1 },
                    { new Guid("d8769139-c09e-4284-9083-9f79740c118a"), "Nominee", "Nominee", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), "/employee/nomineeDetailReport", "Testing", 1 },
                    { new Guid("de768a2c-349d-4345-ba10-2e09658c4358"), "Repayment", "Repayment", new Guid("adc1ec46-6c68-410a-b198-a128ab856b31"), "/loan/loanRepaymentList", "Testing", 1 },
                    { new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"), "Request", "Request", new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"), "/reimbursement/reimbursement-request", "Testing", 1 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "Status" },
                values: new object[,]
                {
                    { new Guid("df66588c-8e38-4124-ba99-16d7ca9ee185"), "Currency", "Currency", new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "/master/currency", "Testing", 1 },
                    { new Guid("df66588c-8e38-4124-ba99-16d7ca9ee186"), "Location Type", "LocationType", new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "/master/locationType", "Testing", 1 },
                    { new Guid("df66588c-8e38-4124-ba99-16d7ca9ee187"), "Lacation", "Lacation", new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "/master/location", "Testing", 1 },
                    { new Guid("df66588c-8e38-4124-ba99-16d7ca9ee188"), "Department", "Department", new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "/master/department", "Testing", 1 },
                    { new Guid("df66588c-8e38-4124-ba99-16d7ca9ee189"), "Designation", "Designation", new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "/master/designation", "Testing", 1 },
                    { new Guid("df66588c-8e38-4124-ba99-16d7ca9ee190"), "PayHead", "PayHead", new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "/payRoll/payHead", "Testing", 1 },
                    { new Guid("df66588c-8e38-4124-ba99-16d7ca9ee191"), "PayHead Group", "PayHeadGroup", new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "/payRoll/payHeadGroup", "Testing", 1 },
                    { new Guid("df66588c-8e38-4124-ba99-16d7ca9ee192"), "PayHead Template", "PayHeadTemplate", new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "/payRoll/payHeadTemplate", "Testing", 1 },
                    { new Guid("df66588c-8e38-4124-ba99-16d7ca9ee193"), "Nominee Type", "NomineeType", new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "/master/nomineeType", "Testing", 1 },
                    { new Guid("df66588c-8e38-4124-ba99-16d7ca9ee194"), "Minimun Wages", "MinimunWages", new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "/master/minimumWages", "Testing", 1 },
                    { new Guid("df66588c-8e38-4124-ba99-16d7ca9ee195"), "Minimum Wages Category", "MinimumWagesCategory", new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "/master/minimumWagesCategory", "Testing", 1 },
                    { new Guid("e53cde3a-cb5f-4bbc-972f-a3bb62cabb55"), "SourceMaster", "SourceMaster", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/source-master", "Testing", 1 },
                    { new Guid("f310197b-f0fd-4e96-bc3d-0e3cfae31029"), "Finacial Dashboard", "FinancialDashboard", new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"), "/reimbursement/finance-dashboard", "Testing", 1 },
                    { new Guid("fc79a019-bd0c-45d9-907c-2c50034926bf"), "Laon Payment", "LoanPayment", new Guid("adc1ec46-6c68-410a-b198-a128ab856b31"), "/loan/employeeLoanPayment", "Testing", 1 },
                    { new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"), "Companygroup", "Companygroup", new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"), "/company/companyGroup", "Testing", 1 },
                    { new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247044"), "Company", "Company", new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"), "/company/list", "Testing", 1 },
                    { new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"), "FinancialYear", "FinancialYear", new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"), "/utility/utility", "Testing", 1 },
                    { new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247046"), "Custom Formula", "CustomFormula", new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"), "/payRoll/customformula", "Testing", 1 },
                    { new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"), "Start Tracing", "StartTracing", new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"), "/company/tracing-view", "Testing", 1 },
                    { new Guid("fdd6ce20-2528-466c-a0d6-4291c2e913ed"), "HolidayMaster", "HolidayMaster", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/holiday-master", "Testing", 1 },
                    { new Guid("fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492"), "Other Sources Of Income Amount", "OtherSourcesOfIncomeAmount", new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "/investment/otherSourcesOfIncomeAmount", "Testing", 1 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("0fd66e6f-2a64-468c-b5fb-6f3516e41011"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22244069-4752-4c14-af1c-000beeb4f11c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22344069-4752-4c14-af1c-000beeb4f11c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22444069-4752-4c14-af1c-000beeb4f11c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("2686cdc2-a5ec-4b6f-ad39-3e8751d39622"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("38e2bbca-b8c8-428f-939d-03871711d808"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("494cad6f-030b-4d89-9f2a-d24025e256d3"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("4a7c9836-103d-4f48-ae19-b5d0cc4ce313"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("5363ce6f-3e23-4a46-9db3-25e2ab750888"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("7c410b14-e4ce-4807-94e5-f061240b0f7c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("7ca4ca7a-adde-4f79-bbb9-4a8d25396d33"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8192f58e-1f96-4c34-8068-73f68a0cf4aa"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e287-cc2d-438a-b2e6-eeb45f233c70"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc4"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc5"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc6"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc7"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc8"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc9"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("904bb248-7963-449e-9eb6-d8dfbec79e8e"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("929e181f-7cb1-433c-9c0e-4910570765da"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("934d66ea-ddb6-4ccc-a416-a302951cb6ae"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("94fe850f-d059-48f2-8c2d-6833d256962b"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("95c848a7-e087-43ec-ad31-a67fa5904bcf"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("97c848a7-e087-43ec-ad31-a67fa5904bcf"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("98c848a7-e087-43ec-ad31-a67fa5904bcf"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("99c848a7-e087-43ec-ad31-a67fa5904bcf"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a40d4470-4277-4f37-9dc8-8499408806a8"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("b478a86d-ec26-4a63-94b2-0beb8b5be8dc"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("b557182d-0b0e-4119-b177-153a22ef9b3a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d3769139-c09e-4284-9083-9f79740c118a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d3d6b137-8187-4841-8825-c0536965c55e"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d5769139-c09e-4284-9083-9f79740c118a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d6769139-c09e-4284-9083-9f79740c118a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d7769139-c09e-4284-9083-9f79740c118a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d7833f80-6e5a-4442-85fe-7b59b4d8abd6"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d8769139-c09e-4284-9083-9f79740c118a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("de768a2c-349d-4345-ba10-2e09658c4358"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee185"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee186"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee187"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee188"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee189"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee190"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee191"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee192"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee193"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee194"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee195"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("e53cde3a-cb5f-4bbc-972f-a3bb62cabb55"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("f310197b-f0fd-4e96-bc3d-0e3cfae31029"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc79a019-bd0c-45d9-907c-2c50034926bf"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247044"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247046"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fdd6ce20-2528-466c-a0d6-4291c2e913ed"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("12fa1336-63f0-4ac0-8fcf-006ee1297141"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22144069-4752-4c14-af1c-000beeb4f11c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("2586cdc2-a5ec-4b6f-ad39-3e8751d39622"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("96c848a7-e087-43ec-ad31-a67fa5904bcf"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("adc1ec46-6c68-410a-b198-a128ab856b31"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d4769139-c09e-4284-9083-9f79740c118a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"));
        }
    }
}
