using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SemanticLayer.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "semantic");

            migrationBuilder.CreateTable(
                name: "Connections",
                schema: "semantic",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ConnectionStringReference = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Connections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SemanticProperties",
                schema: "semantic",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    PropertyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PropertyValue = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SemanticProperties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SemanticTables",
                schema: "semantic",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConnectionId = table.Column<int>(type: "int", nullable: false),
                    Schema = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    TableName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    BusinessName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Visible = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SemanticTables", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SemanticTables_Connections_ConnectionId",
                        column: x => x.ConnectionId,
                        principalSchema: "semantic",
                        principalTable: "Connections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SemanticColumns",
                schema: "semantic",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SemanticTableId = table.Column<int>(type: "int", nullable: false),
                    ColumnName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    BusinessName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DataTypeHint = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Ordinal = table.Column<int>(type: "int", nullable: false),
                    Visible = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SemanticColumns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SemanticColumns_SemanticTables_SemanticTableId",
                        column: x => x.SemanticTableId,
                        principalSchema: "semantic",
                        principalTable: "SemanticTables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SemanticColumns_SemanticTableId_ColumnName",
                schema: "semantic",
                table: "SemanticColumns",
                columns: new[] { "SemanticTableId", "ColumnName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SemanticProperties_EntityType_EntityId_PropertyName",
                schema: "semantic",
                table: "SemanticProperties",
                columns: new[] { "EntityType", "EntityId", "PropertyName" });

            migrationBuilder.CreateIndex(
                name: "IX_SemanticTables_ConnectionId_Schema_TableName",
                schema: "semantic",
                table: "SemanticTables",
                columns: new[] { "ConnectionId", "Schema", "TableName" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SemanticColumns",
                schema: "semantic");

            migrationBuilder.DropTable(
                name: "SemanticProperties",
                schema: "semantic");

            migrationBuilder.DropTable(
                name: "SemanticTables",
                schema: "semantic");

            migrationBuilder.DropTable(
                name: "Connections",
                schema: "semantic");
        }
    }
}
