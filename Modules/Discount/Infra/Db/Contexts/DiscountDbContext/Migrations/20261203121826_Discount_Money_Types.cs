using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Discount.Infra.Db.Contexts.DiscountDbContext.Migrations
{
    /// <inheritdoc />
    public partial class Discount_Money_Types : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "discount_fixed_price_value",
                schema: "discount",
                table: "coupon",
                type: "numeric",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "discount_fixed_discount_amount_value",
                schema: "discount",
                table: "coupon",
                type: "numeric",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "discount_fixed_discount_amount_currency",
                schema: "discount",
                table: "coupon",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "discount_fixed_price_currency",
                schema: "discount",
                table: "coupon",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "discount_fixed_price_per_divider_currency",
                schema: "discount",
                table: "coupon",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "discount_fixed_price_per_divider_value",
                schema: "discount",
                table: "coupon",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "discount_fixed_discount_amount_currency",
                schema: "discount",
                table: "coupon");

            migrationBuilder.DropColumn(
                name: "discount_fixed_price_currency",
                schema: "discount",
                table: "coupon");

            migrationBuilder.DropColumn(
                name: "discount_fixed_price_per_divider_currency",
                schema: "discount",
                table: "coupon");

            migrationBuilder.DropColumn(
                name: "discount_fixed_price_per_divider_value",
                schema: "discount",
                table: "coupon");

            migrationBuilder.AlterColumn<decimal>(
                name: "discount_fixed_price_value",
                schema: "discount",
                table: "coupon",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<decimal>(
                name: "discount_fixed_discount_amount_value",
                schema: "discount",
                table: "coupon",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric");
        }
    }
}
