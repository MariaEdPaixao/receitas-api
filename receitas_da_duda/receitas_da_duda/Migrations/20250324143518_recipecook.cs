using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace receitas_da_duda.Migrations
{
    /// <inheritdoc />
    public partial class recipecook : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RecipesCook",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    Title = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    Ingredients = table.Column<string>(type: "NVARCHAR2(800)", maxLength: 800, nullable: false),
                    Instructions = table.Column<string>(type: "NVARCHAR2(800)", maxLength: 800, nullable: false),
                    Category = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipesCook", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecipesCook");
        }
    }
}
