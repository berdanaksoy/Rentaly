using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rentaly.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class RenameOurFeaturesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_OurFutures",
                table: "OurFutures");

            migrationBuilder.RenameTable(
                name: "OurFutures",
                newName: "OurFeatures");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OurFeatures",
                table: "OurFeatures",
                column: "OurFeatureId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_OurFeatures",
                table: "OurFeatures");

            migrationBuilder.RenameTable(
                name: "OurFeatures",
                newName: "OurFutures");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OurFutures",
                table: "OurFutures",
                column: "OurFeatureId");
        }
    }
}
