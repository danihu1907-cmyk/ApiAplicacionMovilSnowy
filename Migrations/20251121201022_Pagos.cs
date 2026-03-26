using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AReyes.Migrations
{
    /// <inheritdoc />
    public partial class Pagos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pagos",
                columns: table => new
                {
                    PagoId = table.Column<string>(type: "varchar", nullable: false, defaultValueSql: "generar_clave_Pago()"),
                    MercadoPagoId = table.Column<string>(type: "varchar(100)", nullable: false),
                    Folio = table.Column<string>(type: "varchar(50)", nullable: false),
                    MontoTotal = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    Moneda = table.Column<string>(type: "varchar(3)", nullable: false, defaultValue: "MXN"),
                    Estado = table.Column<string>(type: "varchar(50)", nullable: false),
                    MetodoPago = table.Column<string>(type: "varchar(100)", nullable: false),
                    UltimosDigitos = table.Column<string>(type: "varchar(50)", nullable: false),
                    FechaPago = table.Column<DateTime>(type: "timestamp", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    EmailCliente = table.Column<string>(type: "varchar(200)", nullable: false),
                    NombreCliente = table.Column<string>(type: "varchar(200)", nullable: false),
                    DireccionEnvio = table.Column<string>(type: "varchar(500)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PagoId", x => x.PagoId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pagos");
        }
    }
}
