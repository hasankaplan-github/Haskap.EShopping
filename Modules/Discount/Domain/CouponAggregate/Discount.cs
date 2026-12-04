using Haskap.DddBase.Domain;
using Haskap.DddBase.Domain.Common;

namespace Modules.Discount.Domain.CouponAggregate;

public abstract class Discount : ValueObject
{
    public abstract Money Calculate(Money minPrice, int totalQuantity, Money totalPrice);
}
