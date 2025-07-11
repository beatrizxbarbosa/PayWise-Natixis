using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PayWise.Server.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bank",
                columns: table => new
                {
                    bankId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    bankName = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    bankLocation = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    phone = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Bank__E710188CBC1BD09E", x => x.bankId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    userId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    email = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    phone = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    passwordHash = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    userRole = table.Column<int>(type: "int", nullable: false),
                    userStatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Users__CB9A1CFF5E05A6B3", x => x.userId);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    notificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    notificationMessage = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    notificationDate = table.Column<DateOnly>(type: "date", nullable: false),
                    notificationStatus = table.Column<bool>(type: "bit", nullable: false),
                    notificationTypeId = table.Column<int>(type: "int", nullable: false),
                    userId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Notifica__4BA5CEA96021B4A0", x => x.notificationId);
                    table.ForeignKey(
                        name: "FK__Notificat__userI__5AEE82B9",
                        column: x => x.userId,
                        principalTable: "Users",
                        principalColumn: "userId");
                });

            migrationBuilder.CreateTable(
                name: "UserBank",
                columns: table => new
                {
                    userId = table.Column<int>(type: "int", nullable: false),
                    bankId = table.Column<int>(type: "int", nullable: false),
                    creationDate = table.Column<DateOnly>(type: "date", nullable: true),
                    isMainAccount = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_UserBank", x => new { x.userId, x.bankId });
                    table.ForeignKey(
                        name: "FK__UserBank__bankId__68487DD7",
                        column: x => x.bankId,
                        principalTable: "Bank",
                        principalColumn: "bankId");
                    table.ForeignKey(
                        name: "FK__UserBank__userId__6754599E",
                        column: x => x.userId,
                        principalTable: "Users",
                        principalColumn: "userId");
                });

            migrationBuilder.CreateTable(
                name: "Wallet",
                columns: table => new
                {
                    walletId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    balance = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    userId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Wallet__3785C870B649CBDC", x => x.walletId);
                    table.ForeignKey(
                        name: "FK__Wallet__userId__5DCAEF64",
                        column: x => x.userId,
                        principalTable: "Users",
                        principalColumn: "userId");
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    transactionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    transactionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    paymentDate = table.Column<DateOnly>(type: "date", nullable: false),
                    amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    walletId = table.Column<int>(type: "int", nullable: true),
                    transactionTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Transact__9B57CF7228351867", x => x.transactionId);
                    table.ForeignKey(
                        name: "FK__Transacti__walle__6383C8BA",
                        column: x => x.walletId,
                        principalTable: "Wallet",
                        principalColumn: "walletId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_userId",
                table: "Notifications",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_walletId",
                table: "Transactions",
                column: "walletId");

            migrationBuilder.CreateIndex(
                name: "IX_UserBank_bankId",
                table: "UserBank",
                column: "bankId");

            migrationBuilder.CreateIndex(
                name: "UQ__Users__AB6E61644BE28ACA",
                table: "Users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Users__B43B145F5E601E4D",
                table: "Users",
                column: "phone",
                unique: true,
                filter: "[phone] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Wallet_userId",
                table: "Wallet",
                column: "userId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "UserBank");

            migrationBuilder.DropTable(
                name: "Wallet");

            migrationBuilder.DropTable(
                name: "Bank");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
