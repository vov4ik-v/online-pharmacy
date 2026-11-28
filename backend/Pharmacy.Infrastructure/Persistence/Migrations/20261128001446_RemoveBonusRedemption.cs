using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveBonusRedemption : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_orders_amounts",
                table: "orders");

            migrationBuilder.DropCheckConstraint(
                name: "ck_bonus_transactions_amount_sign",
                table: "bonus_transactions");

            migrationBuilder.Sql("DELETE FROM bonus_transactions WHERE type <> 'Accrual';");
            migrationBuilder.Sql(
                "UPDATE bonus_transactions t SET balance_after = s.running FROM (" +
                "SELECT id, SUM(amount) OVER (PARTITION BY loyalty_card_id ORDER BY created_at, id) AS running " +
                "FROM bonus_transactions) s WHERE t.id = s.id;");
            migrationBuilder.Sql(
                "UPDATE loyalty_cards c SET bonus_balance = COALESCE(" +
                "(SELECT SUM(amount) FROM bonus_transactions t WHERE t.loyalty_card_id = c.id), 0);");

            migrationBuilder.DropColumn(
                name: "bonuses_redeemed",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "type",
                table: "bonus_transactions");

            migrationBuilder.AddCheckConstraint(
                name: "ck_orders_amounts",
                table: "orders",
                sql: "subtotal >= 0 AND discount >= 0 AND delivery_fee >= 0 AND bonuses_to_accrue >= 0 AND total >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_bonus_transactions_amount",
                table: "bonus_transactions",
                sql: "amount > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_orders_amounts",
                table: "orders");

            migrationBuilder.DropCheckConstraint(
                name: "ck_bonus_transactions_amount",
                table: "bonus_transactions");

            migrationBuilder.AddColumn<decimal>(
                name: "bonuses_redeemed",
                table: "orders",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "type",
                table: "bonus_transactions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddCheckConstraint(
                name: "ck_orders_amounts",
                table: "orders",
                sql: "subtotal >= 0 AND discount >= 0 AND delivery_fee >= 0 AND bonuses_redeemed >= 0 AND bonuses_to_accrue >= 0 AND total >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_bonus_transactions_amount_sign",
                table: "bonus_transactions",
                sql: "(type = 'Accrual' AND amount > 0) OR (type = 'Redemption' AND amount < 0)");
        }
    }
}
