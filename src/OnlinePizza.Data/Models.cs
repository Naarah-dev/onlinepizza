using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlinePizza.Data
{
    public static class OrderStatus
    {
        public const string Pending = "Pending";
        public const string Confirmed = "Confirmed";
        public const string Preparing = "Preparing";
        public const string OutForDelivery = "Out for delivery";
        public const string Delivered = "Delivered";
        public const string Cancelled = "Cancelled";

        /// <summary>Normal progression shown on the tracking page.</summary>
        public static readonly string[] Flow = { Pending, Confirmed, Preparing, OutForDelivery, Delivered };
        public static readonly string[] All = { Pending, Confirmed, Preparing, OutForDelivery, Delivered, Cancelled };

        public static bool IsValid(string status) => All.Contains(status);

        /// <summary>Delivered and Cancelled are final states.</summary>
        public static bool IsFinal(string status) => status == Delivered || status == Cancelled;

        /// <summary>
        /// Allowed status changes (fix for review finding RF-01 / defect DEF-01): keep the same status (edit delivery details only),
        /// move forward in the flow (skipping steps is allowed), or cancel an order that is not final. Final orders cannot change.
        /// </summary>
        public static bool CanChange(string current, string next)
        {
            if (!IsValid(next)) return false;
            if (current == next) return true;
            if (IsFinal(current)) return false;
            if (next == Cancelled) return true;
            return Array.IndexOf(Flow, next) > Array.IndexOf(Flow, current);
        }
    }

    public static class PaymentMethods
    {
        public const string Cod = "COD";
        public const string EWallet = "EWALLET";
        public const string Card = "CARD";
        public const string Bank = "BANK";
        public static readonly string[] All = { Cod, EWallet, Card, Bank };

        public static string Display(string method)
        {
            switch (method)
            {
                case Cod: return "Cash on delivery";
                case EWallet: return "E-wallet (simulated)";
                case Card: return "Card (simulated)";
                case Bank: return "Bank transfer (simulated)";
                default: return method;
            }
        }
    }

    public class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Admin
    {
        public int AdminId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
    }

    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
    }

    public class Pizza
    {
        public int PizzaId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Ingredients { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }
        public bool IsActive { get; set; }
    }

    [Serializable]
    public class Topping
    {
        public int ToppingId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>A line in the shopping cart (kept in Session). Prices are re-checked against the database when the order is placed.</summary>
    [Serializable]
    public class CartItem
    {
        public CartItem() { Toppings = new List<Topping>(); }

        public int PizzaId { get; set; }
        public string PizzaName { get; set; }
        public string ImagePath { get; set; }
        public decimal BasePrice { get; set; }
        public int Quantity { get; set; }
        public List<Topping> Toppings { get; set; }

        public decimal ToppingsPrice => Toppings.Sum(t => t.Price);
        public decimal UnitPrice => PriceCalculator.UnitPrice(BasePrice, Toppings.Select(t => t.Price));
        public decimal LineTotal => PriceCalculator.LineTotal(UnitPrice, Quantity);
        public string ToppingsText => Toppings.Count == 0 ? "No extra toppings" : string.Join(", ", Toppings.Select(t => t.Name));

        /// <summary>Same pizza with the same toppings = same cart line.</summary>
        public string Key => PizzaId + ":" + string.Join(",", Toppings.Select(t => t.ToppingId).OrderBy(i => i));
    }

    public class DeliveryInfo
    {
        public string RecipientName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Note { get; set; }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string RecipientName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Note { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int ItemCount { get; set; }

        public string OrderCode => FormatCode(OrderId);
        public string PaymentMethodText => PaymentMethods.Display(PaymentMethod);

        public static string FormatCode(int orderId) => "#" + orderId.ToString("000000");
    }

    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int PizzaId { get; set; }
        public string PizzaName { get; set; }
        public decimal BasePrice { get; set; }
        public decimal ToppingsPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }
        public string ToppingsText { get; set; }
        public decimal UnitPrice => BasePrice + ToppingsPrice;
    }

    public class Feedback
    {
        public int FeedbackId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SalesReport
    {
        public SalesReport() { Orders = new List<Order>(); }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public List<Order> Orders { get; set; }
        public int OrderCount => Orders.Count;
        public int PizzaCount { get; set; }
        public decimal Revenue => Orders.Sum(o => o.Total);
        public decimal AverageOrderValue => Orders.Count == 0 ? 0 : Math.Round(Revenue / Orders.Count, 0);
    }

    public class DashboardStats
    {
        public int OrdersToday { get; set; }
        public int PendingOrders { get; set; }
        public decimal RevenueToday { get; set; }
        public int ActivePizzas { get; set; }
        public int Customers { get; set; }
        public int FeedbackCount { get; set; }
    }
}
