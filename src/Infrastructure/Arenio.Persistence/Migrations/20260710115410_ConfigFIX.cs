using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arenio.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ConfigFIX : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stadiums_StadiumOwnerProfiles_StadiumOwnerProfileId",
                table: "Stadiums");

            migrationBuilder.DropIndex(
                name: "IX_StadiumOwnerProfiles_UserId",
                table: "StadiumOwnerProfiles");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "StadiumOwnerProfiles");

            migrationBuilder.AddColumn<string>(
                name: "RejectReason",
                table: "Stadiums",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAt",
                table: "Stadiums",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewedById",
                table: "Stadiums",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "StadiumOwnerProfiles",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "OwnerRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RejectReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwnerRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OwnerRequests_AspNetUsers_ReviewedById",
                        column: x => x.ReviewedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OwnerRequests_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Stadiums_ReviewedById",
                table: "Stadiums",
                column: "ReviewedById");

            migrationBuilder.CreateIndex(
                name: "IX_StadiumOwnerProfiles_UserId",
                table: "StadiumOwnerProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OwnerRequests_ReviewedById",
                table: "OwnerRequests",
                column: "ReviewedById");

            migrationBuilder.CreateIndex(
                name: "IX_OwnerRequests_UserId",
                table: "OwnerRequests",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Stadiums_AspNetUsers_ReviewedById",
                table: "Stadiums",
                column: "ReviewedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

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
                name: "FK_Stadiums_AspNetUsers_ReviewedById",
                table: "Stadiums");

            migrationBuilder.DropForeignKey(
                name: "FK_Stadiums_StadiumOwnerProfiles_StadiumOwnerProfileId",
                table: "Stadiums");

            migrationBuilder.DropTable(
                name: "OwnerRequests");

            migrationBuilder.DropIndex(
                name: "IX_Stadiums_ReviewedById",
                table: "Stadiums");

            migrationBuilder.DropIndex(
                name: "IX_StadiumOwnerProfiles_UserId",
                table: "StadiumOwnerProfiles");

            migrationBuilder.DropColumn(
                name: "RejectReason",
                table: "Stadiums");

            migrationBuilder.DropColumn(
                name: "ReviewedAt",
                table: "Stadiums");

            migrationBuilder.DropColumn(
                name: "ReviewedById",
                table: "Stadiums");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "StadiumOwnerProfiles");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "StadiumOwnerProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_StadiumOwnerProfiles_UserId",
                table: "StadiumOwnerProfiles",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Stadiums_StadiumOwnerProfiles_StadiumOwnerProfileId",
                table: "Stadiums",
                column: "StadiumOwnerProfileId",
                principalTable: "StadiumOwnerProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
