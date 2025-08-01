using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fixdb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_serviceRequests_Customers_CustomerId",
                table: "serviceRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_serviceRequests_Users_UserId",
                table: "serviceRequests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_serviceRequests",
                table: "serviceRequests");

            migrationBuilder.DropColumn(
                name: "BusinessName",
                table: "Users");

            migrationBuilder.RenameTable(
                name: "serviceRequests",
                newName: "ServiceRequests");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "ServiceRequests",
                newName: "CustomerRequesterId");

            migrationBuilder.RenameColumn(
                name: "CustomerId",
                table: "ServiceRequests",
                newName: "BusinessOwnerId");

            migrationBuilder.RenameIndex(
                name: "IX_serviceRequests_UserId",
                table: "ServiceRequests",
                newName: "IX_ServiceRequests_CustomerRequesterId");

            migrationBuilder.RenameIndex(
                name: "IX_serviceRequests_CustomerId",
                table: "ServiceRequests",
                newName: "IX_ServiceRequests_BusinessOwnerId");

            migrationBuilder.AddColumn<long>(
                name: "BusinessId",
                table: "ServiceRequests",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ServiceRequests",
                table: "ServiceRequests",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Businesses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BusinessName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OwnerId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Businesses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Businesses_Customers_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_BusinessId",
                table: "ServiceRequests",
                column: "BusinessId");

            migrationBuilder.CreateIndex(
                name: "IX_Businesses_OwnerId",
                table: "Businesses",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceRequests_Businesses_BusinessId",
                table: "ServiceRequests",
                column: "BusinessId",
                principalTable: "Businesses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceRequests_Customers_BusinessOwnerId",
                table: "ServiceRequests",
                column: "BusinessOwnerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceRequests_Customers_CustomerRequesterId",
                table: "ServiceRequests",
                column: "CustomerRequesterId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceRequests_Businesses_BusinessId",
                table: "ServiceRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceRequests_Customers_BusinessOwnerId",
                table: "ServiceRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceRequests_Customers_CustomerRequesterId",
                table: "ServiceRequests");

            migrationBuilder.DropTable(
                name: "Businesses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ServiceRequests",
                table: "ServiceRequests");

            migrationBuilder.DropIndex(
                name: "IX_ServiceRequests_BusinessId",
                table: "ServiceRequests");

            migrationBuilder.DropColumn(
                name: "BusinessId",
                table: "ServiceRequests");

            migrationBuilder.RenameTable(
                name: "ServiceRequests",
                newName: "serviceRequests");

            migrationBuilder.RenameColumn(
                name: "CustomerRequesterId",
                table: "serviceRequests",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "BusinessOwnerId",
                table: "serviceRequests",
                newName: "CustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_ServiceRequests_CustomerRequesterId",
                table: "serviceRequests",
                newName: "IX_serviceRequests_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ServiceRequests_BusinessOwnerId",
                table: "serviceRequests",
                newName: "IX_serviceRequests_CustomerId");

            migrationBuilder.AddColumn<string>(
                name: "BusinessName",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_serviceRequests",
                table: "serviceRequests",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_serviceRequests_Customers_CustomerId",
                table: "serviceRequests",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_serviceRequests_Users_UserId",
                table: "serviceRequests",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
