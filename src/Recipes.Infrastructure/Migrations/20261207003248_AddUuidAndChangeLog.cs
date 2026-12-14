using System;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Recipes.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUuidAndChangeLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "Uuid",
                table: "Users",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            migrationBuilder.AddColumn<Guid>(
                name: "Uuid",
                table: "Units",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            migrationBuilder.AddColumn<Guid>(
                name: "Uuid",
                table: "Steps",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            migrationBuilder.AddColumn<Guid>(
                name: "Uuid",
                table: "RefreshTokens",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            migrationBuilder.AddColumn<Guid>(
                name: "Uuid",
                table: "Recipes",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            migrationBuilder.AddColumn<Guid>(
                name: "Uuid",
                table: "PasswordResetTokens",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            migrationBuilder.AddColumn<Guid>(
                name: "Uuid",
                table: "Ingredients",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            migrationBuilder.AddColumn<Guid>(
                name: "Uuid",
                table: "Categories",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            migrationBuilder.CreateTable(
                name: "ChangeLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EntityUuid = table.Column<Guid>(type: "uuid", nullable: false),
                    EntityType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Change = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    OldValue = table.Column<JsonObject>(type: "jsonb", nullable: true),
                    NewValue = table.Column<JsonObject>(type: "jsonb", nullable: true),
                    Uuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChangeLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Uuid",
                table: "Users",
                column: "Uuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Units_Uuid",
                table: "Units",
                column: "Uuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Steps_Uuid",
                table: "Steps",
                column: "Uuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Uuid",
                table: "RefreshTokens",
                column: "Uuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_Uuid",
                table: "Recipes",
                column: "Uuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PasswordResetTokens_Uuid",
                table: "PasswordResetTokens",
                column: "Uuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_Uuid",
                table: "Ingredients",
                column: "Uuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Uuid",
                table: "Categories",
                column: "Uuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChangeLogs_EntityType_EntityUuid",
                table: "ChangeLogs",
                columns: new[] { "EntityType", "EntityUuid" });

            migrationBuilder.CreateIndex(
                name: "IX_ChangeLogs_Uuid",
                table: "ChangeLogs",
                column: "Uuid",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChangeLogs");

            migrationBuilder.DropIndex(
                name: "IX_Users_Uuid",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Units_Uuid",
                table: "Units");

            migrationBuilder.DropIndex(
                name: "IX_Steps_Uuid",
                table: "Steps");

            migrationBuilder.DropIndex(
                name: "IX_RefreshTokens_Uuid",
                table: "RefreshTokens");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_Uuid",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_PasswordResetTokens_Uuid",
                table: "PasswordResetTokens");

            migrationBuilder.DropIndex(
                name: "IX_Ingredients_Uuid",
                table: "Ingredients");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Uuid",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Uuid",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Uuid",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "Uuid",
                table: "Steps");

            migrationBuilder.DropColumn(
                name: "Uuid",
                table: "RefreshTokens");

            migrationBuilder.DropColumn(
                name: "Uuid",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "Uuid",
                table: "PasswordResetTokens");

            migrationBuilder.DropColumn(
                name: "Uuid",
                table: "Ingredients");

            migrationBuilder.DropColumn(
                name: "Uuid",
                table: "Categories");
        }
    }
}
