using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arenio.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class OutBox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Stadiums_StadiumId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_StadiumOwnerProfiles_AspNetUsers_UserId",
                table: "StadiumOwnerProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_Stadiums_StadiumOwnerProfiles_StadiumOwnerProfileId",
                table: "Stadiums");

            migrationBuilder.CreateTable(
                name: "OutboxMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Payload = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Processed = table.Column<bool>(type: "bit", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboxMessages", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Stadiums_StadiumId",
                table: "Bookings",
                column: "StadiumId",
                principalTable: "Stadiums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StadiumOwnerProfiles_AspNetUsers_UserId",
                table: "StadiumOwnerProfiles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Stadiums_StadiumOwnerProfiles_StadiumOwnerProfileId",
                table: "Stadiums",
                column: "StadiumOwnerProfileId",
                principalTable: "StadiumOwnerProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Stadiums_StadiumId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_StadiumOwnerProfiles_AspNetUsers_UserId",
                table: "StadiumOwnerProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_Stadiums_StadiumOwnerProfiles_StadiumOwnerProfileId",
                table: "Stadiums");

            migrationBuilder.DropTable(
                name: "OutboxMessages");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Stadiums_StadiumId",
                table: "Bookings",
                column: "StadiumId",
                principalTable: "Stadiums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StadiumOwnerProfiles_AspNetUsers_UserId",
                table: "StadiumOwnerProfiles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Stadiums_StadiumOwnerProfiles_StadiumOwnerProfileId",
                table: "Stadiums",
                column: "StadiumOwnerProfileId",
                principalTable: "StadiumOwnerProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
