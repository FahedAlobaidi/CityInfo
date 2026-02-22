using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CityInfo.Migrations
{
    /// <inheritdoc />
    public partial class IntitialDataSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_pointOfInterests_cities_cityId",
                table: "pointOfInterests");

            migrationBuilder.DropColumn(
                name: "Desciption",
                table: "pointOfInterests");

            migrationBuilder.RenameColumn(
                name: "cityId",
                table: "pointOfInterests",
                newName: "CityId");

            migrationBuilder.RenameIndex(
                name: "IX_pointOfInterests_cityId",
                table: "pointOfInterests",
                newName: "IX_pointOfInterests_CityId");

            migrationBuilder.AlterColumn<int>(
                name: "CityId",
                table: "pointOfInterests",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "cities",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "was one of the best cities in the world", "Baghdad" },
                    { 2, "the city that i lived in for the most of my live", "Amman" },
                    { 3, "most beautiful skyscraper in the world", "Dubai" }
                });

            migrationBuilder.InsertData(
                table: "pointOfInterests",
                columns: new[] { "Id", "CityId", "Description", "Name" },
                values: new object[,]
                {
                    { 1, 1, "the most visited urban park", "Central park" },
                    { 2, 1, "skyscraper located in the midtowm", "Empire State building" },
                    { 3, 2, "most beautiful skyscraper in the world", "Burj khalifa" },
                    { 4, 3, "biggest staduim in eurpe", "Camp Nou" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_pointOfInterests_cities_CityId",
                table: "pointOfInterests",
                column: "CityId",
                principalTable: "cities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_pointOfInterests_cities_CityId",
                table: "pointOfInterests");

            migrationBuilder.DeleteData(
                table: "pointOfInterests",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "pointOfInterests",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "pointOfInterests",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "pointOfInterests",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.RenameColumn(
                name: "CityId",
                table: "pointOfInterests",
                newName: "cityId");

            migrationBuilder.RenameIndex(
                name: "IX_pointOfInterests_CityId",
                table: "pointOfInterests",
                newName: "IX_pointOfInterests_cityId");

            migrationBuilder.AlterColumn<int>(
                name: "cityId",
                table: "pointOfInterests",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Desciption",
                table: "pointOfInterests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_pointOfInterests_cities_cityId",
                table: "pointOfInterests",
                column: "cityId",
                principalTable: "cities",
                principalColumn: "Id");
        }
    }
}
