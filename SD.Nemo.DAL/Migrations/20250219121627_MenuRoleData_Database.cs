using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class MenuRoleData_Database : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("02181dd1-b0fc-45d7-b026-ef7e1dba101a"), new Guid("22344069-4752-4c14-af1c-000beeb4f11c"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("031e9d3d-695b-4a06-ba59-68dbf77b1ff6"), new Guid("adc1ec46-6c68-410a-b198-a128ab856b31"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("047c9663-2701-4a07-b0cc-feebe31eddb9"), new Guid("934d66ea-ddb6-4ccc-a416-a302951cb6ae"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("04b6b5ba-fe64-48b3-99bf-579195dd6b53"), new Guid("97c848a7-e087-43ec-ad31-a67fa5904bcf"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("053ea3f3-69f3-4ee2-9c97-f8db2556e258"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc8"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("066f533a-f991-4142-85dc-0e06d1aff200"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("091ffd3f-b759-4eb4-8461-ccace4d28b29"), new Guid("b478a86d-ec26-4a63-94b2-0beb8b5be8dc"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("0f46db73-c66f-4ab9-98cd-f21f856cfce2"), new Guid("94fe850f-d059-48f2-8c2d-6833d256962b"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("102ed89d-51d6-4a50-9256-fcdbb336d6f7"), new Guid("e53cde3a-cb5f-4bbc-972f-a3bb62cabb55"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("120b5690-d23e-4b6d-b893-76d8586764b0"), new Guid("fc79a019-bd0c-45d9-907c-2c50034926bf"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("14437186-e2c2-4957-bc88-257b17b4916c"), new Guid("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("180e1205-a3d7-4b8a-a1b5-dae7dea1866f"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc5"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("1a0fd85b-d38c-4034-a95c-4c1cc7108dcc"), new Guid("d7769139-c09e-4284-9083-9f79740c118a"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("1fd36b6d-f90d-45ca-ba8f-261df833cf05"), new Guid("fdd6ce20-2528-466c-a0d6-4291c2e913ed"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("22d7ba85-7de5-4a0c-b7dc-648563090ac0"), new Guid("22144069-4752-4c14-af1c-000beeb4f11c"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("29d82831-0989-423b-8354-8e6e7ec352c7"), new Guid("d8769139-c09e-4284-9083-9f79740c118a"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("2e01e632-2a44-4d52-8aa9-5b2274f0001c"), new Guid("a40d4470-4277-4f37-9dc8-8499408806a8"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("31e357ef-20df-499c-8c8d-edcda8dff7fa"), new Guid("7ca4ca7a-adde-4f79-bbb9-4a8d25396d33"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("3a24be58-4a32-4f6b-946e-557c321e91e1"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("3a47900b-c545-4dc8-b54f-90a4fad4670a"), new Guid("d6769139-c09e-4284-9083-9f79740c118a"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("3bf11c1a-18e3-4c57-8d7e-205b97758182"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee195"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("4112a2f6-5840-4fdb-b6cb-33e81230dd17"), new Guid("95c848a7-e087-43ec-ad31-a67fa5904bcf"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("4129b9de-15de-4f28-a638-4d906dde70e6"), new Guid("22444069-4752-4c14-af1c-000beeb4f11c"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("4394c9ba-2b7b-472a-ba76-29c05158e10f"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee191"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("472b8b93-8add-4e31-a738-e8af252336e6"), new Guid("b557182d-0b0e-4119-b177-153a22ef9b3a"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("48e0545c-1cfb-4c64-8b07-486b0724ffd4"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee193"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("4c12ef0d-fe6b-48e4-b345-74d60df6ed5b"), new Guid("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("4f5eaf2e-63bf-473c-9def-756bb6d7d3e7"), new Guid("8192f58e-1f96-4c34-8068-73f68a0cf4aa"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("52e2a289-38d1-4d37-a9c2-26b0b88e62d7"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee194"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("539af6ec-f0b3-468a-b6da-11819e8914ab"), new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("593ba880-7a9a-4738-ae10-4342ba31cf3a"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee185"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("5b46de65-05eb-4335-8b4f-0db76fa6c0eb"), new Guid("4a7c9836-103d-4f48-ae19-b5d0cc4ce313"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("5cc44d8b-1a27-4bf4-87d7-47ce43fe5774"), new Guid("de768a2c-349d-4345-ba10-2e09658c4358"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("61dff003-0cb2-485b-8443-c4dfa519a1eb"), new Guid("5363ce6f-3e23-4a46-9db3-25e2ab750888"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("6321be07-68d4-4fa8-8b91-a1a39bc037b3"), new Guid("494cad6f-030b-4d89-9f2a-d24025e256d3"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("728b3af8-18b2-4729-9c39-1fa411c25ef8"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247044"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("79077afb-410d-4d24-88ea-f275d7d15abd"), new Guid("7c410b14-e4ce-4807-94e5-f061240b0f7c"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("864c1de6-05f6-4c38-ba10-639efbfc8521"), new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("879dc2d4-0ae6-4a68-b599-2539210f9f83"), new Guid("d4769139-c09e-4284-9083-9f79740c118a"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("89c7bc44-97b2-45e8-861a-86984d99f6fb"), new Guid("d7833f80-6e5a-4442-85fe-7b59b4d8abd6"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("89d7ddac-ebf8-42ca-80f3-2093fa3c18a7"), new Guid("98c848a7-e087-43ec-ad31-a67fa5904bcf"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("8bfaeecb-cfc8-41ae-8e57-32686138bb89"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee187"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("8c4fca72-43c6-42c4-a51f-21c86c5c08a9"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("8f179ef8-3fc9-485d-a9dc-6aab28a4e28c"), new Guid("d5769139-c09e-4284-9083-9f79740c118a"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("976ddf50-1f1a-41e6-983d-16c01e17aa39"), new Guid("904bb248-7963-449e-9eb6-d8dfbec79e8e"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("a1e59195-1864-4c23-84bb-a7406e96aa1d"), new Guid("2586cdc2-a5ec-4b6f-ad39-3e8751d39622"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("a41fc9ff-0d28-4608-95c1-ffae411c19ee"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("aa89d1a2-1a77-43bc-a751-8270e3a60d28"), new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("acb27316-c395-4ec8-a5b9-02d21dfb0138"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee189"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("b035ee8b-514d-4781-a320-734c36eae22f"), new Guid("96c848a7-e087-43ec-ad31-a67fa5904bcf"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("b1c4b4f9-d87f-40b8-8821-22934efe1582"), new Guid("2686cdc2-a5ec-4b6f-ad39-3e8751d39622"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("b5980d37-cd7e-4ce0-8cd9-f52c6a33ab9a"), new Guid("8b35e287-cc2d-438a-b2e6-eeb45f233c70"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("b5d1ee51-a37e-4572-a410-97a5c9fae3a5"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("b7921ed7-5f75-4842-b955-246f70e5772a"), new Guid("f310197b-f0fd-4e96-bc3d-0e3cfae31029"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("b94a3c04-3921-4f8a-98f8-3cbf369ff02c"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee188"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("bfa96dbe-55d6-48ab-bef8-e842009cc57c"), new Guid("fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("c172dd10-3568-4fff-b2e0-7d32472a6817"), new Guid("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("c2103920-c8e2-473f-8b54-32721eea7e4d"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc9"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("c84a6713-aeba-4883-ba73-fc21c6bcc789"), new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("c92fa3bb-32e4-4d0f-9363-d33085ea6aa9"), new Guid("38e2bbca-b8c8-428f-939d-03871711d808"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("cad06fd6-0be6-4732-b1fd-66062bf2cb98"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee192"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("cda45c28-8227-4a7d-99c7-01c6b1b17309"), new Guid("929e181f-7cb1-433c-9c0e-4910570765da"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("e05bbfea-2cb7-4790-9394-b86bcb0cb300"), new Guid("99c848a7-e087-43ec-ad31-a67fa5904bcf"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("e22c8849-3a9a-4154-b943-ea12d0c7a9ff"), new Guid("12fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("e22ffeb1-8dfc-4453-a159-a41db836da9f"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee190"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("e4996b7b-6792-42e2-8c7c-8344882549aa"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc7"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("e58f0d7e-b83f-416d-ad86-f38ab2a01599"), new Guid("d3769139-c09e-4284-9083-9f79740c118a"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("e6112bc4-b31b-4d36-835f-c790aa8470cb"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc4"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("ec42dee5-ae85-429c-a4bb-2d0d7c141da7"), new Guid("d3d6b137-8187-4841-8825-c0536965c55e"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("f3a271e1-8978-47f3-877c-e6d45a6c20a7"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247046"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("f9e9f28d-00c1-45bf-a7d6-6e6f75c69db9"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc6"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("facd7879-8b40-4d5d-8db7-dc1c3541c8a9"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("fb3ae191-96f1-496b-933c-14aff91ede23"), new Guid("0fd66e6f-2a64-468c-b5fb-6f3516e41011"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("fd30c32e-f416-46fd-9494-b72a874a3f09"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee186"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("fe2edcce-5299-437c-b7d2-71b7b9210e8b"), new Guid("22244069-4752-4c14-af1c-000beeb4f11c"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("02181dd1-b0fc-45d7-b026-ef7e1dba101a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("031e9d3d-695b-4a06-ba59-68dbf77b1ff6"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("047c9663-2701-4a07-b0cc-feebe31eddb9"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("04b6b5ba-fe64-48b3-99bf-579195dd6b53"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("053ea3f3-69f3-4ee2-9c97-f8db2556e258"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("066f533a-f991-4142-85dc-0e06d1aff200"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("091ffd3f-b759-4eb4-8461-ccace4d28b29"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("0f46db73-c66f-4ab9-98cd-f21f856cfce2"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("102ed89d-51d6-4a50-9256-fcdbb336d6f7"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("120b5690-d23e-4b6d-b893-76d8586764b0"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("14437186-e2c2-4957-bc88-257b17b4916c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("180e1205-a3d7-4b8a-a1b5-dae7dea1866f"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("1a0fd85b-d38c-4034-a95c-4c1cc7108dcc"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("1fd36b6d-f90d-45ca-ba8f-261df833cf05"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("22d7ba85-7de5-4a0c-b7dc-648563090ac0"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("29d82831-0989-423b-8354-8e6e7ec352c7"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("2e01e632-2a44-4d52-8aa9-5b2274f0001c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("31e357ef-20df-499c-8c8d-edcda8dff7fa"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("3a24be58-4a32-4f6b-946e-557c321e91e1"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("3a47900b-c545-4dc8-b54f-90a4fad4670a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("3bf11c1a-18e3-4c57-8d7e-205b97758182"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("4112a2f6-5840-4fdb-b6cb-33e81230dd17"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("4129b9de-15de-4f28-a638-4d906dde70e6"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("4394c9ba-2b7b-472a-ba76-29c05158e10f"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("472b8b93-8add-4e31-a738-e8af252336e6"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("48e0545c-1cfb-4c64-8b07-486b0724ffd4"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("4c12ef0d-fe6b-48e4-b345-74d60df6ed5b"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("4f5eaf2e-63bf-473c-9def-756bb6d7d3e7"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("52e2a289-38d1-4d37-a9c2-26b0b88e62d7"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("539af6ec-f0b3-468a-b6da-11819e8914ab"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("593ba880-7a9a-4738-ae10-4342ba31cf3a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("5b46de65-05eb-4335-8b4f-0db76fa6c0eb"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("5cc44d8b-1a27-4bf4-87d7-47ce43fe5774"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("61dff003-0cb2-485b-8443-c4dfa519a1eb"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("6321be07-68d4-4fa8-8b91-a1a39bc037b3"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("728b3af8-18b2-4729-9c39-1fa411c25ef8"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("79077afb-410d-4d24-88ea-f275d7d15abd"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("864c1de6-05f6-4c38-ba10-639efbfc8521"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("879dc2d4-0ae6-4a68-b599-2539210f9f83"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("89c7bc44-97b2-45e8-861a-86984d99f6fb"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("89d7ddac-ebf8-42ca-80f3-2093fa3c18a7"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("8bfaeecb-cfc8-41ae-8e57-32686138bb89"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("8c4fca72-43c6-42c4-a51f-21c86c5c08a9"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("8f179ef8-3fc9-485d-a9dc-6aab28a4e28c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("976ddf50-1f1a-41e6-983d-16c01e17aa39"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("a1e59195-1864-4c23-84bb-a7406e96aa1d"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("a41fc9ff-0d28-4608-95c1-ffae411c19ee"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("aa89d1a2-1a77-43bc-a751-8270e3a60d28"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("acb27316-c395-4ec8-a5b9-02d21dfb0138"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("b035ee8b-514d-4781-a320-734c36eae22f"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("b1c4b4f9-d87f-40b8-8821-22934efe1582"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("b5980d37-cd7e-4ce0-8cd9-f52c6a33ab9a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("b5d1ee51-a37e-4572-a410-97a5c9fae3a5"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("b7921ed7-5f75-4842-b955-246f70e5772a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("b94a3c04-3921-4f8a-98f8-3cbf369ff02c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("bfa96dbe-55d6-48ab-bef8-e842009cc57c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("c172dd10-3568-4fff-b2e0-7d32472a6817"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("c2103920-c8e2-473f-8b54-32721eea7e4d"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("c84a6713-aeba-4883-ba73-fc21c6bcc789"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("c92fa3bb-32e4-4d0f-9363-d33085ea6aa9"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("cad06fd6-0be6-4732-b1fd-66062bf2cb98"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("cda45c28-8227-4a7d-99c7-01c6b1b17309"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("e05bbfea-2cb7-4790-9394-b86bcb0cb300"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("e22c8849-3a9a-4154-b943-ea12d0c7a9ff"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("e22ffeb1-8dfc-4453-a159-a41db836da9f"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("e4996b7b-6792-42e2-8c7c-8344882549aa"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("e58f0d7e-b83f-416d-ad86-f38ab2a01599"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("e6112bc4-b31b-4d36-835f-c790aa8470cb"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("ec42dee5-ae85-429c-a4bb-2d0d7c141da7"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("f3a271e1-8978-47f3-877c-e6d45a6c20a7"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("f9e9f28d-00c1-45bf-a7d6-6e6f75c69db9"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("facd7879-8b40-4d5d-8db7-dc1c3541c8a9"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("fb3ae191-96f1-496b-933c-14aff91ede23"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("fd30c32e-f416-46fd-9494-b72a874a3f09"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("fe2edcce-5299-437c-b7d2-71b7b9210e8b"));
        }
    }
}
