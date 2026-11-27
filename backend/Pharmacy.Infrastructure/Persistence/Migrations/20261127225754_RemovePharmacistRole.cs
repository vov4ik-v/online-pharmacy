using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemovePharmacistRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM users WHERE role = 'Pharmacist';");

            migrationBuilder.DropForeignKey(
                name: "fk_users_pharmacies_pharmacy_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "ix_users_pharmacy_id",
                table: "users");

            migrationBuilder.DropCheckConstraint(
                name: "ck_users_pharmacist_has_pharmacy",
                table: "users");

            migrationBuilder.DropColumn(
                name: "pharmacy_id",
                table: "users");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "pharmacy_id",
                table: "users",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_users_pharmacy_id",
                table: "users",
                column: "pharmacy_id");

            migrationBuilder.AddCheckConstraint(
                name: "ck_users_pharmacist_has_pharmacy",
                table: "users",
                sql: "role <> 'Pharmacist' OR pharmacy_id IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "fk_users_pharmacies_pharmacy_id",
                table: "users",
                column: "pharmacy_id",
                principalTable: "pharmacies",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
