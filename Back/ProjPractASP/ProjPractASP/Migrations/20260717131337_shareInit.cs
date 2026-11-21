using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjPractASP.Migrations
{
    /// <inheritdoc />
    public partial class shareInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "PaydayCount",
                table: "ShareCompanyVariants",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaydayCount",
                table: "ShareCompanyVariants");
        }
    }
}
