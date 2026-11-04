using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rentaly.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class UpdateContentEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IconClass",
                table: "Processes");

            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "OurFutures",
                newName: "IconClass");

            migrationBuilder.RenameColumn(
                name: "OurFutureId",
                table: "OurFutures",
                newName: "OurFeatureId");

            migrationBuilder.RenameColumn(
                name: "BranchCount",
                table: "Abouts",
                newName: "YearsOfExperience");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IconClass",
                table: "OurFutures",
                newName: "ImageUrl");

            migrationBuilder.RenameColumn(
                name: "OurFeatureId",
                table: "OurFutures",
                newName: "OurFutureId");

            migrationBuilder.RenameColumn(
                name: "YearsOfExperience",
                table: "Abouts",
                newName: "BranchCount");

            migrationBuilder.AddColumn<string>(
                name: "IconClass",
                table: "Processes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
