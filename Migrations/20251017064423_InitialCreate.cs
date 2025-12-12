using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace autominus.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Markes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LastModified = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Markes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Modeliai",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LastModified = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    MarkesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modeliai", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Modeliai_Markes_MarkesId",
                        column: x => x.MarkesId,
                        principalTable: "Markes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Masinos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Created = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    ModeliaiId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Masinos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Masinos_Modeliai_ModeliaiId",
                        column: x => x.ModeliaiId,
                        principalTable: "Modeliai",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Masinos_ModeliaiId",
                table: "Masinos",
                column: "ModeliaiId");

            migrationBuilder.CreateIndex(
                name: "IX_Modeliai_MarkesId",
                table: "Modeliai",
                column: "MarkesId");
            migrationBuilder.Sql("INSERT INTO `Markes` (`Name`, `Description`, `LastModified`) VALUES " +
                                 "('Toyota','Reliable Japanese brand', NOW())," +
                                 "('BMW','German premium brand', NOW())," +
                                 "('Ford','American mass-market brand', NOW());");

            // Seed Modeliai (assumes Markes IDs will be 1,2,3)
            migrationBuilder.Sql("INSERT INTO `Modeliai` (`Name`, `Description`, `LastModified`, `MarkesId`) VALUES " +
                                 "('Corolla','Compact sedan', NOW(), 1)," +
                                 "('RAV4','Compact SUV', NOW(), 1)," +
                                 "('3 Series','Compact executive car', NOW(), 2)," +
                                 "('X5','Mid-size luxury SUV', NOW(), 2)," +
                                 "('Focus','Compact family hatchback', NOW(), 3)," +
                                 "('Mustang','Sports coupe', NOW(), 3);");

            // Seed Masinos (Name is variant). Adjust numeric literals to match your Price type.
            migrationBuilder.Sql("INSERT INTO `Masinos` (`Name`, `Description`, `Created`, `Price`, `ModeliaiId`) VALUES " +
                                 "('Corolla SE','1.8L, automatic, cloth', NOW(), 19999.00, 1)," +
                                 "('Corolla Hybrid','1.8L hybrid, excellent economy', NOW(), 22999.00, 1)," +
                                 "('RAV4 LE','2.5L, FWD', NOW(), 25950.00, 2)," +
                                 "('3 Series 320i','2.0L turbo, RWD', NOW(), 35500.00, 3)," +
                                 "('3 Series M Sport','Sport package', NOW(), 42500.00, 3)," +
                                 "('X5 xDrive40i','3.0L turbo, AWD', NOW(), 61500.00, 4)," +
                                 "('Focus Titanium','1.0L EcoBoost, high trim', NOW(), 17900.00, 5)," +
                                 "('Mustang GT','5.0L V8', NOW(), 55900.00, 6)," +
                                 "('Mustang EcoBoost','2.3L turbo', NOW(), 41900.00, 6);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Masinos");

            migrationBuilder.DropTable(
                name: "Modeliai");

            migrationBuilder.DropTable(
                name: "Markes");
        }
    }
}
