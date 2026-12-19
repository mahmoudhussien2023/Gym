using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym.Migrations
{
    /// <inheritdoc />
    public partial class AddGenderToMember : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "gunder",
                table: "Trainers",
                newName: "Gender");

            migrationBuilder.RenameColumn(
                name: "gunder",
                table: "Members",
                newName: "Gender");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MembersShips_Members_MemberId",
                table: "MembersShips");

            migrationBuilder.DropIndex(
                name: "IX_MembersShips_MemberId",
                table: "MembersShips");

            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "Trainers",
                newName: "gunder");

            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "Members",
                newName: "gunder");

            migrationBuilder.AddColumn<int>(
                name: "MembersId",
                table: "MembersShips",
                type: "int",
                nullable: false,
                defaultValue: 0);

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
    }
}
