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
        private static MenuMaster CreateMenu(Guid id,int srno ,string name, string displayName, string path, string remarks, int status, Guid? parentId)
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
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee187"),4,"Lacation","Lacation","/master/location", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee188"),5,"Department","Department","/master/department", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee189"),6, "Designation","Designation","/master/designation", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),

           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee190"),7,"PayHead","PayHead","/payRoll/payHead", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee191"),8,"PayHeadGroup","PayHead Group","/payRoll/payHeadGroup", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee192"),9, "PayHeadTemplate","PayHead Template","/payRoll/payHeadTemplate", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),

           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee193"),10,"NomineeType","Nominee Type","/master/nomineeType", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee194"),11,"MinimunWages","Minimun Wages","/master/minimumWages", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee195"),12,"MinimumWagesCategory","Minimum Wages Category","/master/minimumWagesCategory", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee196"),13,"BankMaster","Bank","/master/bankMasterList", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),

           //Employee
           CreateMenu( Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c"),14,"Employee","Employee","/employee", "Testing", 1,null),
           CreateMenu( Guid.Parse("22244069-4752-4c14-af1c-000beeb4f11c"),15,"List","List","/employee/employeesList", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),
           CreateMenu( Guid.Parse("22344069-4752-4c14-af1c-000beeb4f11c"),16,"CTC","CTC","/employee/employeeCTC", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),
           CreateMenu( Guid.Parse("22444069-4752-4c14-af1c-000beeb4f11c"),17,"TDS","TDS","/employee/employeeTdsList", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),
           CreateMenu( Guid.Parse("22544069-4752-4c14-af1c-000beeb4f11c"),18,"AnnualComponent","AnnualComponent","/employee/employeeAnnualBonus", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),

           //Bonus
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3"),19,"Bonus","Bonus","/bonus", "Testing", 1,null),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc4"),20,"Configuration","Configuration","/bonus/bonus-list", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc5"),21,"BonusRules","BonusRules","/bonus/bonus-rate-list", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc6"),22,"EmployeeEligibility","Employee Eligibility","/bonus/employee-eligibility-list", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc7"),23,"ManagementBonusReport","Management Bonus Report","/bonus/management-bonus-report", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc8"),24,"StatutoryBonus","Statutory Bonus","/bonus/statutory-bonus-report", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc9"),25,"BonusFreeze","Bonus Freeze","/bonus/bonus-freeze-list", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
          
           //Salary
           CreateMenu(Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf"),26,"Salary","Salary","/salary", "Testing", 1,null),
           CreateMenu( Guid.Parse("97c848a7-e087-43ec-ad31-a67fa5904bcf"),27,"SalaryDefination","Salary Defination","/salary/salaryy", "Testing", 1,Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf")),
           CreateMenu( Guid.Parse("98c848a7-e087-43ec-ad31-a67fa5904bcf"),28,"SalarySlip","Salary Slip","/salary/salarySlip", "Testing", 1,Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf")),
           CreateMenu( Guid.Parse("99c848a7-e087-43ec-ad31-a67fa5904bcf"),29,"SalaryReport","Salary Report","/salary/reportsalary", "Testing", 1,Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf")),
           CreateMenu( Guid.Parse("95c848a7-e087-43ec-ad31-a67fa5904bcf"),30,"SalaryFreeze","Salary Freeze","/salary/salaryFreezeList", "Testing", 1,Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf")),
           CreateMenu( Guid.Parse("94c848a7-e087-43ec-ad31-a67fa5904bcf"),40,"Salaryadvancereport","Salary Advance Report","/salary/salaryadvancereport", "Testing", 1,Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf")),

          
           //Pay
           CreateMenu( Guid.Parse("2586cdc2-a5ec-4b6f-ad39-3e8751d39622"),41,"Pay","Pay","/perquisites", "Testing", 1,null),
           CreateMenu( Guid.Parse("2686cdc2-a5ec-4b6f-ad39-3e8751d39622"),42,"Perquisite","Perquisite","/perquisites/perquisiteHead", "Testing", 1,Guid.Parse("2586cdc2-a5ec-4b6f-ad39-3e8751d39622")),
          
           //Report
           CreateMenu( Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a"),43,"Reports","Reports","/Reports", "Testing", 1,null),
           CreateMenu( Guid.Parse("d3769139-c09e-4284-9083-9f79740c118a"),44,"Basic","Basic","/payRoll/salaryreport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d5769139-c09e-4284-9083-9f79740c118a"),45,"Education","Education","/employee/educationDetailreport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d6769139-c09e-4284-9083-9f79740c118a"),46,"Contact","Contact","/employee/contactListReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d7769139-c09e-4284-9083-9f79740c118a"),47,"Family","Family","/employee/familyDetailReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d8769139-c09e-4284-9083-9f79740c118a"),48,"Nominee","Nominee","/employee/nomineeDetailReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d9769139-c09e-4284-9083-9f79740c118a"),49,"ExtensionReport","Extension","/payRoll/extensionReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d2769139-c09e-4284-9083-9f79740c118a"),50,"ManpowerReport","Manpower","/payRoll/manpowerReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d1769139-c09e-4284-9083-9f79740c118a"),51,"PFReport","PF","/payRoll/pfReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d1169139-c09e-4284-9083-9f79740c118a"),52,"ESI Report","ESI","/payRoll/esiReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),


            //Loan
           CreateMenu(Guid.Parse("adc1ec46-6c68-410a-b198-a128ab856b31"), 53, "Loan", "Loan", "/loan", "Testing", 1, null),
           CreateMenu(Guid.Parse("934d66ea-ddb6-4ccc-a416-a302951cb6ae"), 54, "Loan List", "LoanList", "loan/loan", "Testing", 1, Guid.Parse("adc1ec46-6c68-410a-b198-a128ab856b31")),
           CreateMenu(Guid.Parse("fc79a019-bd0c-45d9-907c-2c50034926bf"), 55, "Laon Payment", "LoanPayment", "/loan/employeeLoanPayment", "Testing", 1, Guid.Parse("adc1ec46-6c68-410a-b198-a128ab856b31")),
           CreateMenu(Guid.Parse("de768a2c-349d-4345-ba10-2e09658c4358"), 56, "Repayment", "Repayment", "/loan/loanRepaymentList", "Testing", 1, Guid.Parse("adc1ec46-6c68-410a-b198-a128ab856b31")),
           CreateMenu(Guid.Parse("de778a2c-349d-4345-ba10-2e09658c4358"), 57, "Loan Supervisor", "LoanSupervisor", "/loan/loanSupervisor", "Testing", 1, Guid.Parse("adc1ec46-6c68-410a-b198-a128ab856b31")),
           CreateMenu(Guid.Parse("de788a2c-349d-4345-ba10-2e09658c4358"), 58, "Loan Report", "LoanReport", "/loan/loanManagement", "Testing", 1, Guid.Parse("adc1ec46-6c68-410a-b198-a128ab856b31")),



            //IncomeTax
            CreateMenu(Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577"),59, "IncomeTax", "Income Tax", "/investment", "Testing", 1, null),
            CreateMenu(Guid.Parse("0fd66e6f-2a64-468c-b5fb-6f3516e41011"),60, "InvestmentSection", "Investment Section", "/investment/investment", "Testing", 1, Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577")),
            CreateMenu(Guid.Parse("7ca4ca7a-adde-4f79-bbb9-4a8d25396d33"),61, "InvestmentOption", "Investment Option", "/investment/investmentOption", "Testing", 1, Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577")),
            CreateMenu(Guid.Parse("d7833f80-6e5a-4442-85fe-7b59b4d8abd6"),62, "InvestmentAmount", "Investment Amount", "/investment/itInvestmentAmount", "Testing", 1, Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577")),
            CreateMenu(Guid.Parse("38e2bbca-b8c8-428f-939d-03871711d808"),63, "OtherSourcesOfIncomeHead", "Other Sources Of Income Head", "/investment/otherSourcesOfIncomeHead", "Testing", 1, Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577")),
            CreateMenu(Guid.Parse("8192f58e-1f96-4c34-8068-73f68a0cf4aa"),64, "OtherSourcesOfIncomeAmount", "Other Sources Of Income Amount", "/investment/otherSourcesOfIncomeAmount", "Testing", 1, Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577")),
            CreateMenu(Guid.Parse("fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492"),65, "OtherSourcesOfIncomeAmount", "Other Sources Of Income Amount", "/investment/otherSourcesOfIncomeAmount", "Testing", 1, Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577")),


            
            
            //userRolesAndPermissions
            CreateMenu(Guid.Parse("12fa1336-63f0-4ac0-8fcf-006ee1297141"),66, "userRolesAndPermissions", "User Roles And Permissions", "/userRolesAndPermissions", "Testing", 1, null),
            CreateMenu(Guid.Parse("494cad6f-030b-4d89-9f2a-d24025e256d3"),67, "RoleMaster", "Role Master", "/userRolesAndPermissions/roles", "Testing", 1, Guid.Parse("12fa1336-63f0-4ac0-8fcf-006ee1297141")),
            CreateMenu(Guid.Parse("a40d4470-4277-4f37-9dc8-8499408806a8"),68, "MenuMaster", "MenuMaster", "//MenuMaster/MenuMasterList", "Testing", 1, Guid.Parse("12fa1336-63f0-4ac0-8fcf-006ee1297141")),
            CreateMenu(Guid.Parse("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"),69, "MenuRole", "MenuRole", "/MenuMaster/MenuRoleMapping", "Testing", 1, Guid.Parse("12fa1336-63f0-4ac0-8fcf-006ee1297141")),


            //Rimbursement
            CreateMenu(Guid.Parse("a02167e2-a61e-44a1-8310-e0a08a71888f"), 70,"Reimbursement", "Reimbursement", "/reimbursement", "Testing", 1, null),
            CreateMenu(Guid.Parse("b478a86d-ec26-4a63-94b2-0beb8b5be8dc"),71, "Reimbursement MIS", "MIS Report", "/reimbursement/mis-report", "Testing", 1, Guid.Parse("a02167e2-a61e-44a1-8310-e0a08a71888f")),
            CreateMenu(Guid.Parse("b557182d-0b0e-4119-b177-153a22ef9b3a"),72, "reimbursementLimit", "Reimbersament Limit", "/reimbursement/ReimbursementLimitComponent", "Testing", 1, Guid.Parse("a02167e2-a61e-44a1-8310-e0a08a71888f")),
            CreateMenu(Guid.Parse("4a7c9836-103d-4f48-ae19-b5d0cc4ce313"),73, "reimbursementType", "Reimberment Type", "/reimbursement/reimbursement-list", "Testing", 1, Guid.Parse("a02167e2-a61e-44a1-8310-e0a08a71888f")),
            CreateMenu(Guid.Parse("94fe850f-d059-48f2-8c2d-6833d256962b"),74, "Approval", "Approval", "/reimbursement/ApproveReimbusementRequest", "Testing", 1, Guid.Parse("a02167e2-a61e-44a1-8310-e0a08a71888f")),
            CreateMenu(Guid.Parse("f310197b-f0fd-4e96-bc3d-0e3cfae31029"),75, "FinancialDashboard", "Finacial Dashboard", "/reimbursement/finance-dashboard", "Testing", 1, Guid.Parse("a02167e2-a61e-44a1-8310-e0a08a71888f")),
            CreateMenu(Guid.Parse("df65a9d2-1413-4e71-bc21-43cd4cc73e78"),76, "Request", "Request", "/reimbursement/reimbursement-request", "Testing", 1, Guid.Parse("a02167e2-a61e-44a1-8310-e0a08a71888f")),

            // AttendenceSource And Leave
           CreateMenu(Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576"), 77,"Attendance & Leave", "Attendance & Leave", "/attendance", "Testing", 1, null),
           CreateMenu(Guid.Parse("904bb248-7963-449e-9eb6-d8dfbec79e8e"),78, "View", "View", "/employee/employeeAttendance", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"),79, "Upload", "Upload", "/employee/addEmployeeAttendance", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("e53cde3a-cb5f-4bbc-972f-a3bb62cabb55"),80, "SourceMaster", "SourceMaster", "/attendance/source-master", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("5363ce6f-3e23-4a46-9db3-25e2ab750888"),81, "SourceMaster", "SourceMaster", "/attendance/source-master", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("fdd6ce20-2528-466c-a0d6-4291c2e913ed"),82, "HolidayMaster", "HolidayMaster", "/attendance/holiday-master", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"),83, "RegularizationMaster", "RegularizationMaster", "/attendance/regularization-list", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("929e181f-7cb1-433c-9c0e-4910570765da"),84, "LeaveMaster", "LeaveMaster", "/attendance/leave-master-list", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("7c410b14-e4ce-4807-94e5-f061240b0f7c"),85, "LeaveMasterSetting", "LeaveMasterSetting", "/attendance/leavemaster-list", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("d3d6b137-8187-4841-8825-c0536965c55e"),86, "EmployeeAttendanceDashboard", "EmployeeAttendanceDashboard", "/attendance/employee-attedance-dashboard", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("8b35e287-cc2d-438a-b2e6-eeb45f233c70"),87, "SupervisorAttendanceDashboard", "SupervisorAttendanceDashboard", "/attendance/supervisor-attedance-leave-dashboard", "Testing", 1, Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576")),




           // EmployeeSelfService
           CreateMenu(Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576"),88, "EmployeeSelfService", "Employee Self Service", "/employeeSelfService", "Testing", 1, null),
           CreateMenu(Guid.Parse("a81b9bd6-14a4-4e72-9781-a465aabb3576"),89, "Dashboard", "Dashboard", "/employeeSelfService/dashboard", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a82b9bd6-14a4-4e72-9781-a465aabb3576"),90, "MyProfile", "My Profile", "/employeeSelfService/addEmployeeProfileInfo", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a83b9bd6-14a4-4e72-9781-a465aabb3576"),91, "LeaveManagement", "Leave Management", "/employeeSelfService/leave-management", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a84b9bd6-14a4-4e72-9781-a465aabb3576"),92, "Attendance", "Attendance", "/employeeSelfService/attendance", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a85b9bd6-14a4-4e72-9781-a465aabb3576"),93, "PaySummary", "PaySummary", "/employeeSelfService/salary&Tax", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a86b9bd6-14a4-4e72-9781-a465aabb3576"),94, "SalaryAdvance", "Salary Advance", "/employeeSelfService/salaryAdvance", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a87b9bd6-14a4-4e72-9781-a465aabb3576"),95, "EmployeeDirectory", "Employee Directory", "/employeeSelfService/directory", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a89b9bd6-14a4-4e72-9781-a465aabb3576"),96, "Documents", "Documents", "/employeeSelfService/documents", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a90b9bd6-14a4-4e72-9781-a465aabb3576"),97, "Settings", "Settings", "/employeeSelfService/settings", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),
           CreateMenu(Guid.Parse("a91b9bd6-14a4-4e72-9781-a465aabb3576"),98, "Help", "Help", "/employeeSelfService/help", "Testing", 1, Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576")),




           //Setting
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"),99, "Settings","Settings","/company", "Testing", 1,null),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"),100,"Companygroup","Companygroup","/company/companyGroup", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247044"),101,"Company","Company","/company/list", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"),102,"FinancialYear","FinancialYear","/utility/utility", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247046"),103,"CustomFormula","Custom Formula","/payRoll/customformula", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"),104,"StartTracing","Start Tracing","/company/tracing-view", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),



        };
    }
}
