using Haskap.DddBase.Domain.Common;
using Modules.Discount.Domain.Shared.Enums;

namespace Modules.Discount.Domain.CouponAggregate;

public class DiscountContainer
{
    private DiscountType _discountType;

    private int? _quantityDivider;
    private Money _fixedAmount;
    private decimal? _percentage;


    public Discount Discount
    {
        get => _discountType switch
        {
            DiscountType.FreeShipping => new FreeShippingDiscount(),

            DiscountType.FixedAmount => new FixedAmountDiscount(_fixedAmount),
            DiscountType.FixedAmountWithDivider => new FixedAmountWithDividerDiscount(_fixedAmount, _quantityDivider!.Value),

            DiscountType.FixedPriceWithDivider => new FixedPriceWithDividerDiscount(_fixedAmount, _quantityDivider!.Value),
            DiscountType.FixedPricePerDividerWithDivider => new FixedPricePerDividerWithDividerDiscount(_fixedAmount, _quantityDivider!.Value),
            
            DiscountType.Percentage => new PercentageDiscount(_percentage!.Value),
            DiscountType.PercentageWithDivider => new PercentageWithDividerDiscount(_percentage!.Value, _quantityDivider!.Value),
            DiscountType.PercentagePerDividerWithDivider => new PercentagePerDividerWithDividerDiscount(_percentage!.Value, _quantityDivider!.Value),

            _ => throw new ArgumentOutOfRangeException()
        };
        set
        {
            switch (value)
            {
                case FreeShippingDiscount freeShippingDiscount:
                    _discountType = DiscountType.FreeShipping;
                    _quantityDivider = null;
                    _fixedAmount = Money.Zero;
                    _percentage = null;
                    break;

                case FixedAmountDiscount fixedAmountDiscount:
                    _discountType = DiscountType.FixedAmount;
                    _quantityDivider = null;
                    _fixedAmount = fixedAmountDiscount.FixedAmount;
                    _percentage = null;
                    break;

                case FixedAmountWithDividerDiscount fixedAmountWithDividerDiscount:
                    _discountType = DiscountType.FixedAmountWithDivider;
                    _quantityDivider = fixedAmountWithDividerDiscount.QuantityDivider;
                    _fixedAmount = fixedAmountWithDividerDiscount.FixedAmount;
                    _percentage = null;
                    break;

                case FixedPriceWithDividerDiscount fixedPriceWithDividerDiscount:
                    _discountType = DiscountType.FixedPriceWithDivider;
                    _quantityDivider = fixedPriceWithDividerDiscount.QuantityDivider;
                    _fixedAmount = fixedPriceWithDividerDiscount.FixedPrice;
                    _percentage = null;
                    break;

                case FixedPricePerDividerWithDividerDiscount fixedPricePerDividerWithDividerDiscount:
                    _discountType = DiscountType.FixedPricePerDividerWithDivider;
                    _quantityDivider = fixedPricePerDividerWithDividerDiscount.QuantityDivider;
                    _fixedAmount = fixedPricePerDividerWithDividerDiscount.FixedPricePerDivider;
                    _percentage = null;
                    break;

                case PercentageDiscount percentageDiscount:
                    _discountType = DiscountType.Percentage;
                    _quantityDivider = null;
                    _fixedAmount = Money.Zero;
                    _percentage = percentageDiscount.Percentage;
                    break;

                case PercentageWithDividerDiscount percentageWithDividerDiscount:
                    _discountType = DiscountType.PercentageWithDivider;
                    _quantityDivider = percentageWithDividerDiscount.QuantityDivider;
                    _fixedAmount = Money.Zero;
                    _percentage = percentageWithDividerDiscount.Percentage;
                    break;

                case PercentagePerDividerWithDividerDiscount percentagePerDividerWithDividerDiscount:
                    _discountType = DiscountType.PercentagePerDividerWithDivider;
                    _quantityDivider = percentagePerDividerWithDividerDiscount.QuantityDivider;
                    _fixedAmount = Money.Zero;
                    _percentage = percentagePerDividerWithDividerDiscount.Percentage;
                    break;
            }
        }
    }
}