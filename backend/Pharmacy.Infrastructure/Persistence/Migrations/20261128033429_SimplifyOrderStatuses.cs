using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyOrderStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE orders SET status = 'Confirmed' WHERE status IN ('Assembling', 'Reserved');");
            migrationBuilder.Sql("UPDATE orders SET status = 'Completed' WHERE status = 'Delivered';");
            migrationBuilder.Sql("UPDATE order_status_changes SET from_status = 'Confirmed' WHERE from_status IN ('Assembling', 'Reserved');");
            migrationBuilder.Sql("UPDATE order_status_changes SET from_status = 'Completed' WHERE from_status = 'Delivered';");
            migrationBuilder.Sql("UPDATE order_status_changes SET to_status = 'Confirmed' WHERE to_status IN ('Assembling', 'Reserved');");
            migrationBuilder.Sql("UPDATE order_status_changes SET to_status = 'Completed' WHERE to_status = 'Delivered';");
            migrationBuilder.Sql("DELETE FROM order_status_changes WHERE from_status IS NOT DISTINCT FROM to_status;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
