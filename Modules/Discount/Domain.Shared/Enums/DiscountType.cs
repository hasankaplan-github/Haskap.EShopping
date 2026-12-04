namespace Modules.Discount.Domain.Shared.Enums;

public enum DiscountType
{
    FreeShipping,
    
    FixedAmount,
    FixedAmountWithDivider,
    
    FixedPriceWithDivider,
    FixedPricePerDividerWithDivider,
    
    Percentage,
    PercentageWithDivider,
    PercentagePerDividerWithDivider
}
