using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementApp.Migrations
{
    public partial class RenameBorrowerCardNoToCardNo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rename column BorrowerCardNo to CardNo in BookLoans table
            migrationBuilder.DropForeignKey(
                name: "FK_BookLoans_Borrowers_BorrowerCardNo",
                table: "BookLoans");

            migrationBuilder.RenameColumn(
                name: "BorrowerCardNo",
                table: "BookLoans",
                newName: "CardNo");

            migrationBuilder.RenameIndex(
                name: "IX_BookLoans_BorrowerCardNo",
                table: "BookLoans",
                newName: "IX_BookLoans_CardNo");

            // Recreate FK to Borrowers.CardNo
            migrationBuilder.AddForeignKey(
                name: "FK_BookLoans_Borrowers_CardNo",
                table: "BookLoans",
                column: "CardNo",
                principalTable: "Borrowers",
                principalColumn: "CardNo",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookLoans_Borrowers_CardNo",
                table: "BookLoans");

            migrationBuilder.RenameIndex(
                name: "IX_BookLoans_CardNo",
                table: "BookLoans",
                newName: "IX_BookLoans_BorrowerCardNo");

            migrationBuilder.RenameColumn(
                name: "CardNo",
                table: "BookLoans",
                newName: "BorrowerCardNo");

            migrationBuilder.AddForeignKey(
                name: "FK_BookLoans_Borrowers_BorrowerCardNo",
                table: "BookLoans",
                column: "BorrowerCardNo",
                principalTable: "Borrowers",
                principalColumn: "CardNo",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
