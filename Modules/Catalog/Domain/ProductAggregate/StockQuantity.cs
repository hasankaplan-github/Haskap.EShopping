using Ardalis.GuardClauses;
using Haskap.DddBase.Domain;

namespace Modules.Catalog.Domain.ProductAggregate;

public class StockQuantity : ValueObject
{
    public int Value { get; private set; }

    public static StockQuantity Zero => new(0);

    private StockQuantity()
    {}

    public StockQuantity(int value)
    {
        Guard.Against.Negative(value, nameof(value), "Stock quantity cannot be negative.");

        Value = value;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public bool IsAvailable(int requestedQuantity)
    {
        Guard.Against.Negative(requestedQuantity, nameof(requestedQuantity), "Requested quantity cannot be negative.");
        return Value >= requestedQuantity;
    }

    public StockQuantity Add(int quantityToAdd)
    {
        Guard.Against.Negative(quantityToAdd, nameof(quantityToAdd), "Quantity to add cannot be negative.");
        return new StockQuantity(Value + quantityToAdd);
    }

    public StockQuantity Subtract(int quantityToSubtract)
    {
        Guard.Against.Negative(quantityToSubtract, nameof(quantityToSubtract), "Quantity to subtract cannot be negative.");
        Guard.Against.Negative(Value - quantityToSubtract, nameof(quantityToSubtract), "Resulting stock quantity cannot be negative.");
        return new StockQuantity(Value - quantityToSubtract);
    }
}
