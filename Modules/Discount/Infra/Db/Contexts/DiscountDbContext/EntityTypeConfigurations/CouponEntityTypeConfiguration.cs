using Haskap.DddBase.Domain.Common;
using Haskap.DddBase.Infra.Db.Contexts.EfCoreContext.EntityTypeConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Discount.Domain.CouponAggregate;

namespace Modules.Discount.Infra.Db.Contexts.DiscountDbContext.EntityTypeConfigurations;

public class CouponEntityTypeConfiguration : BaseEntityTypeConfiguration<Coupon>
{
    public override void Configure(EntityTypeBuilder<Coupon> builder)
    {
        base.Configure(builder);

        builder.HasMany(x => x.Categories)
            .WithOne()
            .HasForeignKey(x => x.CouponId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.SelectedProductVariants)
            .WithOne()
            .HasForeignKey(x => x.CouponId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.OwnsOne(x => x.BasketMinTotalAmount, x =>
        {
            x.Ignore(y => y.Id);
            x.Property(y => y.Currency).HasConversion<string>();
        });

        builder.OwnsOne(x => x.UsageCount);

        builder.OwnsOne(typeof(DiscountContainer), "_discountContainer", x =>
        {
            x.Property("_discountType").HasColumnName("discount_type").HasConversion<string>();

            x.Property("_quantityDivider").HasColumnName("discount_quantity_divider");

            x.OwnsOne(typeof(Money), "_fixedAmount", y =>
            {
                y.Ignore("Id");
                y.Property("Value").HasColumnName("discount_fixed_amount_value");
                y.Property("Currency").HasColumnName("discount_fixed_amount_currency").HasConversion<string>();
            });

            x.Property("_percentage").HasColumnName("discount_percentage");

            x.Ignore("Discount");
        });

        builder.Ignore(x => x.Discount);

        builder.OwnsOne(x => x.DateRange);
    }
}
