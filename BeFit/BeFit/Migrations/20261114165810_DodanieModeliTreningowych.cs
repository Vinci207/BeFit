using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeFit.Migrations
{
    /// <inheritdoc />
    public partial class DodanieModeliTreningowych : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SesjeTreningowe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DataRozpoczecia = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataZakonczenia = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SesjeTreningowe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TypyCwiczen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nazwa = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypyCwiczen", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WykonaneCwiczenia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TypCwiczeniaId = table.Column<int>(type: "INTEGER", nullable: false),
                    SesjaTreningowaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Obciazenie = table.Column<decimal>(type: "TEXT", nullable: false),
                    LiczbaSerii = table.Column<int>(type: "INTEGER", nullable: false),
                    LiczbaPowtorzen = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WykonaneCwiczenia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WykonaneCwiczenia_SesjeTreningowe_SesjaTreningowaId",
                        column: x => x.SesjaTreningowaId,
                        principalTable: "SesjeTreningowe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WykonaneCwiczenia_TypyCwiczen_TypCwiczeniaId",
                        column: x => x.TypCwiczeniaId,
                        principalTable: "TypyCwiczen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WykonaneCwiczenia_SesjaTreningowaId",
                table: "WykonaneCwiczenia",
                column: "SesjaTreningowaId");

            migrationBuilder.CreateIndex(
                name: "IX_WykonaneCwiczenia_TypCwiczeniaId",
                table: "WykonaneCwiczenia",
                column: "TypCwiczeniaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WykonaneCwiczenia");

            migrationBuilder.DropTable(
                name: "SesjeTreningowe");

            migrationBuilder.DropTable(
                name: "TypyCwiczen");
        }
    }
}
