using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjPractASP.Migrations
{
    /// <inheritdoc />
    public partial class ForecastAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Contracts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SuppilerCode = table.Column<long>(type: "INTEGER", nullable: false),
                    ContractCode = table.Column<long>(type: "INTEGER", nullable: false),
                    ExternalNumber = table.Column<string>(type: "TEXT", nullable: false),
                    ContractDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contracts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContractTerms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ContractCode = table.Column<long>(type: "INTEGER", nullable: false),
                    OrderYearMonth = table.Column<string>(type: "TEXT", nullable: false),
                    PaymentDelayDays = table.Column<int>(type: "INTEGER", nullable: false),
                    CombineContractCodeAndDate = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractTerms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ForecastShipments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SuppilerCode = table.Column<long>(type: "INTEGER", nullable: false),
                    ContractCode = table.Column<long>(type: "INTEGER", nullable: false),
                    OrderNumber = table.Column<long>(type: "INTEGER", nullable: false),
                    ForecastYearMonth = table.Column<string>(type: "TEXT", nullable: false),
                    ForecastShipmentDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ForecastShipmentAmount = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ForecastShipments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SuppilerCode = table.Column<long>(type: "INTEGER", nullable: false),
                    ContractCode = table.Column<long>(type: "INTEGER", nullable: false),
                    OrderNumber = table.Column<long>(type: "INTEGER", nullable: false),
                    OrderYearMonth = table.Column<string>(type: "TEXT", nullable: false),
                    OrderAmount = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Shipments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SuppilerCode = table.Column<long>(type: "INTEGER", nullable: false),
                    ContractCode = table.Column<long>(type: "INTEGER", nullable: false),
                    OrderNumber = table.Column<long>(type: "INTEGER", nullable: false),
                    ShipmentDocNumber = table.Column<long>(type: "INTEGER", nullable: false),
                    ShipmentDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ShipmentAmount = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shipments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ShipmentShares",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SuppilerCode = table.Column<long>(type: "INTEGER", nullable: false),
                    ShareMouth0 = table.Column<long>(type: "INTEGER", nullable: false),
                    ShareMouth1 = table.Column<long>(type: "INTEGER", nullable: false),
                    ShareMouth2 = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentShares", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SuppilerDebts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SuppilerCode = table.Column<long>(type: "INTEGER", nullable: false),
                    ContractCode = table.Column<long>(type: "INTEGER", nullable: false),
                    DebtDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DebtAmount = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuppilerDebts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Suppilers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SuppilerCode = table.Column<long>(type: "INTEGER", nullable: false),
                    SuppilerName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppilers", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Contracts");

            migrationBuilder.DropTable(
                name: "ContractTerms");

            migrationBuilder.DropTable(
                name: "ForecastShipments");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Shipments");

            migrationBuilder.DropTable(
                name: "ShipmentShares");

            migrationBuilder.DropTable(
                name: "SuppilerDebts");

            migrationBuilder.DropTable(
                name: "Suppilers");
        }
    }
}
