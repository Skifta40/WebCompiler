using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Webcompiler.Migrations
{
    /// <inheritdoc />
    public partial class EnableRlsForMirgrationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($"ALTER TABLE \"__EFMigrationsHistory\" ENABLE ROW LEVEL SECURITY;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
