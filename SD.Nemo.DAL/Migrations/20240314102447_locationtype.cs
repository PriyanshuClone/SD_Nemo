using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class locationtype : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //    migrationBuilder.CreateTable(
            //        name: "LocationTypes",
            //        schema: "dbo",
            //        columns: table => new
            //        {
            //            LocationTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //            LocationTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //            Status = table.Column<int>(type: "int", nullable: false),
            //            CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //            ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //            CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //            ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
            //        },
            //        constraints: table =>
            //        {
            //            table.PrimaryKey("PK_LocationTypes", x => x.LocationTypeId);
            //        });
            //}

            //protected override void Down(MigrationBuilder migrationBuilder)
            //{
            //    migrationBuilder.DropTable(
            //        name: "LocationTypes",
            //        schema: "dbo");
            //}
        }
    }
}
