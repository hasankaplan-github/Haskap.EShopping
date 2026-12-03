using Ardalis.GuardClauses;
using Haskap.DddBase.Domain;
using Haskap.DddBase.Domain.Common;

namespace Modules.Discount.Domain.CouponAggregate;

public class Discount : ValueObject
{
    public bool IsFreeShippingDiscount { get; private set; }
    public int? QuantityDivider { get; private set; } = null;
    public Money FixedPrice{ get; private set; } = Money.Zero;
    public Money FixedDiscountAmount { get; private set; } = Money.Zero;
    public decimal? PercentageDiscountValue { get; private set; } = null;
    public Money FixedPricePerDivider { get; private set; } = Money.Zero;

    private Discount()
    {}

    public static Discount CreateFreeShippingDiscount()
    {
        return new Discount
        {
            IsFreeShippingDiscount = true
        };
    }

    public static Discount CreateFixedPriceDividerDiscount(int quantityDivider, Money fixedPrice)
    {
        Guard.Against.NegativeOrZero(quantityDivider, nameof(quantityDivider));

        return new Discount
        {
            QuantityDivider = quantityDivider,
            FixedPrice = fixedPrice
        };
    }

    public static Discount CreateFixedDiscountAmountDividerDiscount(int quantityDivider, Money fixedDiscountAmount)
    {
        Guard.Against.NegativeOrZero(quantityDivider, nameof(quantityDivider));

        return new Discount
        {
            QuantityDivider = quantityDivider,
            FixedDiscountAmount = fixedDiscountAmount
        };
    }

    public static Discount CreatePercentageDiscountDividerDiscount(int quantityDivider, decimal percentageDiscountValue)
    {
        Guard.Against.NegativeOrZero(quantityDivider, nameof(quantityDivider));
        Guard.Against.OutOfRange(percentageDiscountValue, nameof(percentageDiscountValue), 0, 100);

        return new Discount
        {
            QuantityDivider = quantityDivider,
            PercentageDiscountValue = percentageDiscountValue
        };
    }

    public static Discount CreateFixedDiscountAmountDiscount(Money fixedDiscountAmount)
    {
        return new Discount
        {
            FixedDiscountAmount = fixedDiscountAmount
        };
    }

    public static Discount CreatePercentageDiscount(decimal percentageDiscountValue)
    {
        Guard.Against.OutOfRange(percentageDiscountValue, nameof(percentageDiscountValue), 0, 100);

        return new Discount
        {
            PercentageDiscountValue = percentageDiscountValue
        };
    }

    public static Discount CreateFixedPricePerDividerDividerDiscount(int quantityDivider, Money fixedPricePerDivider)
    {
        Guard.Against.NegativeOrZero(quantityDivider, nameof(quantityDivider));

        return new()
        {
            QuantityDivider = quantityDivider,
            FixedPricePerDivider = fixedPricePerDivider
        };
    }

    public Money GetDiscountAmount(Money minPrice, int totalQuantity)
    {
        if (IsFreeShippingDiscount)
        {
            return Money.Zero;
        }

        var discountAmount = Money.Zero;

        if (QuantityDivider.HasValue)
        {
            var discountedCount = (int)Math.Floor((decimal)totalQuantity / QuantityDivider.Value);

            if (FixedPrice != Money.Zero)
            {
                // 1 tanesi 5 TL, 3 tanesi 10 TL indirimleri için, 3 tanesi için indirim miktarı = (3 * 5TL) - (1 * 10TL) = 5 TL 
                discountAmount = (totalQuantity * minPrice) - (discountedCount * FixedPrice);
            }
            else if (FixedDiscountAmount != Money.Zero)
            {
                // 1 tanesi 5 TL, 3 tane alırsan 1 TL indirim, 3 tanesi için indirim miktarı = 1 * 1TL = 1 TL
                discountAmount = discountedCount * FixedDiscountAmount;
            }
            else if (FixedPricePerDivider != Money.Zero)
            {
                // 1 tanesi 5 TL, 2. si 1 TL indirimleri için, 2 tanesi için indirim miktarı = 1 * (5TL - 1) = 4 TL
                discountAmount = discountedCount * (minPrice - FixedPricePerDivider);
            }
            else
            {
                // 1 tanesi 5 TL, 2. si %10 indirimleri için, 2 tanesi için indirim miktarı = 1 * (5TL * %10) = 0.5 TL
                discountAmount = discountedCount * ((minPrice * PercentageDiscountValue!.Value) / 100);
            }
        }
        else
        {
            if (FixedDiscountAmount != Money.Zero)
            {
                // 1 tanesi 5 TL, 1 tanesi (kaç tane alırsan al) için 1 TL indirim, indirim miktarı = 1 TL
                discountAmount = FixedDiscountAmount;
            }
            else
            {
                // 1 tanesi 5 TL, 1 tanesi (kaç tane alırsan al) için %10 indirim, indirim miktarı = 5TL * %10 = 0.5 TL
                discountAmount = (minPrice * PercentageDiscountValue!.Value) / 100;
            }
        }

        return discountAmount;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return QuantityDivider ?? 0;
        yield return FixedPrice;
        yield return FixedDiscountAmount;
        yield return PercentageDiscountValue ?? 0;
        yield return FixedPricePerDivider;
    }
}
