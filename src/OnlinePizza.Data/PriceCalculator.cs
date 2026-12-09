using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlinePizza.Data
{
    /// <summary>Price rules from US-06: line total = (base price + sum of extra toppings) x quantity.</summary>
    public static class PriceCalculator
    {
        public const int MinQuantity = 1;
        public const int MaxQuantity = 20;

        public static decimal UnitPrice(decimal basePrice, IEnumerable<decimal> toppingPrices)
        {
            if (basePrice < 0) throw new ArgumentOutOfRangeException(nameof(basePrice));
            return basePrice + (toppingPrices ?? Enumerable.Empty<decimal>()).Sum();
        }

        public static decimal LineTotal(decimal unitPrice, int quantity)
        {
            if (!IsValidQuantity(quantity)) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be between 1 and 20.");
            return unitPrice * quantity;
        }

        public static bool IsValidQuantity(int quantity) => quantity >= MinQuantity && quantity <= MaxQuantity;
    }
}
