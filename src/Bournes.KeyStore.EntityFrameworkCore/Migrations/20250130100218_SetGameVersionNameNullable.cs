using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bournes.KeyStore.Migrations
{
    /// <inheritdoc />
    public partial class SetGameVersionNameNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppGameVersions_AppGames_GameId",
                table: "AppGameVersions");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AppGameVersions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<Guid>(
                name: "GameId",
                table: "AppGameVersions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AppGameVersions_AppGames_GameId",
                table: "AppGameVersions",
                column: "GameId",
                principalTable: "AppGames",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppGameVersions_AppGames_GameId",
                table: "AppGameVersions");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AppGameVersions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "GameId",
                table: "AppGameVersions",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_AppGameVersions_AppGames_GameId",
                table: "AppGameVersions",
                column: "GameId",
                principalTable: "AppGames",
                principalColumn: "Id");
        }
    }
}
