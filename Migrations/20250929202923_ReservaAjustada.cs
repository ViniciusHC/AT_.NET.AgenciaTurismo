using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgenciaTurismo.Migrations
{
    /// <inheritdoc />
    public partial class ReservaAjustada : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reservas_ClienteId",
                table: "Reservas");

            migrationBuilder.CreateTable(
                name: "PacoteTuristicoDestinos",
                columns: table => new
                {
                    DestinosId = table.Column<int>(type: "INTEGER", nullable: false),
                    PacotesId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PacoteTuristicoDestinos", x => new { x.DestinosId, x.PacotesId });
                    table.ForeignKey(
                        name: "FK_PacoteTuristicoDestinos_Destinos_DestinosId",
                        column: x => x.DestinosId,
                        principalTable: "Destinos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PacoteTuristicoDestinos_PacotesTuristicos_PacotesId",
                        column: x => x.PacotesId,
                        principalTable: "PacotesTuristicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_ClienteId_PacoteTuristicoId",
                table: "Reservas",
                columns: new[] { "ClienteId", "PacoteTuristicoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PacoteTuristicoDestinos_PacotesId",
                table: "PacoteTuristicoDestinos",
                column: "PacotesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PacoteTuristicoDestinos");

            migrationBuilder.DropIndex(
                name: "IX_Reservas_ClienteId_PacoteTuristicoId",
                table: "Reservas");

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_ClienteId",
                table: "Reservas",
                column: "ClienteId");
        }
    }
}
