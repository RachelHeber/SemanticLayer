using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SemanticLayer.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddConnectionString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConnectionStringReference",
                schema: "semantic",
                table: "Connections");

            migrationBuilder.AddColumn<string>(
                name: "ConnectionString",
                schema: "semantic",
                table: "Connections",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConnectionString",
                schema: "semantic",
                table: "Connections");

            migrationBuilder.AddColumn<string>(
                name: "ConnectionStringReference",
                schema: "semantic",
                table: "Connections",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
