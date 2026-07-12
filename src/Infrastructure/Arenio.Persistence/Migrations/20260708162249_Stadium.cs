using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arenio.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Stadium : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StadiumOwnerProfile_AspNetUsers_UserId",
                table: "StadiumOwnerProfile");

            migrationBuilder.DropForeignKey(
                name: "FK_Stadiums_StadiumOwnerProfile_StadiumOwnerProfileId",
                table: "Stadiums");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StadiumOwnerProfile",
                table: "StadiumOwnerProfile");

            migrationBuilder.RenameTable(
                name: "StadiumOwnerProfile",
                newName: "StadiumOwnerProfiles");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Stadiums",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Payments",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Bookings",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_StadiumOwnerProfile_UserId",
                table: "StadiumOwnerProfiles",
                newName: "IX_StadiumOwnerProfiles_UserId");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Stadiums",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "VerificationStatus",
                table: "Stadiums",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_StadiumOwnerProfiles",
                table: "StadiumOwnerProfiles",
                column: "Id");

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
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StadiumOwnerProfiles_AspNetUsers_UserId",
                table: "StadiumOwnerProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_Stadiums_StadiumOwnerProfiles_StadiumOwnerProfileId",
                table: "Stadiums");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StadiumOwnerProfiles",
                table: "StadiumOwnerProfiles");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Stadiums");

            migrationBuilder.DropColumn(
                name: "VerificationStatus",
                table: "Stadiums");

            migrationBuilder.RenameTable(
                name: "StadiumOwnerProfiles",
                newName: "StadiumOwnerProfile");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Stadiums",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Payments",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Bookings",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "IX_StadiumOwnerProfiles_UserId",
                table: "StadiumOwnerProfile",
                newName: "IX_StadiumOwnerProfile_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StadiumOwnerProfile",
                table: "StadiumOwnerProfile",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StadiumOwnerProfile_AspNetUsers_UserId",
                table: "StadiumOwnerProfile",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Stadiums_StadiumOwnerProfile_StadiumOwnerProfileId",
                table: "Stadiums",
                column: "StadiumOwnerProfileId",
                principalTable: "StadiumOwnerProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
