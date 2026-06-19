using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmergencySystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateVehiclesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vehicle_Responder_ResponderId",
                table: "Vehicle");

            migrationBuilder.DropIndex(
                name: "IX_Vehicle_ResponderId",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "ResponderId",
                table: "Vehicle");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ResponderId",
                table: "Vehicle",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_ResponderId",
                table: "Vehicle",
                column: "ResponderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicle_Responder_ResponderId",
                table: "Vehicle",
                column: "ResponderId",
                principalTable: "Responder",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
