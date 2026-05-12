using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLoan.Infra.Migrations
{
    /// <inheritdoc />
    public partial class AddPagamentoToEmprestimo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Pago",
                table: "Emprestimos",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Pago",
                table: "Emprestimos");
        }
    }
}
