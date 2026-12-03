using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 
namespace OffFoodApi.Migrations
{
    /// <inheritdoc />
    public partial class MigracaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TB_OFERTAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                    Descricao = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    Categoria = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                    PrecoOriginal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PrecoPromocional = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    JanelaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JanelaFim = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_OFERTAS", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "TB_OFERTAS",
                columns: new[] { "Id", "Categoria", "Descricao", "JanelaFim", "JanelaInicio", "PrecoOriginal", "PrecoPromocional", "Quantidade", "Titulo" },
                values: new object[,]
                {
                    { 1, "Pizza", "Duas pizzas margherita pelo preço de uma.", new DateTime(2026, 12, 1, 22, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 18, 0, 0, 0, DateTimeKind.Unspecified), 59.90m, 29.95m, 20, "Pizza Margherita em dobro" },
                    { 2, "Lanche", "Hambúrguer artesanal com batata rústica e refrigerante.", new DateTime(2026, 12, 2, 15, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 11, 0, 0, 0, DateTimeKind.Unspecified), 42.00m, 32.90m, 15, "Combo hambúrguer + batata" },
                    { 3, "Bebida", "Sucos de laranja, limão ou maracujá feitos na hora.", new DateTime(2026, 12, 2, 20, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 8, 0, 0, 0, DateTimeKind.Unspecified), 12.00m, 7.90m, 30, "Suco natural 500 ml" }
                });

            migrationBuilder.InsertData(
                table: "TB_OFERTAS",
                columns: new[] { "Id", "Categoria", "Descricao", "JanelaFim", "JanelaInicio", "PrecoOriginal", "PrecoPromocional", "Quantidade", "Status", "Titulo" },
                values: new object[] { 4, "Sobremesa", "Pudim, mousse ou torta gelada, conforme o estoque do dia.", new DateTime(2026, 12, 3, 18, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 12, 0, 0, 0, DateTimeKind.Unspecified), 18.00m, 11.90m, 10, 1, "Sobremesa do dia" });

            migrationBuilder.CreateIndex(
                name: "IX_TB_OFERTAS_Titulo",
                table: "TB_OFERTAS",
                column: "Titulo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TB_OFERTAS");
        }
    }
}
