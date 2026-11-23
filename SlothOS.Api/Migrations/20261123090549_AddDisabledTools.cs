using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SlothOS.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddDisabledTools : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DisabledTools",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisabledTools",
                table: "AspNetUsers");
        }
    }
}
