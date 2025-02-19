using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class MenuRoledata
    {
        private static MenuRoleMapping CreateMenuRole(Guid id, Guid MenuId, Guid RoleId)
        {
            return new MenuRoleMapping
            {
                MenuRoleMappingId = id,
                MenuID = MenuId,
                RoleID = RoleId
               
            };
        }

        public static List<MenuRoleMapping> MenuRoleMappings = new List<MenuRoleMapping>
        {
           //master
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee185"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee186"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee187"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee188"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee189"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee190"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee191"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee192"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee193"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee194"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee195"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //Employee
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("22244069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("22344069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("22444069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //Bonus
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc4"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc5"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc6"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc7"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc8"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc9"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //Salary
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("97c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("98c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("99c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("95c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //Pay
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("2586cdc2-a5ec-4b6f-ad39-3e8751d39622"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("2686cdc2-a5ec-4b6f-ad39-3e8751d39622"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //Report
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("d3769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("d5769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("d6769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("d7769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("d8769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //Setting
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247044"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole( Guid.NewGuid(),Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247046"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.NewGuid(), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109"))

        };
    }
}
