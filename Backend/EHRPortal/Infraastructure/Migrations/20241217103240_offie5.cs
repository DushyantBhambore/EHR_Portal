using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infraastructure.Migrations
{
    /// <inheritdoc />
    public partial class offie5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SOAPNote",
                columns: table => new
                {
                    SoapNotesId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppoinmentId = table.Column<int>(type: "int", nullable: false),
                    subjective = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    objective = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    assessment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    plan = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SOAPNote", x => x.SoapNotesId);
                    table.ForeignKey(
                        name: "FK_SOAPNote_Appoinment_AppoinmentId",
                        column: x => x.AppoinmentId,
                        principalTable: "Appoinment",
                        principalColumn: "AppoinemntId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SOAPNote_AppoinmentId",
                table: "SOAPNote",
                column: "AppoinmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SOAPNote");
        }
    }
}
