using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DiaryApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The previous release created this same table with EnsureCreated.
            migrationBuilder.Sql("""
                CREATE TABLE IF NOT EXISTS "Entries" (
                    "Id" INTEGER NOT NULL CONSTRAINT "PK_Entries" PRIMARY KEY AUTOINCREMENT,
                    "Title" TEXT NOT NULL,
                    "Content" TEXT NOT NULL,
                    "CreatedAt" TEXT NOT NULL
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Entries");
        }
    }
}
