using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LinkUpPro.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBattleshipModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BattleshipMatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Player1Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Player2Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    CurrentTurnUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastTurnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    WinnerId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    WinnerReason = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FinishedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BattleshipMatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BattleshipMatches_Users_Player1Id",
                        column: x => x.Player1Id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BattleshipMatches_Users_Player2Id",
                        column: x => x.Player2Id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BattleshipMatches_Users_WinnerId",
                        column: x => x.WinnerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MatchAttacks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MatchId = table.Column<int>(type: "int", nullable: false),
                    AttackerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TargetRow = table.Column<int>(type: "int", nullable: false),
                    TargetCol = table.Column<int>(type: "int", nullable: false),
                    IsHit = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchAttacks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchAttacks_BattleshipMatches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "BattleshipMatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MatchAttacks_Users_AttackerId",
                        column: x => x.AttackerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MatchShips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MatchId = table.Column<int>(type: "int", nullable: false),
                    PlayerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ShipType = table.Column<int>(type: "int", nullable: false),
                    OriginRow = table.Column<int>(type: "int", nullable: false),
                    OriginCol = table.Column<int>(type: "int", nullable: false),
                    Direction = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchShips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchShips_BattleshipMatches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "BattleshipMatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MatchShips_Users_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BattleshipMatches_Player1Id",
                table: "BattleshipMatches",
                column: "Player1Id");

            migrationBuilder.CreateIndex(
                name: "IX_BattleshipMatches_Player2Id",
                table: "BattleshipMatches",
                column: "Player2Id");

            migrationBuilder.CreateIndex(
                name: "IX_BattleshipMatches_WinnerId",
                table: "BattleshipMatches",
                column: "WinnerId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchAttacks_AttackerId",
                table: "MatchAttacks",
                column: "AttackerId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchAttacks_MatchId",
                table: "MatchAttacks",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchShips_MatchId",
                table: "MatchShips",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchShips_PlayerId",
                table: "MatchShips",
                column: "PlayerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MatchAttacks");

            migrationBuilder.DropTable(
                name: "MatchShips");

            migrationBuilder.DropTable(
                name: "BattleshipMatches");
        }
    }
}
