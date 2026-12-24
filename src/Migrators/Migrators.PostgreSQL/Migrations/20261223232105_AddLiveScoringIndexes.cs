using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Migrators.PostgreSQL.Migrations
{
    /// <inheritdoc />
    public partial class AddLiveScoringIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PlayerMatchStatistics_MatchId_PlayerId_Deleted",
                schema: "Catalog",
                table: "PlayerMatchStatistics",
                columns: new[] { "MatchId", "PlayerId", "Deleted" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchInnings_MatchId_InningsNumber_Deleted",
                schema: "Catalog",
                table: "MatchInnings",
                columns: new[] { "MatchId", "InningsNumber", "Deleted" });

            migrationBuilder.CreateIndex(
                name: "IX_BallByBall_MatchId_InningsNumber_Deleted",
                schema: "Catalog",
                table: "BallByBall",
                columns: new[] { "MatchId", "InningsNumber", "Deleted" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PlayerMatchStatistics_MatchId_PlayerId_Deleted",
                schema: "Catalog",
                table: "PlayerMatchStatistics");

            migrationBuilder.DropIndex(
                name: "IX_MatchInnings_MatchId_InningsNumber_Deleted",
                schema: "Catalog",
                table: "MatchInnings");

            migrationBuilder.DropIndex(
                name: "IX_BallByBall_MatchId_InningsNumber_Deleted",
                schema: "Catalog",
                table: "BallByBall");
        }
    }
}
