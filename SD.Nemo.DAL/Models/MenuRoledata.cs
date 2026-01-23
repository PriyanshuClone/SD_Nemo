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
           CreateMenuRole(Guid.Parse("11488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee185"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee186"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee187"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("15488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee188"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("16488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee189"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("18488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee191"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("17488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee190"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("19488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee192"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("21488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee193"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("23488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee194"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("22488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee195"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("20488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee196"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("20488b66-6c5b-46fe-f2d3-08dd49ca0c68"), Guid.Parse("929e181f-7cb1-833c-9c0e-4910570765da"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("20488b66-6c5b-46fe-f2d3-08dd49ca0c78"), Guid.Parse("df66588c-8e38-5124-ba99-16d7ca9ee196"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

           //Setting
           CreateMenuRole(Guid.Parse("81488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("82488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("83488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247044"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("84488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("86488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("86488b66-6c5b-46fe-f2d3-08dd49ca0c69"), Guid.Parse("929e181f-7cb1-433c-9c0e-4910570765da"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("86488b66-6c5b-46fe-f2d3-08dd49ca0c68"), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247048"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

           //Employee
           CreateMenuRole(Guid.Parse("24488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("25488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("22244069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("26488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("22344069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("27488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("22444069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("27188b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("22544069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("27288b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("22644069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("27388b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("22744069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),


           
            //AttendenceSource And Leave
           CreateMenuRole(Guid.Parse("70488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("71488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("904bb248-7963-449e-9eb6-d8dfbec79e8e"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("75488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("fdd6ce20-2528-466c-a0d6-4291c2e913ed"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("75488b66-6c5b-47fe-f2d3-08dd49ca0c67"),Guid.Parse("fdd6ce20-2528-466c-a0d6-4295c2e913ed"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

           CreateMenuRole(Guid.Parse("78488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("7c410b14-e4ce-4807-94e5-f061240b0f7c"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("72488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("73488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("e53cde3a-cb5f-4bbc-972f-a3bb62cabb55"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("76488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("79488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("d3d6b137-8187-4841-8825-c0536965c55e"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("80488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e287-cc2d-438a-b2e6-eeb45f233c70"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("74488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e347-cc2d-438a-b2e6-eeb45f243c70"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("74588b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e361-cc2d-438a-b2e6-eeb45f243c70"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("74688b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e362-cc2d-438a-b2e6-eeb45f243c70"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("74788b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e363-cc2d-438a-b2e6-eeb45f243c70"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("74888b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e358-cc2d-438a-b2e6-eeb45f243c76"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),


           //Salary
           CreateMenuRole(Guid.Parse("35488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("36488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("97c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("37488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("98c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("39488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("95c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           
           //Loan
            CreateMenuRole(Guid.Parse("48488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("adc1ec46-6c68-410a-b198-a128ab856b31"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            CreateMenuRole(Guid.Parse("49488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("934d66ea-ddb6-4ccc-a416-a302951cb6ae"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            CreateMenuRole(Guid.Parse("50488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("fc79a019-bd0c-45d9-907c-2c50034926bf"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            CreateMenuRole(Guid.Parse("51488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("de768a2c-349d-4345-ba10-2e09658c4358"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

            //Report
           CreateMenuRole(Guid.Parse("42488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("43488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d3769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("44488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d5769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("45488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d6769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("46488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d7769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("47488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d8769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("47388b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d9769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("47288b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d2769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("47188b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d1769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("41188b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d1169139-c09e-4284-9083-9f79740c118a"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("38488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("99c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("39188b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("94c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("51288b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("de788a2c-349d-4345-ba10-2e09658c4358"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("32488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc7"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("33488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc8"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("64488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("b478a86d-ec26-4a63-94b2-0beb8b5be8dc"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

           //Bonus
           CreateMenuRole(Guid.Parse("28488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("29488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc4"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("30488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc5"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("31488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc6"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("34488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc9"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("34588b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd4abad-5d17-485a-b192-c91521820bc9"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           
           //Rimbursement
           CreateMenuRole(Guid.Parse("63488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a02167e2-a61e-44a1-8310-e0a08a71888f"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("66488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("4a7c9836-103d-4f48-ae19-b5d0cc4ce313"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("65488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("b557182d-0b0e-4119-b177-153a22ef9b3a"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("68488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("f310197b-f0fd-4e96-bc3d-0e3cfae31029"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

            //ESS
           CreateMenuRole(Guid.Parse("91188b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("92088b66-6c5b-46fe-f2d3-08dd59ca0c67"),Guid.Parse("a81b9bd6-14a4-4e72-9681-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("91288b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a81b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("91588b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a84b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("91589b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("5363ce6f-3e23-4a46-9db3-25e2ab750888"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("91588b76-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a84b7bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("91888b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a87b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("91388b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a82b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("91688b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a85b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("91488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a83b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("91488b66-6c5b-46fe-f2d3-08dd49ca0c87"),Guid.Parse("a83b4bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("91788b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a86b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("91488b66-6c5b-46fe-f2d3-08dd49ca0c97"),Guid.Parse("a83b5bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("69488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("df65a9d2-1413-4e71-bc21-43cd4cc73e78"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("67488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("94fe850f-d059-48f2-8c2d-6833d256962b"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("91988b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a89b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("92188b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a91b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("92088b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a90b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("92288b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e357-cc2d-438a-b2e6-eeb45f243c70"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("92388b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e358-cc2d-438a-b2e6-eeb45f243c70"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("92488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e359-cc2d-438a-b2e6-eeb45f243c70"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("92588b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e360-cc2d-438a-b2e6-eeb45f243c70"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            CreateMenuRole(Guid.Parse("92598b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a83b4bd6-14a4-5e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

           
           //userRolesAndPermissions
            CreateMenuRole(Guid.Parse("59488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("12fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            CreateMenuRole(Guid.Parse("60488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("494cad6f-030b-4d89-9f2a-d24025e256d3"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            CreateMenuRole(Guid.Parse("62488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            CreateMenuRole(Guid.Parse("61488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a40d4470-4277-4f37-9dc8-8499408806a8"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            CreateMenuRole(Guid.Parse("61588b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a40d4470-4277-4f37-9dc8-8499408806a9"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

           //Pay
           //CreateMenuRole(Guid.Parse("40488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("2586cdc2-a5ec-4b6f-ad39-3e8751d39622"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           //CreateMenuRole(Guid.Parse("41488b66-6c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("2686cdc2-a5ec-4b6f-ad39-3e8751d39622"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           
            //IncomeTax
            //CreateMenuRole(Guid.Parse("52488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("98adc918-bb66-4f65-8652-ac0c02fcc577"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            //CreateMenuRole(Guid.Parse("53488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("0fd66e6f-2a64-468c-b5fb-6f3516e41011"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            //CreateMenuRole(Guid.Parse("54488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("7ca4ca7a-adde-4f79-bbb9-4a8d25396d33"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            //CreateMenuRole(Guid.Parse("55488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("d7833f80-6e5a-4442-85fe-7b59b4d8abd6"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            //CreateMenuRole(Guid.Parse("56488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("38e2bbca-b8c8-428f-939d-03871711d808"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            //CreateMenuRole(Guid.Parse("57488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8192f58e-1f96-4c34-8068-73f68a0cf4aa"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            //CreateMenuRole(Guid.Parse("58488b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            
           //master
           CreateMenuRole(Guid.Parse("11488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee184"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("12488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee185"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("13488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee186"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("14488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee187"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("15488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee188"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("16488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee189"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("18488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee191"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("17488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee190"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("19488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee192"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("21488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee193"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("23488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee194"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("22488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee195"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("20488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("df66588c-8e38-4124-ba99-16d7ca9ee196"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("20488b66-6c5b-46fe-f2d3-08dd49ca0c69"), Guid.Parse("929e181f-7cb1-833c-9c0e-4910570765da"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

           CreateMenuRole(Guid.Parse("20488b66-6c5b-46fe-f2d3-08dd49ca0c38"), Guid.Parse("df66588c-8e38-5124-ba99-16d7ca9ee196"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

           //Setting
           CreateMenuRole(Guid.Parse("81488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("82488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("83488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247044"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("84488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("86488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("86488b66-7c5b-46fe-f2d3-08dd49ca0c69"), Guid.Parse("929e181f-7cb1-433c-9c0e-4910570765da"),Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("86488b76-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("fc8fbf4e-c455-4c9d-a8bd-1707eb247048"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),

           //Employee
           CreateMenuRole(Guid.Parse("24488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("22144069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("25488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("22244069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("26488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("22344069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("27488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("22444069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("27188b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("22544069-4752-4c14-af1c-000beeb4f11c"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           
            //AttendenceSource And Leave
           CreateMenuRole(Guid.Parse("70488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("c88b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("71488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("904bb248-7963-449e-9eb6-d8dfbec79e8e"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("75488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("fdd6ce20-2528-466c-a0d6-4291c2e913ed"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("75488b66-7c5b-47fe-f2d3-08dd49ca0c67"),Guid.Parse("fdd6ce20-2528-466c-a0d6-4295c2e913ed"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

           CreateMenuRole(Guid.Parse("78488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("7c410b14-e4ce-4807-94e5-f061240b0f7c"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("72488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("73488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("e53cde3a-cb5f-4bbc-972f-a3bb62cabb55"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("76488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("79488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("d3d6b137-8187-4841-8825-c0536965c55e"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           //CreateMenuRole(Guid.Parse("80488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e287-cc2d-438a-b2e6-eeb45f233c70"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("74488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e347-cc2d-438a-b2e6-eeb45f243c70"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),

           CreateMenuRole(Guid.Parse("74898b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e358-cc2d-438a-b2e6-eeb45f243c76"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

           //Salary
           CreateMenuRole(Guid.Parse("35488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("96c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("36488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("97c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("37488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("98c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("39488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("95c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           
           //Loan
            CreateMenuRole(Guid.Parse("48488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("adc1ec46-6c68-410a-b198-a128ab856b31"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
            CreateMenuRole(Guid.Parse("49488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("934d66ea-ddb6-4ccc-a416-a302951cb6ae"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
            CreateMenuRole(Guid.Parse("50488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("fc79a019-bd0c-45d9-907c-2c50034926bf"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
            CreateMenuRole(Guid.Parse("51488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("de768a2c-349d-4345-ba10-2e09658c4358"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),

            //Report
           CreateMenuRole(Guid.Parse("42488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d4769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("43488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d3769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("44488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d5769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("45488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d6769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("46488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d7769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("47488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d8769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("47388b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d9769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("47288b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d2769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("47188b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d1769139-c09e-4284-9083-9f79740c118a"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("41188b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("d1169139-c09e-4284-9083-9f79740c118a"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("38488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("99c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("39188b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("94c848a7-e087-43ec-ad31-a67fa5904bcf"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("51288b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("de788a2c-349d-4345-ba10-2e09658c4358"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("32488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc7"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("33488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc8"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("64488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("b478a86d-ec26-4a63-94b2-0beb8b5be8dc"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),

           //Bonus
           CreateMenuRole(Guid.Parse("28488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc3"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("29488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc4"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("30488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc5"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("31488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc6"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("34488b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd3abad-5d17-485a-b192-c91521820bc9"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("34588b66-7c5b-46fe-f2d3-08dd49ca0c67"), Guid.Parse("8fd4abad-5d17-485a-b192-c91521820bc9"),Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           
           //Rimbursement
           CreateMenuRole(Guid.Parse("63488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a02167e2-a61e-44a1-8310-e0a08a71888f"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("66488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("4a7c9836-103d-4f48-ae19-b5d0cc4ce313"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("65488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("b557182d-0b0e-4119-b177-153a22ef9b3a"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("68488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("f310197b-f0fd-4e96-bc3d-0e3cfae31029"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),

            //ESS
           CreateMenuRole(Guid.Parse("91188b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("92088b66-6c5b-46fe-f2d3-08dd59ca0c76"),Guid.Parse("a81b9bd6-14a4-4e72-9681-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
           CreateMenuRole(Guid.Parse("91288b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a81b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91588b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a84b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91589b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("5363ce6f-3e23-4a46-9db3-25e2ab750888"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91588b76-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a84b7bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91888b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a87b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91388b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a82b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91688b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a85b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a83b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91488b66-7c5b-46fe-f2d3-08dd49ca0c87"),Guid.Parse("a83b4bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("74784b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e363-cc2d-438a-b2e6-eeb45f243c70"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),

           CreateMenuRole(Guid.Parse("91788b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a86b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91488b66-7c5b-46fe-f2d3-08dd49ca0c97"),Guid.Parse("a83b5bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("69488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("df65a9d2-1413-4e71-bc21-43cd4cc73e78"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("67488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("94fe850f-d059-48f2-8c2d-6833d256962b"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91988b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a89b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("92188b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a91b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("92088b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a90b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("92599b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a83b4bd6-14a4-5e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

           //userRolesAndPermissions
            CreateMenuRole(Guid.Parse("59488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("12fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
            CreateMenuRole(Guid.Parse("60488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("494cad6f-030b-4d89-9f2a-d24025e256d3"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
            CreateMenuRole(Guid.Parse("62488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
            CreateMenuRole(Guid.Parse("61488b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a40d4470-4277-4f37-9dc8-8499408806a8"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
            CreateMenuRole(Guid.Parse("61688b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a40d4470-4277-4f37-9dc8-8499408806a9"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

            //ESS
           CreateMenuRole(Guid.Parse("91188b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91288b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a81b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91588b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a84b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91589b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("5363ce6f-3e23-4a46-9db3-25e2ab750888"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91588b76-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a84b7bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91888b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a87b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91388b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a82b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91688b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a85b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91488b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a83b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("74782b66-6c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("8b35e363-cc2d-438a-b2e6-eeb45f243c70"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),

           CreateMenuRole(Guid.Parse("91488b66-8c5b-46fe-f2d3-08dd49ca0c87"),Guid.Parse("a83b4bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91788b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a86b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91488b66-8c5b-46fe-f2d3-08dd49ca0c97"),Guid.Parse("a83b5bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("69488b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("df65a9d2-1413-4e71-bc21-43cd4cc73e78"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("67488b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("94fe850f-d059-48f2-8c2d-6833d256962b"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91988b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a89b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("92188b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a91b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("92088b66-8c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a90b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("92598b66-6c5b-56fe-f2d3-08dd49ca0c67"),Guid.Parse("a83b4bd6-14a4-5e72-9781-a465aabb3576"), Guid.Parse("13488b66-6c5b-46fe-f2d3-08dd49ca0c67")),

            //ESS
           CreateMenuRole(Guid.Parse("91188b66-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a88b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91288b66-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a81b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91588b66-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a84b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91589b66-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("5363ce6f-3e23-4a46-9db3-25e2ab750888"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91588b76-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a84b7bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91888b66-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a87b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91388b66-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a82b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91688b66-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a85b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91488b66-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a83b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91788b66-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a86b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("69488b66-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("df65a9d2-1413-4e71-bc21-43cd4cc73e78"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("91988b66-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a89b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("92188b66-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a91b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("92088b66-9c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("a90b9bd6-14a4-4e72-9781-a465aabb3576"), Guid.Parse("14488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
           CreateMenuRole(Guid.Parse("92598b66-6c5b-46fe-f2d3-18dd49ca0c67"),Guid.Parse("a83b4bd6-14a4-5e72-9781-a465aabb3576"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),


            //Gratuity
            CreateMenuRole(Guid.Parse("10418b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("13fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
            CreateMenuRole(Guid.Parse("10428b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("14fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
            CreateMenuRole(Guid.Parse("10438b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("15fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),

             //Arrear
            CreateMenuRole(Guid.Parse("10518b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("31fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
            CreateMenuRole(Guid.Parse("10528b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("32fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),
            CreateMenuRole(Guid.Parse("10538b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("33fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("12488b66-6c5b-46fe-f2d3-08dd49ca0c67")),

            //Gratuity
            CreateMenuRole(Guid.Parse("10448b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("13fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            CreateMenuRole(Guid.Parse("10458b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("14fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            CreateMenuRole(Guid.Parse("10468b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("15fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

             //Arrear
            CreateMenuRole(Guid.Parse("10548b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("31fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            CreateMenuRole(Guid.Parse("10558b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("32fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            CreateMenuRole(Guid.Parse("10568b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("33fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),
            CreateMenuRole(Guid.Parse("10578b66-7c5b-46fe-f2d3-08dd49ca0c67"),Guid.Parse("34fa1336-63f0-4ac0-8fcf-006ee1297141"), Guid.Parse("24c37ee9-70f2-4ac0-fa83-08dd49b50109")),

        };
    }
}
