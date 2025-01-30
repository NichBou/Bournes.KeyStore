using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bournes.KeyStore.Migrations
{
    /// <inheritdoc />
    public partial class AddBaseEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppGames",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Developer = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Publisher = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MinimumRequirements_OS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MinimumRequirements_Processor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MinimumRequirements_MemoryInGB = table.Column<int>(type: "int", nullable: true),
                    MinimumRequirements_Graphics = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MinimumRequirements_DirectX = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MinimumRequirements_Network = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MinimumRequirements_StorageInGB = table.Column<int>(type: "int", nullable: true),
                    MinimumRequirements_SoundCard = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MinimumRequirements_VRSupport = table.Column<bool>(type: "bit", nullable: true),
                    MinimumRequirements_AdditionalNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecommendedRequirements_OS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecommendedRequirements_Processor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecommendedRequirements_MemoryInGB = table.Column<int>(type: "int", nullable: true),
                    RecommendedRequirements_Graphics = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecommendedRequirements_DirectX = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecommendedRequirements_Network = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecommendedRequirements_StorageInGB = table.Column<int>(type: "int", nullable: true),
                    RecommendedRequirements_SoundCard = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecommendedRequirements_VRSupport = table.Column<bool>(type: "bit", nullable: true),
                    RecommendedRequirements_AdditionalNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppGames", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppPlatforms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppPlatforms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GameKeys",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GameVersionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlatformId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameKeys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppGameVersions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SalesAmount = table.Column<long>(type: "bigint", nullable: false),
                    GameId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppGameVersions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppGameVersions_AppGames_GameId",
                        column: x => x.GameId,
                        principalTable: "AppGames",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AppGenres",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    GameId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppGenres", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppGenres_AppGames_GameId",
                        column: x => x.GameId,
                        principalTable: "AppGames",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AppPrices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GameVersionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppPrices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppPrices_AppGameVersions_GameVersionId",
                        column: x => x.GameVersionId,
                        principalTable: "AppGameVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PriceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppTransactions_AppPrices_PriceId",
                        column: x => x.PriceId,
                        principalTable: "AppPrices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppGameVersions_GameId",
                table: "AppGameVersions",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "IX_AppGenres_GameId",
                table: "AppGenres",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "IX_AppPrices_GameVersionId",
                table: "AppPrices",
                column: "GameVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_AppTransactions_PriceId",
                table: "AppTransactions",
                column: "PriceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppGenres");

            migrationBuilder.DropTable(
                name: "AppPlatforms");

            migrationBuilder.DropTable(
                name: "AppTransactions");

            migrationBuilder.DropTable(
                name: "GameKeys");

            migrationBuilder.DropTable(
                name: "AppPrices");

            migrationBuilder.DropTable(
                name: "AppGameVersions");

            migrationBuilder.DropTable(
                name: "AppGames");
        }
    }
}
