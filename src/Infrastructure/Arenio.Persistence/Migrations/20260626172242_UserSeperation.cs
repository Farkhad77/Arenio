using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arenio.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UserSeperation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stadiums_AspNetUsers_OwnerId",
                table: "Stadiums");

            migrationBuilder.RenameColumn(
                name: "OwnerId",
                table: "Stadiums",
                newName: "StadiumOwnerProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_Stadiums_OwnerId",
                table: "Stadiums",
                newName: "IX_Stadiums_StadiumOwnerProfileId");

            migrationBuilder.RenameColumn(
                name: "ExpiryDate",
                table: "AspNetUsers",
                newName: "RefreshTokenExpiryDate");

            migrationBuilder.AlterColumn<string>(
                name: "RefreshToken",
                table: "AspNetUsers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "AspNetUsers",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLoginDate",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "StadiumOwnerProfile",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StadiumOwnerProfile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StadiumOwnerProfile_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StadiumOwnerProfile_UserId",
                table: "StadiumOwnerProfile",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Stadiums_StadiumOwnerProfile_StadiumOwnerProfileId",
                table: "Stadiums",
                column: "StadiumOwnerProfileId",
                principalTable: "StadiumOwnerProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stadiums_StadiumOwnerProfile_StadiumOwnerProfileId",
                table: "Stadiums");

            migrationBuilder.DropTable(
                name: "StadiumOwnerProfile");

            migrationBuilder.DropColumn(
                name: "LastLoginDate",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "StadiumOwnerProfileId",
                table: "Stadiums",
                newName: "OwnerId");

            migrationBuilder.RenameIndex(
                name: "IX_Stadiums_StadiumOwnerProfileId",
                table: "Stadiums",
                newName: "IX_Stadiums_OwnerId");

            migrationBuilder.RenameColumn(
                name: "RefreshTokenExpiryDate",
                table: "AspNetUsers",
                newName: "ExpiryDate");

            migrationBuilder.AlterColumn<string>(
                name: "RefreshToken",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AddForeignKey(
                name: "FK_Stadiums_AspNetUsers_OwnerId",
                table: "Stadiums",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
