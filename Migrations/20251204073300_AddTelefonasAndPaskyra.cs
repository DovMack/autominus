using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace autominus.Migrations
{
    /// <inheritdoc />
    public partial class AddTelefonasAndPaskyra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Telefonai",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PhoneNumber = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Telefonai", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Paskyros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TelefonasId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paskyros", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Paskyros_Telefonai_TelefonasId",
                        column: x => x.TelefonasId,
                        principalTable: "Telefonai",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TelefonasMasinos",
                columns: table => new
                {
                    TelefonasId = table.Column<int>(type: "int", nullable: false),
                    MasinaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TelefonasMasinos", x => new { x.TelefonasId, x.MasinaId });
                    table.ForeignKey(
                        name: "FK_TelefonasMasinos_Masinos_MasinaId",
                        column: x => x.MasinaId,
                        principalTable: "Masinos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TelefonasMasinos_Telefonai_TelefonasId",
                        column: x => x.TelefonasId,
                        principalTable: "Telefonai",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Telefonai",
                columns: new[] { "Id", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "+37061234567" },
                    { 2, "+37061234568" },
                    { 3, "+37061234569" },
                    { 4, "+37061234570" },
                    { 5, "+37061234571" }
                });

            migrationBuilder.InsertData(
                table: "Paskyros",
                columns: new[] { "Id", "Email", "Name", "TelefonasId" },
                values: new object[,]
                {
                    { 1, "john@example.com", "John Doe", 1 },
                    { 2, "jane@example.com", "Jane Smith", 2 }
                });

            migrationBuilder.InsertData(
                table: "TelefonasMasinos",
                columns: new[] { "MasinaId", "TelefonasId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 5, 1 },
                    { 2, 2 },
                    { 6, 2 },
                    { 3, 3 },
                    { 7, 3 },
                    { 1, 4 },
                    { 8, 4 },
                    { 4, 5 },
                    { 9, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Paskyros_TelefonasId",
                table: "Paskyros",
                column: "TelefonasId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TelefonasMasinos_MasinaId",
                table: "TelefonasMasinos",
                column: "MasinaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Paskyros");

            migrationBuilder.DropTable(
                name: "TelefonasMasinos");

            migrationBuilder.DropTable(
                name: "Telefonai");
        }
    }
}
