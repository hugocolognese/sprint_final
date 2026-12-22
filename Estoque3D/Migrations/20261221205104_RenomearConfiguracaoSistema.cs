using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Estoque3D.Migrations
{
    /// <inheritdoc />
    public partial class RenomearConfiguracaoSistema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfiguracoesOficina");

            migrationBuilder.CreateTable(
                name: "ConfiguracoesSistema",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NomeEmpresa = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PlanoAtivo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LimiteImpressoras = table.Column<int>(type: "int", nullable: false),
                    LimiteEquipe = table.Column<int>(type: "int", nullable: false),
                    TarifaEnergiaKwh = table.Column<decimal>(type: "decimal(10,4)", nullable: false),
                    ValorHoraImpressao = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TaxaShopeePercentual = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    TaxaMercadoLivrePercentual = table.Column<decimal>(type: "decimal(5,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracoesSistema", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfiguracoesSistema");

            migrationBuilder.CreateTable(
                name: "ConfiguracoesOficina",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    LimiteEquipe = table.Column<int>(type: "int", nullable: false),
                    LimiteImpressoras = table.Column<int>(type: "int", nullable: false),
                    NomeOficina = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PlanoAtivo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TarifaEnergiaKwh = table.Column<decimal>(type: "decimal(10,4)", nullable: false),
                    TaxaMercadoLivrePercentual = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    TaxaShopeePercentual = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    ValorHoraImpressao = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracoesOficina", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
