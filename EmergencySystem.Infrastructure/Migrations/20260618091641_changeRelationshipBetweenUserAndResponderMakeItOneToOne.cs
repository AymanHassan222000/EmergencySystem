using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmergencySystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class changeRelationshipBetweenUserAndResponderMakeItOneToOne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Responder_UserId",
                table: "Responder");

            migrationBuilder.CreateIndex(
                name: "IX_Responder_UserId",
                table: "Responder",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Responder_UserId",
                table: "Responder");

            migrationBuilder.CreateIndex(
                name: "IX_Responder_UserId",
                table: "Responder",
                column: "UserId");
        }
    }
}
