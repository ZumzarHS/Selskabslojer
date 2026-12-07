using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Selskabslojer.Platform.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261207132807_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "games",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                TemplateKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Configuration = table.Column<JsonElement>(type: "jsonb", nullable: false),
                Visibility = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_games", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "game_sessions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                GameId = table.Column<Guid>(type: "uuid", nullable: false),
                SessionCode = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                TemplateKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                TemplateVersion = table.Column<int>(type: "integer", nullable: false),
                ConfigurationSnapshot = table.Column<JsonElement>(type: "jsonb", nullable: false),
                State = table.Column<JsonElement>(type: "jsonb", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                StartedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                EndedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_game_sessions", x => x.Id);
                table.ForeignKey(
                    name: "FK_game_sessions_games_GameId",
                    column: x => x.GameId,
                    principalTable: "games",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "session_members",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                DisplayName = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                TokenHash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Role = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                JoinedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                LastSeenAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ConnectionStatus = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_session_members", x => x.Id);
                table.ForeignKey(
                    name: "FK_session_members_game_sessions_SessionId",
                    column: x => x.SessionId,
                    principalTable: "game_sessions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_game_sessions_GameId",
            table: "game_sessions",
            column: "GameId");

        migrationBuilder.CreateIndex(
            name: "IX_game_sessions_SessionCode",
            table: "game_sessions",
            column: "SessionCode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_session_members_SessionId",
            table: "session_members",
            column: "SessionId",
            unique: true,
            filter: "\"Role\" = 'Host'");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "session_members");

        migrationBuilder.DropTable(
            name: "game_sessions");

        migrationBuilder.DropTable(
            name: "games");
    }
}
