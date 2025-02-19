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
        private static MenuMaster CreateMenu(Guid id, string name, string displayName, string path, string remarks, int status, Guid? parentId)
        {
            return new MenuMaster
            {
                MenuID = id,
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
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184"),"Master","Master","/master", "Testing", 1,null),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee185"),"Currency","Currency","/master/currency", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee186"),"LocationType","Location Type","/master/locationType", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee187"),"Lacation","Lacation","/master/location", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee188"),"Department","Department","/master/department", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee189"),"Designation","Designation","/master/designation", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),

           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee190"),"PayHead","PayHead","/payRoll/payHead", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee191"),"PayHeadGroup","PayHead Group","/payRoll/payHeadGroup", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee192"),"PayHeadTemplate","PayHead Template","/payRoll/payHeadTemplate", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),

           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee193"),"NomineeType","Nominee Type","/master/nomineeType", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee194"),"MinimunWages","Minimun Wages","/master/minimumWages", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           CreateMenu( Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee195"),"MinimumWagesCategory","Minimum Wages Category","/master/minimumWagesCategory", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           //Employee
           CreateMenu( Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c"),"Employee","Employee","/employee", "Testing", 1,null),
           CreateMenu( Guid.Parse("22244069-4752-4c14-af1c-000beeb4f11c"),"List","List","/employee/employeesList", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),
           CreateMenu( Guid.Parse("22344069-4752-4c14-af1c-000beeb4f11c"),"CTC","CTC","/employee/employeeCTC", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),
           CreateMenu( Guid.Parse("22444069-4752-4c14-af1c-000beeb4f11c"),"Supervisor","Supervisor","/employee/supervisor", "Testing", 1,Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c")),
           //Bonus
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3"),"Bonus","Bonus","/bonus", "Testing", 1,null),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc4"),"Configuration","Configuration","/bonus/bonus-list", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc5"),"BonusRules","BonusRules","/bonus/bonus-rate-list", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc6"),"EmployeeEligibility","Employee Eligibility","/bonus/employee-eligibility-list", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc7"),"ManagementBonusReport","Management Bonus Report","/bonus/management-bonus-report", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc8"),"StatutoryBonus","Statutory Bonus","/bonus/statutory-bonus-report", "Testing", 1,Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3")),
           CreateMenu( Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc9"),"BonusFreeze","Bonus Freeze","/bonus/bonus-freeze-list", "Testing", 1,Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184")),
           //Salary
           CreateMenu(Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf"),"Salary","Salary","/salary", "Testing", 1,null),
           CreateMenu( Guid.Parse("97c848a7-e087-43ec-ad31-a67fa5904bcf"),"SalaryDefination","Salary Defination","/salary/salaryy", "Testing", 1,Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf")),
           CreateMenu( Guid.Parse("98c848a7-e087-43ec-ad31-a67fa5904bcf"),"SalarySlip","Salary Slip","/salary/salarySlip", "Testing", 1,Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf")),
           CreateMenu( Guid.Parse("99c848a7-e087-43ec-ad31-a67fa5904bcf"),"SalaryReport","Salary Report","/salary/reportsalary", "Testing", 1,Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf")),
           CreateMenu( Guid.Parse("95c848a7-e087-43ec-ad31-a67fa5904bcf"),"SalaryFreeze","Salary Freeze","/salary/salaryFreezeList", "Testing", 1,Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf")),
           //Pay
           CreateMenu( Guid.Parse("2586cdc2-a5ec-4b6f-ad39-3e8751d39622"),"Pay","Pay","/perquisites", "Testing", 1,null),
           CreateMenu( Guid.Parse("2686cdc2-a5ec-4b6f-ad39-3e8751d39622"),"Perquisite","Perquisite","/perquisites/perquisiteHead", "Testing", 1,Guid.Parse("2586cdc2-a5ec-4b6f-ad39-3e8751d39622")),
           //Report
           CreateMenu( Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a"),"Reports","Reports","/Reports", "Testing", 1,null),
           CreateMenu( Guid.Parse("d3769139-c09e-4284-9083-9f79740c118a"),"Basic","Basic","/payRoll/salaryreport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d5769139-c09e-4284-9083-9f79740c118a"),"Education","Education","/employee/educationDetailreport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d6769139-c09e-4284-9083-9f79740c118a"),"Contact","Contact","/employee/contactListReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d7769139-c09e-4284-9083-9f79740c118a"),"Family","Family","/employee/familyDetailReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           CreateMenu( Guid.Parse("d8769139-c09e-4284-9083-9f79740c118a"),"Nominee","Nominee","/employee/nomineeDetailReport", "Testing", 1,Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a")),
           //Setting
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"),"Settings","Settings","/company", "Testing", 1,null),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"),"Companygroup","Companygroup","/company/companyGroup", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247044"),"Company","Company","/company/list", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"),"FinancialYear","FinancialYear","/utility/utility", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247046"),"CustomFormula","Custom Formula","/payRoll/customformula", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042")),
           CreateMenu( Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"),"StartTracing","Start Tracing","/company/tracing-view", "Testing", 1,Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"))

           

        };
    }
}
