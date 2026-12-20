using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace PruebaTecnica.Infraestructura.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class CrearLogisticaMySql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Ciudades",
                columns: table => new
                {
                    IdCiudad = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ciudades", x => x.IdCiudad);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Consecutivos",
                columns: table => new
                {
                    Codigo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    UltimoNumero = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consecutivos", x => x.Codigo);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Parametros",
                columns: table => new
                {
                    Codigo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(22,6)", precision: 22, scale: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parametros", x => x.Codigo);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RangosValorDeclarado",
                columns: table => new
                {
                    IdRango = table.Column<int>(type: "int", nullable: false),
                    Hasta = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Porcentaje = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RangosValorDeclarado", x => x.IdRango);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Hash = table.Column<byte[]>(type: "varbinary(32)", maxLength: 32, nullable: false),
                    Sal = table.Column<byte[]>(type: "varbinary(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.IdUsuario);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Envios",
                columns: table => new
                {
                    NumeroRemesa = table.Column<long>(type: "bigint", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    Remitente_Documento_Numero = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Remitente_Documento_Tipo = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false),
                    Remitente_PrimerNombre = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                    Remitente_SegundoNombre = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    Remitente_PrimerApellido = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                    Remitente_SegundoApellido = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    Remitente_IdCiudad = table.Column<int>(type: "int", nullable: false),
                    Remitente_Ciudad = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Remitente_Direccion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Remitente_Telefono = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    Destinatario_Documento_Numero = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Destinatario_Documento_Tipo = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false),
                    Destinatario_PrimerNombre = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                    Destinatario_SegundoNombre = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    Destinatario_PrimerApellido = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                    Destinatario_SegundoApellido = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    Destinatario_IdCiudad = table.Column<int>(type: "int", nullable: false),
                    Destinatario_Ciudad = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Destinatario_Direccion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Destinatario_Telefono = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    Dimensiones_Largo = table.Column<decimal>(type: "decimal(9,3)", precision: 9, scale: 3, nullable: false),
                    Dimensiones_Ancho = table.Column<decimal>(type: "decimal(9,3)", precision: 9, scale: 3, nullable: false),
                    Dimensiones_Alto = table.Column<decimal>(type: "decimal(9,3)", precision: 9, scale: 3, nullable: false),
                    Peso = table.Column<decimal>(type: "decimal(9,3)", precision: 9, scale: 3, nullable: false),
                    ValorDeclarado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TarifaBase = table.Column<decimal>(type: "decimal(22,6)", precision: 22, scale: 6, nullable: false),
                    PesoBase = table.Column<decimal>(type: "decimal(22,6)", precision: 22, scale: 6, nullable: false),
                    ValorKiloAdicional = table.Column<decimal>(type: "decimal(22,6)", precision: 22, scale: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Envios", x => x.NumeroRemesa);
                    table.ForeignKey(
                        name: "FK_Envios_Ciudades_Destinatario_IdCiudad",
                        column: x => x.Destinatario_IdCiudad,
                        principalTable: "Ciudades",
                        principalColumn: "IdCiudad",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Envios_Ciudades_Remitente_IdCiudad",
                        column: x => x.Remitente_IdCiudad,
                        principalTable: "Ciudades",
                        principalColumn: "IdCiudad",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Envios_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Liquidaciones",
                columns: table => new
                {
                    EnvioNumeroRemesa = table.Column<long>(type: "bigint", nullable: false),
                    Volumen = table.Column<decimal>(type: "decimal(26,9)", precision: 26, scale: 9, nullable: false),
                    ValorBruto = table.Column<decimal>(type: "decimal(24,2)", precision: 24, scale: 2, nullable: false),
                    PorcentajeRecargo = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    Recargo = table.Column<decimal>(type: "decimal(24,2)", precision: 24, scale: 2, nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(24,2)", precision: 24, scale: 2, nullable: false),
                    PorcentajeIva = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    Iva = table.Column<decimal>(type: "decimal(24,2)", precision: 24, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(24,2)", precision: 24, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Liquidaciones", x => x.EnvioNumeroRemesa);
                    table.ForeignKey(
                        name: "FK_Liquidaciones_Envios_EnvioNumeroRemesa",
                        column: x => x.EnvioNumeroRemesa,
                        principalTable: "Envios",
                        principalColumn: "NumeroRemesa",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Envios_Destinatario_IdCiudad",
                table: "Envios",
                column: "Destinatario_IdCiudad");

            migrationBuilder.CreateIndex(
                name: "IX_Envios_IdUsuario",
                table: "Envios",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Envios_Remitente_IdCiudad",
                table: "Envios",
                column: "Remitente_IdCiudad");

            migrationBuilder.CreateIndex(
                name: "IX_RangosValorDeclarado_Hasta",
                table: "RangosValorDeclarado",
                column: "Hasta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Nombre",
                table: "Usuarios",
                column: "Nombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consecutivos");

            migrationBuilder.DropTable(
                name: "Liquidaciones");

            migrationBuilder.DropTable(
                name: "Parametros");

            migrationBuilder.DropTable(
                name: "RangosValorDeclarado");

            migrationBuilder.DropTable(
                name: "Envios");

            migrationBuilder.DropTable(
                name: "Ciudades");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
