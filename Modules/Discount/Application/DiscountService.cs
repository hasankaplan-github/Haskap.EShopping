using Ardalis.GuardClauses;
using Haskap.DddBase.Application;
using Haskap.DddBase.Application.Mappings;
using Haskap.DddBase.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Modules.Basket.Application.Dtos;
using Modules.Catalog.Application.Dtos;
using Modules.Discount.Application.Contracts;
using Modules.Discount.Application.Dtos;
using Modules.Discount.Domain;
using Modules.Discount.Domain.CouponAggregate;
using Modules.Discount.Domain.CouponAggregate.Specifications;

namespace Modules.Discount.Application;

public class DiscountService : UseCaseService, IDiscountService
{
    private readonly IDiscountDbContext _discountDbContext;
    private readonly TimeProvider _timeProvider;

    public DiscountService(
        IDiscountDbContext discountDbContext,
        TimeProvider timeProvider)
    {
        _discountDbContext = discountDbContext;
        _timeProvider = timeProvider;
    }

    private async Task ApplyRegularCouponsAsync(BasketOutputDto basketOutput, CancellationToken cancellationToken = default)
    {
        var allCategoryIds = basketOutput.Items.SelectMany(x => x.CategoryIds).Distinct().ToList();
        var allProductVariantIds = basketOutput.Items.Select(x => (x.ProductId, x.VariantId)).ToList();
        var basketTotalAmount = new Money(basketOutput.Total.Value);

        var possibleRegularCoupons = await _discountDbContext.Coupon
            .AsNoTracking()
            .Include(x => x.Categories)
            .Include(x => x.SelectedProductVariants)
            //.Where(x => x.IsValid(allCategoryIds, allProductVariantIds, basketTotalAmount))
            .Where(new ValidRegularCouponsForBasketSpecification(allCategoryIds, allProductVariantIds, basketTotalAmount, _timeProvider))
            .ToListAsync(cancellationToken);

        List<(List<ItemForBasketOutputDto> BasketItems, Coupon PossibleRegularCoupon, Money PossibleDiscountAmount)> discountElements = [];
        foreach (var possibleRegularCoupon in possibleRegularCoupons)
        {
            var basketItems = basketOutput.Items
                .Where(x => possibleRegularCoupon.IsValid(x.CategoryIds, [(x.ProductId, x.VariantId)], basketTotalAmount, _timeProvider))
                .ToList();

            var minPrice = new Money(basketItems.Min(x => x.Price.Value));
            var totalQuantity = basketItems.Sum(x => x.Quantity);
            var totalPrice = new Money(basketItems.Sum(x => x.Total.Value));
            var possibleDiscountAmount = possibleRegularCoupon.Discount.Calculate(minPrice, totalQuantity, totalPrice);

            if (possibleDiscountAmount == Money.Zero && possibleRegularCoupon.Discount is not FreeShippingDiscount)
            {
                continue;
            }

            discountElements.Add((basketItems, possibleRegularCoupon, possibleDiscountAmount));
        }

        foreach (var discountElement in discountElements.OrderByDescending(x => x.PossibleDiscountAmount.Value))
        {
            if (discountElement.PossibleRegularCoupon.Discount is FreeShippingDiscount)
            {
                basketOutput.HasFreeShippingCoupon = true;
                continue;
            }

            var totalValueWithDiscount = discountElement.BasketItems.Sum(x => x.TotalWithDiscount.Value);
            var couponIsApplied = true;
            if (totalValueWithDiscount == 0 ||
                basketOutput.RemovedRegularCouponIds.Contains(discountElement.PossibleRegularCoupon.Id))
            {
                couponIsApplied = false;
            }

            var couponForBasket = new CouponForBasketOutputDto()
            {
                Id = discountElement.PossibleRegularCoupon.Id,
                Description = discountElement.PossibleRegularCoupon.Description,
                DiscountAmount = discountElement.PossibleDiscountAmount.ToMoneyOutputDto(),
                IsApplied = couponIsApplied,
                IsSpecialCoupon = false
            };
            basketOutput.AllPossibleCoupons.Add(couponForBasket);

            if (!couponIsApplied)
            {
                continue;
            }


            var discountAmountValuePerBasketItem = discountElement.PossibleDiscountAmount.Value / discountElement.BasketItems.Count;

            foreach (var basketItem in discountElement.BasketItems)
            {
                var totalValueWithDiscountPerBasketItem = basketItem.TotalWithDiscount.Value - discountAmountValuePerBasketItem;
                if (totalValueWithDiscountPerBasketItem < 0)
                {
                    totalValueWithDiscountPerBasketItem = 0;
                }
                basketItem.TotalWithDiscount = new Money(totalValueWithDiscountPerBasketItem).ToMoneyOutputDto();
            }
        }
    }

    private async Task ApplySpecialCouponsAsync(BasketOutputDto basketOutput, CancellationToken cancellationToken = default)
    {
        var basketTotalAmount = new Money(basketOutput.Total.Value);

        var possibleSpecialCoupons = await _discountDbContext.Coupon
            .AsNoTracking()
            .Include(x => x.Categories)
            .Include(x => x.SelectedProductVariants)
            .Where(x => basketOutput.AppliedSpecialCouponIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        List<(List<ItemForBasketOutputDto> BasketItems, Coupon PossibleSpecialCoupon, Money PossibleDiscountAmount)> discountElements = [];
        foreach (var possibleSpecialCoupon in possibleSpecialCoupons)
        {
            var basketItems = basketOutput.Items
                .Where(x => possibleSpecialCoupon.IsValid(x.CategoryIds, [(x.ProductId, x.VariantId)], basketTotalAmount, _timeProvider))
                .ToList();

            if (basketItems.Count == 0)
            {
                continue;
            }

            var minPrice = new Money(basketItems.Min(x => x.Price.Value));
            var totalQuantity = basketItems.Sum(x => x.Quantity);
            var totalPrice = new Money(basketItems.Sum(x => x.Total.Value));
            var possibleDiscountAmount = possibleSpecialCoupon.Discount.Calculate(minPrice, totalQuantity, totalPrice);

            if (possibleDiscountAmount == Money.Zero && possibleSpecialCoupon.Discount is not FreeShippingDiscount)
            {
                continue;
            }

            discountElements.Add((basketItems, possibleSpecialCoupon, possibleDiscountAmount));
        }

        foreach (var discountElement in discountElements.OrderByDescending(x => x.PossibleDiscountAmount.Value))
        {
            if (discountElement.PossibleSpecialCoupon.Discount is FreeShippingDiscount)
            {
                basketOutput.HasFreeShippingCoupon = true;
                continue;
            }

            var totalValueWithDiscount = discountElement.BasketItems.Sum(x => x.TotalWithDiscount.Value);
            if (totalValueWithDiscount == 0)
            {
                continue;
            }

            var couponForBasket = new CouponForBasketOutputDto()
            {
                Id = discountElement.PossibleSpecialCoupon.Id,
                Description = $"({discountElement.PossibleSpecialCoupon.Code}) - {discountElement.PossibleSpecialCoupon.Description}",
                DiscountAmount = discountElement.PossibleDiscountAmount.ToMoneyOutputDto(),
                IsApplied = true,
                IsSpecialCoupon = true,
                Code = discountElement.PossibleSpecialCoupon.Code
            };
            basketOutput.AllPossibleCoupons.Add(couponForBasket);

            var discountAmountValuePerBasketItem = discountElement.PossibleDiscountAmount.Value / discountElement.BasketItems.Count;

            foreach (var basketItem in discountElement.BasketItems)
            {
                var totalValueWithDiscountPerBasketItem = basketItem.TotalWithDiscount.Value - discountAmountValuePerBasketItem;
                if (totalValueWithDiscountPerBasketItem < 0)
                {
                    totalValueWithDiscountPerBasketItem = 0;
                }
                basketItem.TotalWithDiscount = new Money(totalValueWithDiscountPerBasketItem).ToMoneyOutputDto();
            }
        }
    }

    public async Task ApplyCouponsAsync(BasketOutputDto basketOutput, CancellationToken cancellationToken = default)
    {
        await ApplyRegularCouponsAsync(basketOutput, cancellationToken);
        await ApplySpecialCouponsAsync(basketOutput, cancellationToken);
    }

    public async Task<Guid> GetSpecialCouponIdByCodeAsync(string couponCode, CancellationToken cancellationToken = default)
    {
        Guard.Against.NullOrWhiteSpace(couponCode);

        var utcNow = _timeProvider.GetUtcNow();

        var specialCouponId = await _discountDbContext.Coupon
            .Where(x =>
                x.Code == couponCode &&
                x.UsageCount.Value < x.UsageCount.Limit &&
                utcNow >= x.DateRange.UtcStartDateTime && utcNow <= x.DateRange.UtcEndDateTime)
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        Guard.Against.NullOrEmpty(specialCouponId, nameof(couponCode), "Kupon kodu geçersiz!");

        return specialCouponId;
    }
}
