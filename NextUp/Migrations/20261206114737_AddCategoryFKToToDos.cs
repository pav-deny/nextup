using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NextUp.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryFKToToDos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "ToDo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ToDo_CategoryId",
                table: "ToDo",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_ToDo_Categories_CategoryId",
                table: "ToDo",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ToDo_Categories_CategoryId",
                table: "ToDo");

            migrationBuilder.DropIndex(
                name: "IX_ToDo_CategoryId",
                table: "ToDo");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "ToDo");
        }
    }
}
