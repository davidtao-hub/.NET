using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JiDingChanYeYuan.Migrations
{
    /// <inheritdoc />
    public partial class RestorationUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Restorations_Machines_MachineId",
                table: "Restorations");

            migrationBuilder.DropIndex(
                name: "IX_Restorations_MachineId",
                table: "Restorations");

            migrationBuilder.CreateTable(
                name: "MachineRestoration",
                columns: table => new
                {
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    RestorationsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MachineRestoration", x => new { x.MachineId, x.RestorationsId });
                    table.ForeignKey(
                        name: "FK_MachineRestoration_Machines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MachineRestoration_Restorations_RestorationsId",
                        column: x => x.RestorationsId,
                        principalTable: "Restorations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_MachineRestoration_RestorationsId",
                table: "MachineRestoration",
                column: "RestorationsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MachineRestoration");

            migrationBuilder.CreateIndex(
                name: "IX_Restorations_MachineId",
                table: "Restorations",
                column: "MachineId");

            migrationBuilder.AddForeignKey(
                name: "FK_Restorations_Machines_MachineId",
                table: "Restorations",
                column: "MachineId",
                principalTable: "Machines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
