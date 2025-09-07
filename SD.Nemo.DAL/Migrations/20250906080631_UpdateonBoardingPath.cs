using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class UpdateonBoardingPath : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22744069-4752-4c14-af1c-000beeb4f11c"),
                column: "MenuPath",
                value: "/employee/employeeOnboardingRequest");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22744069-4752-4c14-af1c-000beeb4f11c"),
                column: "MenuPath",
                value: "/onboarding/onboarding-request");
        }
    }
}
