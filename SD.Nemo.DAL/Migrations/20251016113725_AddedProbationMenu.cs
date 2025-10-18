using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddedProbationMenu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("14fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "MenuDisplayName",
                value: "Calculation");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22544069-4752-4c14-af1c-000beeb4f11c"),
                column: "MenuDisplayName",
                value: "Annual Components");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22644069-4752-4c14-af1c-000beeb4f11c"),
                column: "MenuDisplayName",
                value: "Appraisal Letter");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22744069-4752-4c14-af1c-000beeb4f11c"),
                column: "MenuDisplayName",
                value: "Onboarding");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("32fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "MenuDisplayName",
                value: "Master");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("33fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "MenuDisplayName",
                value: "Calculation");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("34fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "MenuDisplayName",
                value: "Report");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("94fe850f-d059-48f2-8c2d-6833d256962b"),
                column: "SrNo",
                value: 85);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("97c848a7-e087-43ec-ad31-a67fa5904bcf"),
                column: "MenuDisplayName",
                value: "Definition");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a40d4470-4277-4f37-9dc8-8499408806a8"),
                column: "MenuDisplayName",
                value: "Menu Master");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b4bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 81);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b5bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 83);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 79);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a86b9bd6-14a4-4e72-9781-a465aabb3576"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Loan Apply", 82 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a89b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 86);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 110);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a91b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 100);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"),
                column: "MenuDisplayName",
                value: "Menu Role");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"),
                column: "SrNo",
                value: 84);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee194"),
                column: "MenuDisplayName",
                value: "Minimum Wages");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("f310197b-f0fd-4e96-bc3d-0e3cfae31029"),
                column: "MenuDisplayName",
                value: "Financial Dashboard");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"),
                column: "MenuDisplayName",
                value: "Company Group");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"),
                column: "MenuDisplayName",
                value: "Financial Year");

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[,]
                {
                    { new Guid("a83b4bd6-14a4-5e72-9781-a465aabb3576"), "Leave Approval", "Regularization Approval", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/supervisor-attedance-leave-dashboard", "Testing", 78, 1 },
                    { new Guid("df66588c-8e38-5124-ba99-16d7ca9ee196"), "Probation Setting", "ProbationSetting", new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "/master/branch-probation-setting", "Testing", 111, 1 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b4bd6-14a4-5e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-5124-ba99-16d7ca9ee196"));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("14fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "MenuDisplayName",
                value: "Gratuity calculation");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22544069-4752-4c14-af1c-000beeb4f11c"),
                column: "MenuDisplayName",
                value: "AnnualComponent");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22644069-4752-4c14-af1c-000beeb4f11c"),
                column: "MenuDisplayName",
                value: "Appraisel letter");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22744069-4752-4c14-af1c-000beeb4f11c"),
                column: "MenuDisplayName",
                value: "On Boarding");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("32fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "MenuDisplayName",
                value: "Arrear masterr");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("33fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "MenuDisplayName",
                value: "Arrear Calculation");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("34fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "MenuDisplayName",
                value: "Arrear Report");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("94fe850f-d059-48f2-8c2d-6833d256962b"),
                column: "SrNo",
                value: 84);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("97c848a7-e087-43ec-ad31-a67fa5904bcf"),
                column: "MenuDisplayName",
                value: "Defination");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a40d4470-4277-4f37-9dc8-8499408806a8"),
                column: "MenuDisplayName",
                value: "MenuMaster");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b4bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 79);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b5bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 82);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 78);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a86b9bd6-14a4-4e72-9781-a465aabb3576"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Loan apply", 81 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a89b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 85);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 100);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a91b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 86);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"),
                column: "MenuDisplayName",
                value: "MenuRole");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"),
                column: "SrNo",
                value: 83);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee194"),
                column: "MenuDisplayName",
                value: "Minimun Wages");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("f310197b-f0fd-4e96-bc3d-0e3cfae31029"),
                column: "MenuDisplayName",
                value: "Finacial Dashboard");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"),
                column: "MenuDisplayName",
                value: "Companygroup");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"),
                column: "MenuDisplayName",
                value: "FinancialYear");
        }
    }
}
