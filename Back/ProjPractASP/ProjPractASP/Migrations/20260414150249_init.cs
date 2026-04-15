using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjPractASP.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Variants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CompanyCode = table.Column<int>(type: "INTEGER", nullable: false),
                    CompanyName = table.Column<string>(type: "TEXT", nullable: false),
                    ClientCompanyCode = table.Column<int>(type: "INTEGER", nullable: false),
                    DocumentCode = table.Column<int>(type: "INTEGER", nullable: false),
                    DocumentData = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsDocumentPayment = table.Column<bool>(type: "INTEGER", nullable: false),
                    TermsOfPayment = table.Column<int>(type: "INTEGER", nullable: false),
                    PaymentCoust = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Variants", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Variants");
        }
    }
}
