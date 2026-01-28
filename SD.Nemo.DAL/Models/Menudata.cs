using QuestPDF;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class Menudata
    {
        private static MenuMaster CreateMenu(Guid id, int srno, string name, string displayName, string path, string remarks, int status, Guid? parentId)
        {
            return new MenuMaster
            {
                MenuID = id,
                SrNo = srno,
                MenuName = name,
                MenuDisplayName = displayName,
                MenuPath = path,
                Remarks = remarks,
                Status = status,
                MenuParentId = parentId
            };
        }

        public static List<MenuMaster> Menus = new List<MenuMaster>
        {
            //master
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184"),1,"Master","Master","/master", "Testing", 1,null),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee185"),2,"Currency","Currency","/master/currency", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee186"),3,"LocationType","Location Type","/master/locationType", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee187"),4,"Lacation","Location","/master/location", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee188"),5,"Department","Department","/master/department", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee189"),6, "Designation","Designation","/master/designation", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),

           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee191"),7,"PayHeadGroup","Pay Head Group","/payRoll/payHeadGroup", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee190"),8,"PayHead","Pay Head","/payRoll/payHead", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee192"),9, "PayHeadTemplate","Pay Head Template","/payRoll/payHeadTemplate", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),

           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee193"),10,"NomineeType","Relation Type","/master/nomineeType", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee195"),11,"MinimumWagesCategory","Minimum Wages Category","/master/minimumWagesCategory", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee194"),12,"MinimunWages","Minimum Wages","/master/minimumWages", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee196"),13,"BankMaster","Bank","/master/bankMasterList", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-5124-ba99-16d7ca9ee196"),111,"ProbationSetting","Probation Setting","/master/branch-probation-setting", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),

           CreateMenu(Guid.Parse("929e181f-7cb1-833c-9c0e-4910570765da"),115, "ESIContributionPeriod", "ESI Contribution Period", "/master/esiCalculationMonthLimit", "Testing", 1, Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           
           //Setting
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"),14, "Settings","Settings","/company", "Testing", 1,null),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"),15,"Companygroup","Company Group","/company/companyGroup", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247044"),16,"Company","Company","/company/list", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247048"),17,"Workspace","Workspace","/company/workspace", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"),19,"FinancialYear","Financial Year","/utility/utility", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),
           CreateMenu( Guid.Parse("929e181f-7cb1-433c-9c0e-4910570765da"),113,"LeaveYear","Leave Year","/utility/leaveYear", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"),114,"StartTracing","Start Tracing","/company/tracing-view", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),


           //Employee
           CreateMenu( Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c"),20,"Employee","Employee","/employee", "Testing", 1,null),
           CreateMenu( Guid.Parse("22244069-4752-4c14-af1c-000beeb4f11c"),21,"List","List","/employee/employeesList", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),
           CreateMenu( Guid.Parse("22344069-4752-4c14-af1c-000beeb4f11c"),22,"CTC","CTC","/employee/employeeCTC", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),
           CreateMenu( Guid.Parse("22444069-4752-4c14-af1c-000beeb4f11c"),23,"TDS","TDS","/employee/employeeTdsList", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),
           CreateMenu( Guid.Parse("22544069-4752-4c14-af1c-000beeb4f11c"),24,"AnnualComponent","Annual Components","/employee/employeeAnnualBonus", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),
           CreateMenu( Guid.Parse("22644069-4752-4c14-af1c-000beeb4f11c"),98,"Appraisel-letter","Appraisal Letter","/employee/appraisel-letter", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),
           CreateMenu( Guid.Parse("22744069-4752-4c14-af1c-000beeb4f11c"),99,"OnBoarding","Onboarding","/employee/dashboardOnboarding", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),
           CreateMenu( Guid.Parse("22844069-4752-4c14-af1c-000beeb4f11c"),101,"BiometricAllocation","Biometric Allocation","/employee/employeeBiometric", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),


            // AttendenceSource And Leave
           CreateMenu(Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576"),25,"Attendance & Leave", "ALMS", "/attendance", "Testing", 1, null),
           CreateMenu(Guid.Parse("fdd6ce20-2528-466c-a0d6-4295c2e913ed"),26, "Policy", "Policy", "/attendance/policy", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("fdd6ce20-2528-466c-a0d6-4291c2e913ed"),27, "HolidayMaster", "Holiday Master", "/attendance/holiday-master", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("e53cde3a-cb5f-4bbc-972f-a3bb62cabb55"),28, "SourceMaster", "Attendance Source", "/attendance/source-master", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("904bb248-7963-449e-9eb6-d8dfbec79e8e"),29, "Biometric", "Biometric", "/employee/employeeBiometric", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("8b35e357-cc2d-438a-b2e6-eeb45f243c70"),31, "Shift-master", "Shift master", "/attendance/shift-master", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("8b35e358-cc2d-438a-b2e6-eeb45f243c70"),32, "Shift-allocation", "Shift allocation", "/attendance/shift-allocation", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("8b35e358-cc2d-438a-b2e6-eeb45f243c76"),33, "RegularizationType", "Regularization Type", "/attendance/regularization-list", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),

           CreateMenu(Guid.Parse("7c410b14-e4ce-4807-94e5-f061240b0f7c"),34, "LeaveMasterSetting", "Leave Master Setting", "/attendance/leavemaster-list", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),

           CreateMenu(Guid.Parse("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"),35, "Leave Detail", "Leave Balances", "/attendance/employee-leave-details", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"),103, "Daily Summary", "Daily Summary", "/employeeSelfService/shift-wise-attendance", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("8b35e347-cc2d-438a-b2e6-eeb45f243c70"),104, "View", "View Attendance By System", "/employee/employeeAttendance", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("d3d6b137-8187-4841-8825-c0536965c55e"),105, "Upload Attendance By Sheet", "Upload Attendance By Sheet", "/employee/addEmployeeAttendanceBysheet", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           //CreateMenu(Guid.Parse("8b35e287-cc2d-438a-b2e6-eeb45f233c70"),105, "View Attendance By Sheet", "View Attendance By Sheet", "/employee/employeeAttendanceBysheet", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("8b35e362-cc2d-438a-b2e6-eeb45f243c70"),109, "Overtime", "Overtime", "/attendance/overtime-list", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),



           //Salary
           CreateMenu(Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf"),36,"Salary","Salary","/salary", "Testing", 1,null),
           CreateMenu( Guid.Parse("97c848a7-e087-43ec-ad31-a67fa5904bcf"),37,"SalaryDefination","Definition","/salary/salaryy", "Testing", 1,Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf")),
           CreateMenu( Guid.Parse("98c848a7-e087-43ec-ad31-a67fa5904bcf"),38,"SalarySlip","Slip","/salary/salarySlip", "Testing", 1,Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf")),
           CreateMenu( Guid.Parse("95c848a7-e087-43ec-ad31-a67fa5904bcf"),39,"SalaryFreeze","Freeze","/salary/salaryFreezeList", "Testing", 1,Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf")),

           //Loan
           CreateMenu(Guid.Parse("adc1ec46-6c68-410a-b198-a128ab856b31"),40, "Loan", "Loan", "/loan", "Testing", 1, null),
           CreateMenu(Guid.Parse("934d66ea-ddb6-4ccc-a416-a302951cb6ae"),41, "Loan List", "List", "loan/loan", "Testing", 1, Guid.Parse("adc1ec46-6c68-410a-b198-a128ab856b31")),
           CreateMenu(Guid.Parse("fc79a019-bd0c-45d9-907c-2c50034926bf"),42, "Laon Payment", "Payment", "/loan/employeeLoanPayment", "Testing", 1, Guid.Parse("adc1ec46-6c68-410a-b198-a128ab856b31")),
           CreateMenu(Guid.Parse("de768a2c-349d-4345-ba10-2e09658c4358"),43, "Repayment", "Repayment", "/loan/loanRepaymentList", "Testing", 1, Guid.Parse("adc1ec46-6c68-410a-b198-a128ab856b31")),

           //Report
           CreateMenu( Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a"),44,"Reports","Reports","/Reports", "Testing", 1,null),
           CreateMenu( Guid.Parse("d3769139-c09e-4284-9083-9f79740c118a"),45,"Basic","Basic","/payRoll/salaryreport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d5769139-c09e-4284-9083-9f79740c118a"),46,"Education","Education","/employee/educationDetailreport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d6769139-c09e-4284-9083-9f79740c118a"),47,"Contact","Contact","/employee/contactListReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d7769139-c09e-4284-9083-9f79740c118a"),48,"Family","Family","/employee/familyDetailReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d8769139-c09e-4284-9083-9f79740c118a"),49,"Nominee","Nominee","/employee/nomineeDetailReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d9769139-c09e-4284-9083-9f79740c118a"),50,"ExtensionReport","Extension","/payRoll/extensionReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d2769139-c09e-4284-9083-9f79740c118a"),51,"ManpowerReport","Manpower","/payRoll/manpowerReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d1769139-c09e-4284-9083-9f79740c118a"),52,"PFReport","PF","/payRoll/pfReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d1169139-c09e-4284-9083-9f79740c118a"),53,"ESI Report","ESI","/payRoll/esiReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("99c848a7-e087-43ec-ad31-a67fa5904bcf"),54,"SalaryReport","Salary","/salary/reportsalary", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("94c848a7-e087-43ec-ad31-a67fa5904bcf"),55,"Salaryadvancereport","Salary Advance","/salary/salaryadvancereport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu(Guid.Parse("de788a2c-349d-4345-ba10-2e09658c4358"),56, "Loan Report", "Loan", "/loan/loanManagement", "Testing", 1, Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu(Guid.Parse("8b35e361-cc2d-438a-b2e6-eeb45f243c70"),57, "Shift-Report", "Shift", "/attendance/shift-report", "Testing", 1, Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc7"),58,"ManagementBonusReport","Bonus","/bonus/bonus-report", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           //CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc8"),59,"StatutoryBonus","Statutory Bonus","/bonus/statutory-bonus-report", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu(Guid.Parse("b478a86d-ec26-4a63-94b2-0beb8b5be8dc"),108, "Reimbursement MIS", "Reimbursement MIS", "/reimbursement/mis-report", "Testing", 1, Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),

           //Bonus
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3"),60,"Bonus","Bonus","/bonus", "Testing", 1,null),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc4"),61,"Configuration","Configuration","/bonus/bonus-list", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc5"),62,"BonusRules","Rules","/bonus/bonus-rate-list", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc6"),63,"EmployeeEligibility","Eligible Employees","/bonus/employee-eligibility-list", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc9"),64,"BonusFreeze","Freeze","/bonus/bonus-freeze-list", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd4abad-5d17-485a-b192-c91521820bc9"),65,"BonusDisbursement","Disbursement","/bonus/bonus-disbursement", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           
            //Rimbursement
            CreateMenu(Guid.Parse("a02167e2-a61e-44a1-8310-e0a08a71888f"),66,"Reimbursement", "Reimbursement", "/reimbursement", "Testing", 1, null),
            CreateMenu(Guid.Parse("4a7c9836-103d-4f48-ae19-b5d0cc4ce313"),67, "reimbursementType", "Type", "/reimbursement/reimbursement-list", "Testing", 1, Guid.Parse("a02167e2-a61e-44a1-8310-e0a08a71888f")),
            CreateMenu(Guid.Parse("b557182d-0b0e-4119-b177-153a22ef9b3a"),68, "reimbursementLimit", "Limit", "/reimbursement/ReimbursementLimitComponent", "Testing", 1, Guid.Parse("a02167e2-a61e-44a1-8310-e0a08a71888f")),
            CreateMenu(Guid.Parse("f310197b-f0fd-4e96-bc3d-0e3cfae31029"),69, "FinancialDashboard", "Financial Dashboard", "/reimbursement/finance-dashboard", "Testing", 1, Guid.Parse("a02167e2-a61e-44a1-8310-e0a08a71888f")),

           // EmployeeSelfService
           CreateMenu(Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576"),70, "EmployeeSelfService", "ESS Portal", "/employeeSelfService", "Testing", 1, null),
           CreateMenu(Guid.Parse("a81b9bd6-14a4-4e72-9781-a465aabb3576"),71, "Attendance Dashboard", "Dashboard", "/employeeSelfService/dashboard", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a84b9bd6-14a4-4e72-9781-a465aabb3576"),72, "Attendance", "Attendance", "/employeeSelfService/attendance", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("5363ce6f-3e23-4a46-9db3-25e2ab750888"),73, "Employee Movement", "Movement Register", "/attendance/employee-movement", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a84b7bd6-14a4-4e72-9781-a465aabb3576"),74, "Monthly Attendance", "Monthly Attendance", "/attendance/monthly-attendance", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a87b9bd6-14a4-4e72-9781-a465aabb3576"),75, "EmployeeDirectory", "Employee Directory", "/employeeSelfService/directory", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a82b9bd6-14a4-4e72-9781-a465aabb3576"),76, "MyProfile", "My Profile", "/employeeSelfService/addEmployeeProfileInfo", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a85b9bd6-14a4-4e72-9781-a465aabb3576"),77, "PaySummary", "Salary Slip", "/employeeSelfService/salary&Tax", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a83b4bd6-14a4-5e72-9781-a465aabb3576"),78, "Regularization Approval", "Regularization Approval", "/attendance/supervisor-attedance-leave-dashboard", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("8b35e359-cc2d-438a-b2e6-eeb45f243c70"),79, "Shift-Change-Requests", "Shift Change Requests", "/attendance/shift-change-requests", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("8b35e360-cc2d-438a-b2e6-eeb45f243c70"),81, "Shift-Change-Approvals", "Shift Change Approvals", "/attendance/shift-change-approval", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("8b35e363-cc2d-438a-b2e6-eeb45f243c70"),82, "OverTimeApproval", "OverTime Approval", "/attendance/overtime-approval", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a83b9bd6-14a4-4e72-9781-a465aabb3576"),83, "Leave Apply", "Leave Apply", "/employeeSelfService/leave-management", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a83b4bd6-14a4-4e72-9781-a465aabb3576"),84, "Leave Approval", "Leave Approval", "/attendance/leave-approval", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a86b9bd6-14a4-4e72-9781-a465aabb3576"),85, "SalaryAdvance", "Loan Apply", "/employeeSelfService/salaryAdvance", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a83b5bd6-14a4-4e72-9781-a465aabb3576"),86, "Loan Approval", "Loan Approval", "/loan/loanSupervisor", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("df65a9d2-1413-4e71-bc21-43cd4cc73e78"),100, "Reimbursement Claim", "Reimbursement Claim", "/reimbursement/reimbursement-request", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("94fe850f-d059-48f2-8c2d-6833d256962b"),106, "Approval", "Reimbursement Approval", "/reimbursement/ApproveReimbusementRequest", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a89b9bd6-14a4-4e72-9781-a465aabb3576"),107, "Documents", "Documents", "/employeeSelfService/documents", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a91b9bd6-14a4-4e72-9781-a465aabb3576"),110, "Help", "Help", "/employeeSelfService/help", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a90b9bd6-14a4-4e72-9781-a465aabb3576"),112, "Settings", "Settings", "/employeeSelfService/settings", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a81b9bd6-14a4-4e72-9681-a465aabb3576"),116, "UserManagement", "User Management", "/authentication/admin/user-management", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           
           //userRolesAndPermissions
            CreateMenu(Guid.Parse("12fa1336-63f0-4ac0-8fcf-006ee1297141"),88, "userRolesAndPermissions", "Access Rights", "/userRolesAndPermissions", "Testing", 1, null),
            CreateMenu(Guid.Parse("494cad6f-030b-4d89-9f2a-d24025e256d3"),90, "RoleMaster", "Roles", "/userRolesAndPermissions/roles", "Testing", 1, Guid.Parse("12fa1336-63f0-4ac0-8fcf-006ee1297141")),
            CreateMenu(Guid.Parse("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"),91, "MenuRole", "Map Roles", "/MenuMaster/MenuRoleMapping", "Testing", 1, Guid.Parse("12fa1336-63f0-4ac0-8fcf-006ee1297141")),
            CreateMenu(Guid.Parse("a40d4470-4277-4f37-9dc8-8499408806a8"),89, "MenuMaster", "Menus", "//MenuMaster/MenuMasterList", "Testing", 1, Guid.Parse("12fa1336-63f0-4ac0-8fcf-006ee1297141")),
            CreateMenu(Guid.Parse("a40d4470-4277-4f37-9dc8-8499408806a9"),117, "EmployeeRole", "Employee Roles", "/employeeSelfService/EssDashboard", "Testing", 1, Guid.Parse("12fa1336-63f0-4ac0-8fcf-006ee1297141")),

             //Gratuity
            CreateMenu(Guid.Parse("13fa1336-63f0-4ac0-8fcf-006ee1297141"),92, "Gratuity", "Gratuity", "/gratuity", "Testing", 1, null),
            CreateMenu(Guid.Parse("14fa1336-63f0-4ac0-8fcf-006ee1297141"),93, "Gratuitycalculation", "Calculation", "/gratuity", "Testing", 1, Guid.Parse("13fa1336-63f0-4ac0-8fcf-006ee1297141")),
            CreateMenu(Guid.Parse("15fa1336-63f0-4ac0-8fcf-006ee1297141"),94, "Rules", "Rules", "/gratuity/GratuityRule", "Testing", 1, Guid.Parse("13fa1336-63f0-4ac0-8fcf-006ee1297141")),

            //Arrear
            CreateMenu(Guid.Parse("31fa1336-63f0-4ac0-8fcf-006ee1297141"),95, "Arrear", "Arrear", "/arrear", "Testing", 1, null),
            CreateMenu(Guid.Parse("32fa1336-63f0-4ac0-8fcf-006ee1297141"),96, "Arrear-master", "Master", "/arrear/arrear-master", "Testing", 1, Guid.Parse("31fa1336-63f0-4ac0-8fcf-006ee1297141")),
            CreateMenu(Guid.Parse("33fa1336-63f0-4ac0-8fcf-006ee1297141"),97, "Arrear-Calculation", "Calculation", "/arrear/arrear-calculation", "Testing", 1, Guid.Parse("31fa1336-63f0-4ac0-8fcf-006ee1297141")),
            CreateMenu(Guid.Parse("34fa1336-63f0-4ac0-8fcf-006ee1297141"),102, "Arrear-report", "Report", "/arrear/arrear-report", "Testing", 1, Guid.Parse("31fa1336-63f0-4ac0-8fcf-006ee1297141")),


           //Pay
           //CreateMenu( Guid.Parse("2586cdc2-a5ec-4b6f-ad39-3e8751d39622"),92,"Pay","Pay","/perquisites", "Testing", 1,null),
           //CreateMenu( Guid.Parse("2686cdc2-a5ec-4b6f-ad39-3e8751d39622"),93,"Perquisite","Perquisite","/perquisites/perquisiteHead", "Testing", 1,Guid.Parse("2586cdc2-a5ec-4b6f-ad39-3e8751d39622")),

            //IncomeTax
            //CreateMenu(Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577"),94, "IncomeTax", "Income Tax", "/investment", "Testing", 1, null),
            //CreateMenu(Guid.Parse("0fd66e6f-2a64-468c-b5fb-6f3516e41011"),95, "InvestmentSection", "Investment Section", "/investment/investment", "Testing", 1, Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577")),
            //CreateMenu(Guid.Parse("7ca4ca7a-adde-4f79-bbb9-4a8d25396d33"),96, "InvestmentOption", "Investment Option", "/investment/investmentOption", "Testing", 1, Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577")),
            //CreateMenu(Guid.Parse("d7833f80-6e5a-4442-85fe-7b59b4d8abd6"),97, "InvestmentAmount", "Investment Amount", "/investment/itInvestmentAmount", "Testing", 1, Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577")),
            //CreateMenu(Guid.Parse("38e2bbca-b8c8-428f-939d-03871711d808"),98, "OtherSourcesOfIncomeHead", "Other Sources Of Income Head", "/investment/otherSourcesOfIncomeHead", "Testing", 1, Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577")),
            //CreateMenu(Guid.Parse("8192f58e-1f96-4c34-8068-73f68a0cf4aa"),99, "OtherSourcesOfIncomeAmount", "Other Sources Of Income Amount", "/investment/otherSourcesOfIncomeAmount", "Testing", 1, Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577")),
            //CreateMenu(Guid.Parse("fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492"),100, "OtherSourcesOfIncomeAmount", "Other Sources Of Income Amount", "/investment/otherSourcesOfIncomeAmount", "Testing", 1, Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577")),

        };
    }
}
