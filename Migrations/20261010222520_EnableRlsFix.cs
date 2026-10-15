using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Webcompiler.Migrations
{
    /// <inheritdoc />
    public partial class EnableRlsFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var t in new[] { "Students", "Professors", "Assessments", "AssessmentSubmissions", "ContainerData", "CodeExecData" })
                migrationBuilder.Sql($"ALTER TABLE \"{t}\" ENABLE ROW LEVEL SECURITY;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
