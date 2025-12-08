using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ValidationDemo.Migrations
{
    /// <inheritdoc />
    public partial class personal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcceptTerms",
                table: "Users");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AcceptTerms",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
