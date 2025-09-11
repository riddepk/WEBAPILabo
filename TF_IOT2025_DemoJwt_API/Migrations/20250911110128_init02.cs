using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TF_IOT2025_DemoJwt_API.Migrations
{
    /// <inheritdoc />
    public partial class init02 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ArduinoSensors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DefinitionOfEvent = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DigitalValue = table.Column<double>(type: "float", nullable: true),
                    AnanlogicValue = table.Column<bool>(type: "bit", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    HouseOwner = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArduinoSensors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArduinoSensors_Houses_HouseOwner",
                        column: x => x.HouseOwner,
                        principalTable: "Houses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArduinoSensors_Category",
                table: "ArduinoSensors",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_ArduinoSensors_HouseOwner",
                table: "ArduinoSensors",
                column: "HouseOwner");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArduinoSensors");
        }
    }
}
