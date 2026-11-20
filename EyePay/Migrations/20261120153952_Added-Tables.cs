using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EyePay.Migrations
{
    /// <inheritdoc />
    public partial class AddedTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Account_Customers_CustomerId",
                table: "Account");

            migrationBuilder.DropForeignKey(
                name: "FK_Account_Merchant_MerchantId",
                table: "Account");

            migrationBuilder.DropForeignKey(
                name: "FK_Merchant_MerchantCategory_CategoryId",
                table: "Merchant");

            migrationBuilder.DropForeignKey(
                name: "FK_POS_Merchant_MerchantId",
                table: "POS");

            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Account_AccountIdFrom",
                table: "Transaction");

            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Account_AccountIdTo",
                table: "Transaction");

            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_POS_POSId",
                table: "Transaction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transaction",
                table: "Transaction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_POS",
                table: "POS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MerchantCategory",
                table: "MerchantCategory");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Merchant",
                table: "Merchant");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Account",
                table: "Account");

            migrationBuilder.RenameTable(
                name: "Transaction",
                newName: "Transactions");

            migrationBuilder.RenameTable(
                name: "POS",
                newName: "POSs");

            migrationBuilder.RenameTable(
                name: "MerchantCategory",
                newName: "MerchantCategories");

            migrationBuilder.RenameTable(
                name: "Merchant",
                newName: "Merchants");

            migrationBuilder.RenameTable(
                name: "Account",
                newName: "Accounts");

            migrationBuilder.RenameIndex(
                name: "IX_Transaction_POSId",
                table: "Transactions",
                newName: "IX_Transactions_POSId");

            migrationBuilder.RenameIndex(
                name: "IX_Transaction_AccountIdTo",
                table: "Transactions",
                newName: "IX_Transactions_AccountIdTo");

            migrationBuilder.RenameIndex(
                name: "IX_Transaction_AccountIdFrom",
                table: "Transactions",
                newName: "IX_Transactions_AccountIdFrom");

            migrationBuilder.RenameIndex(
                name: "IX_POS_MerchantId",
                table: "POSs",
                newName: "IX_POSs_MerchantId");

            migrationBuilder.RenameIndex(
                name: "IX_Merchant_CategoryId",
                table: "Merchants",
                newName: "IX_Merchants_CategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Account_MerchantId",
                table: "Accounts",
                newName: "IX_Accounts_MerchantId");

            migrationBuilder.RenameIndex(
                name: "IX_Account_CustomerId",
                table: "Accounts",
                newName: "IX_Accounts_CustomerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transactions",
                table: "Transactions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_POSs",
                table: "POSs",
                column: "POSId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MerchantCategories",
                table: "MerchantCategories",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Merchants",
                table: "Merchants",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Accounts",
                table: "Accounts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_Customers_CustomerId",
                table: "Accounts",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_Merchants_MerchantId",
                table: "Accounts",
                column: "MerchantId",
                principalTable: "Merchants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Merchants_MerchantCategories_CategoryId",
                table: "Merchants",
                column: "CategoryId",
                principalTable: "MerchantCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_POSs_Merchants_MerchantId",
                table: "POSs",
                column: "MerchantId",
                principalTable: "Merchants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Accounts_AccountIdFrom",
                table: "Transactions",
                column: "AccountIdFrom",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Accounts_AccountIdTo",
                table: "Transactions",
                column: "AccountIdTo",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_POSs_POSId",
                table: "Transactions",
                column: "POSId",
                principalTable: "POSs",
                principalColumn: "POSId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_Customers_CustomerId",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_Merchants_MerchantId",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_Merchants_MerchantCategories_CategoryId",
                table: "Merchants");

            migrationBuilder.DropForeignKey(
                name: "FK_POSs_Merchants_MerchantId",
                table: "POSs");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Accounts_AccountIdFrom",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Accounts_AccountIdTo",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_POSs_POSId",
                table: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transactions",
                table: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_POSs",
                table: "POSs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Merchants",
                table: "Merchants");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MerchantCategories",
                table: "MerchantCategories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Accounts",
                table: "Accounts");

            migrationBuilder.RenameTable(
                name: "Transactions",
                newName: "Transaction");

            migrationBuilder.RenameTable(
                name: "POSs",
                newName: "POS");

            migrationBuilder.RenameTable(
                name: "Merchants",
                newName: "Merchant");

            migrationBuilder.RenameTable(
                name: "MerchantCategories",
                newName: "MerchantCategory");

            migrationBuilder.RenameTable(
                name: "Accounts",
                newName: "Account");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_POSId",
                table: "Transaction",
                newName: "IX_Transaction_POSId");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_AccountIdTo",
                table: "Transaction",
                newName: "IX_Transaction_AccountIdTo");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_AccountIdFrom",
                table: "Transaction",
                newName: "IX_Transaction_AccountIdFrom");

            migrationBuilder.RenameIndex(
                name: "IX_POSs_MerchantId",
                table: "POS",
                newName: "IX_POS_MerchantId");

            migrationBuilder.RenameIndex(
                name: "IX_Merchants_CategoryId",
                table: "Merchant",
                newName: "IX_Merchant_CategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Accounts_MerchantId",
                table: "Account",
                newName: "IX_Account_MerchantId");

            migrationBuilder.RenameIndex(
                name: "IX_Accounts_CustomerId",
                table: "Account",
                newName: "IX_Account_CustomerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transaction",
                table: "Transaction",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_POS",
                table: "POS",
                column: "POSId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Merchant",
                table: "Merchant",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MerchantCategory",
                table: "MerchantCategory",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Account",
                table: "Account",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Account_Customers_CustomerId",
                table: "Account",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Account_Merchant_MerchantId",
                table: "Account",
                column: "MerchantId",
                principalTable: "Merchant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Merchant_MerchantCategory_CategoryId",
                table: "Merchant",
                column: "CategoryId",
                principalTable: "MerchantCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_POS_Merchant_MerchantId",
                table: "POS",
                column: "MerchantId",
                principalTable: "Merchant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_Account_AccountIdFrom",
                table: "Transaction",
                column: "AccountIdFrom",
                principalTable: "Account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_Account_AccountIdTo",
                table: "Transaction",
                column: "AccountIdTo",
                principalTable: "Account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_POS_POSId",
                table: "Transaction",
                column: "POSId",
                principalTable: "POS",
                principalColumn: "POSId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
