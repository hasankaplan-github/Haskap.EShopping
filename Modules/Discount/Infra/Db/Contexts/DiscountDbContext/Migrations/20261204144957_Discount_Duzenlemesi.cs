using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Discount.Infra.Db.Contexts.DiscountDbContext.Migrations
{
    /// <inheritdoc />
    public partial class Discount_Duzenlemesi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "discount_fixed_discount_amount_currency",
                schema: "discount",
                table: "coupon");

            migrationBuilder.DropColumn(
                name: "discount_fixed_discount_amount_value",
                schema: "discount",
                table: "coupon");

            migrationBuilder.DropColumn(
                name: "discount_fixed_price_currency",
                schema: "discount",
                table: "coupon");

            migrationBuilder.DropColumn(
                name: "discount_fixed_price_per_divider_value",
                schema: "discount",
                table: "coupon");

            migrationBuilder.DropColumn(
                name: "discount_is_free_shipping_discount",
                schema: "discount",
                table: "coupon");

            migrationBuilder.RenameColumn(
                name: "discount_fixed_price_value",
                schema: "discount",
                table: "coupon",
                newName: "discount_fixed_amount_value");

            migrationBuilder.RenameColumn(
                name: "discount_fixed_price_per_divider_currency",
                schema: "discount",
                table: "coupon",
                newName: "discount_fixed_amount_currency");

            migrationBuilder.RenameColumn(
                name: "discount_percentage_discount_value",
                schema: "discount",
                table: "coupon",
                newName: "discount_percentage");

            migrationBuilder.AlterColumn<decimal>(
                name: "discount_fixed_amount_value",
                schema: "discount",
                table: "coupon",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<string>(
                name: "discount_fixed_amount_currency",
                schema: "discount",
                table: "coupon",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "discount_type",
                schema: "discount",
                table: "coupon",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "discount_type",
                schema: "discount",
                table: "coupon");

            migrationBuilder.RenameColumn(
                name: "discount_fixed_amount_value",
                schema: "discount",
                table: "coupon",
                newName: "discount_fixed_price_value");

            migrationBuilder.RenameColumn(
                name: "discount_fixed_amount_currency",
                schema: "discount",
                table: "coupon",
                newName: "discount_fixed_price_per_divider_currency");

            migrationBuilder.RenameColumn(
                name: "discount_percentage",
                schema: "discount",
                table: "coupon",
                newName: "discount_percentage_discount_value");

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

            migrationBuilder.AlterColumn<string>(
                name: "discount_fixed_price_per_divider_currency",
                schema: "discount",
                table: "coupon",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "discount_fixed_discount_amount_currency",
                schema: "discount",
                table: "coupon",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "discount_fixed_discount_amount_value",
                schema: "discount",
                table: "coupon",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "discount_fixed_price_currency",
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

            migrationBuilder.AddColumn<bool>(
                name: "discount_is_free_shipping_discount",
                schema: "discount",
                table: "coupon",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
