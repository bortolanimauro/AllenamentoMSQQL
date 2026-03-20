using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestGemini.Migrations
{
    /// <inheritdoc />
    public partial class AlignCoachSettingsAndExerciseIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_Exercises_CategoryId'
                      AND object_id = OBJECT_ID(N'[Exercises]'))
                BEGIN
                    DROP INDEX [IX_Exercises_CategoryId] ON [Exercises];
                END
                """);

            migrationBuilder.AlterColumn<string>(
                name: "GeminiApiKey",
                table: "CoachSettings",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_Exercises_CategoryId_DifficultyScore'
                      AND object_id = OBJECT_ID(N'[Exercises]'))
                BEGIN
                    CREATE INDEX [IX_Exercises_CategoryId_DifficultyScore]
                    ON [Exercises] ([CategoryId], [DifficultyScore]);
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_Exercises_CategoryId_DifficultyScore'
                      AND object_id = OBJECT_ID(N'[Exercises]'))
                BEGIN
                    DROP INDEX [IX_Exercises_CategoryId_DifficultyScore] ON [Exercises];
                END
                """);

            migrationBuilder.AlterColumn<string>(
                name: "GeminiApiKey",
                table: "CoachSettings",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_Exercises_CategoryId'
                      AND object_id = OBJECT_ID(N'[Exercises]'))
                BEGIN
                    CREATE INDEX [IX_Exercises_CategoryId] ON [Exercises] ([CategoryId]);
                END
                """);
        }
    }
}
