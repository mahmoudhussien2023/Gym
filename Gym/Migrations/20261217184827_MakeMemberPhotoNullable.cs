using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym.Migrations
{
    /// <inheritdoc />
    public partial class MakeMemberPhotoNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MembersShips_Members_MemberId",
                table: "MembersShips");

            migrationBuilder.DropIndex(
                name: "IX_MembersShips_MemberId",
                table: "MembersShips");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "plans",
                newName: "Price");

            migrationBuilder.AddColumn<int>(
                name: "MembersId",
                table: "MembersShips",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Photo",
                table: "Members",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_MembersShips_MembersId",
                table: "MembersShips",
                column: "MembersId");

            migrationBuilder.AddForeignKey(
                name: "FK_MembersShips_Members_MembersId",
                table: "MembersShips",
                column: "MembersId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MembersShips_Members_MembersId",
                table: "MembersShips");

            migrationBuilder.DropIndex(
                name: "IX_MembersShips_MembersId",
                table: "MembersShips");

            migrationBuilder.DropColumn(
                name: "MembersId",
                table: "MembersShips");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "plans",
                newName: "price");

            migrationBuilder.AlterColumn<string>(
                name: "Photo",
                table: "Members",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MembersShips_MemberId",
                table: "MembersShips",
                column: "MemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_MembersShips_Members_MemberId",
                table: "MembersShips",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
