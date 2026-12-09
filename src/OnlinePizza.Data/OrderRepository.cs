using System;
using System.Collections.Generic;
using System.Linq;
using MySql.Data.MySqlClient;

namespace OnlinePizza.Data
{
    /// <summary>Orders: placement with Order ID (US-09..US-11), tracking (US-12), admin management (US-16) and sales report (US-17).</summary>
    public class OrderRepository
    {
        private const string OrderSelect = @"SELECT o.*, cu.full_name AS customer_name, pay.method AS payment_method, pay.status AS payment_status,
                                                    (SELECT COALESCE(SUM(oi.quantity),0) FROM order_items oi WHERE oi.order_id = o.order_id) AS item_count
                                             FROM orders o
                                             JOIN customers cu ON cu.customer_id = o.customer_id
                                             LEFT JOIN payments pay ON pay.order_id = o.order_id ";

        /// <summary>
        /// Places an order in one transaction. Prices are re-read from the database (the session cart is never trusted),
        /// so a pizza or topping that became unavailable stops the order with a clear message.
        /// Returns the new Order ID.
        /// </summary>
        public int PlaceOrder(int customerId, DeliveryInfo delivery, IList<CartItem> items, string paymentMethod, decimal deliveryFee)
        {
            if (items == null || items.Count == 0) throw new OrderException("Your cart is empty.");
            if (!PaymentMethods.All.Contains(paymentMethod)) throw new OrderException("Please choose a valid payment method.");
            if (deliveryFee < 0) deliveryFee = 0;

            using (var c = Db.Open())
            using (var tx = c.BeginTransaction())
            {
                // 1. Re-price every line from the database
                var lines = new List<PricedLine>();
                foreach (var item in items)
                {
                    if (!PriceCalculator.IsValidQuantity(item.Quantity))
                        throw new OrderException("Quantity for " + item.PizzaName + " must be between 1 and 20.");

                    string name; decimal basePrice;
                    using (var r = Db.Command(c, tx, "SELECT name, price FROM pizzas WHERE pizza_id=@id AND is_active=1", "@id", item.PizzaId).ExecuteReader())
                    {
                        if (!r.Read()) throw new OrderException(item.PizzaName + " is no longer available. Please remove it from your cart.");
                        name = Db.Str(r, "name");
                        basePrice = Db.Dec(r, "price");
                    }

                    var toppings = new List<Topping>();
                    foreach (var t in item.Toppings)
                    {
                        const string tsql = @"SELECT t.topping_id, t.name, t.price FROM toppings t
                                              JOIN pizza_toppings pt ON pt.topping_id = t.topping_id
                                              WHERE t.topping_id=@t AND pt.pizza_id=@p AND t.is_active=1";
                        using (var r = Db.Command(c, tx, tsql, "@t", t.ToppingId, "@p", item.PizzaId).ExecuteReader())
                        {
                            if (!r.Read()) throw new OrderException("Topping " + t.Name + " is no longer available for " + name + ".");
                            toppings.Add(new Topping { ToppingId = Db.Int(r, "topping_id"), Name = Db.Str(r, "name"), Price = Db.Dec(r, "price") });
                        }
                    }

                    var unit = PriceCalculator.UnitPrice(basePrice, toppings.Select(x => x.Price));
                    lines.Add(new PricedLine
                    {
                        PizzaId = item.PizzaId, Name = name, BasePrice = basePrice, Toppings = toppings,
                        Quantity = item.Quantity, LineTotal = PriceCalculator.LineTotal(unit, item.Quantity)
                    });
                }

                var subtotal = lines.Sum(l => l.LineTotal);
                var total = subtotal + deliveryFee;

                // 2. Order header
                const string osql = @"INSERT INTO orders (customer_id, recipient_name, phone, address, note, subtotal, delivery_fee, total, status)
                                      VALUES (@c, @n, @p, @a, @note, @s, @f, @t, @st); SELECT LAST_INSERT_ID();";
                var orderId = Convert.ToInt32(Db.Command(c, tx, osql, "@c", customerId, "@n", delivery.RecipientName.Trim(),
                    "@p", delivery.Phone.Trim(), "@a", delivery.Address.Trim(), "@note", string.IsNullOrWhiteSpace(delivery.Note) ? null : delivery.Note.Trim(),
                    "@s", subtotal, "@f", deliveryFee, "@t", total, "@st", OrderStatus.Pending).ExecuteScalar());

                // 3. Lines and their toppings
                foreach (var l in lines)
                {
                    const string isql = @"INSERT INTO order_items (order_id, pizza_id, pizza_name, base_price, toppings_price, quantity, line_total)
                                          VALUES (@o, @p, @n, @b, @tp, @q, @lt); SELECT LAST_INSERT_ID();";
                    var itemId = Convert.ToInt32(Db.Command(c, tx, isql, "@o", orderId, "@p", l.PizzaId, "@n", l.Name, "@b", l.BasePrice,
                        "@tp", l.Toppings.Sum(t => t.Price), "@q", l.Quantity, "@lt", l.LineTotal).ExecuteScalar());
                    foreach (var t in l.Toppings)
                        Db.Command(c, tx, "INSERT INTO order_item_toppings (order_item_id, topping_id, topping_name, price) VALUES (@i, @t, @n, @p)",
                            "@i", itemId, "@t", t.ToppingId, "@n", t.Name, "@p", t.Price).ExecuteNonQuery();
                }

                // 4. Payment record (online payment is simulated – no real gateway)
                var payStatus = paymentMethod == PaymentMethods.Cod ? "Unpaid (COD)" : "Paid (simulated)";
                Db.Command(c, tx, "INSERT INTO payments (order_id, method, status, amount) VALUES (@o, @m, @s, @a)",
                    "@o", orderId, "@m", paymentMethod, "@s", payStatus, "@a", total).ExecuteNonQuery();

                tx.Commit();
                return orderId;
            }
        }

        public Order GetOrder(int orderId)
        {
            using (var c = Db.Open())
                return ReadOrders(Db.Command(c, OrderSelect + "WHERE o.order_id=@id", "@id", orderId)).FirstOrDefault();
        }

        /// <summary>Returns the order only if it belongs to this customer (customers cannot see other customers' orders).</summary>
        public Order GetOrderForCustomer(int orderId, int customerId)
        {
            using (var c = Db.Open())
                return ReadOrders(Db.Command(c, OrderSelect + "WHERE o.order_id=@id AND o.customer_id=@c", "@id", orderId, "@c", customerId)).FirstOrDefault();
        }

        public List<Order> GetOrdersForCustomer(int customerId)
        {
            using (var c = Db.Open())
                return ReadOrders(Db.Command(c, OrderSelect + "WHERE o.customer_id=@c ORDER BY o.created_at DESC", "@c", customerId));
        }

        /// <summary>All orders newest first; status = null or "" for all.</summary>
        public List<Order> GetAllOrders(string status)
        {
            var sql = OrderSelect + (string.IsNullOrEmpty(status) ? "" : "WHERE o.status=@s ") + "ORDER BY o.created_at DESC";
            using (var c = Db.Open())
                return ReadOrders(Db.Command(c, sql, "@s", status));
        }

        public List<OrderItem> GetItems(int orderId)
        {
            const string sql = @"SELECT oi.*, (SELECT GROUP_CONCAT(oit.topping_name ORDER BY oit.topping_name SEPARATOR ', ')
                                               FROM order_item_toppings oit WHERE oit.order_item_id = oi.order_item_id) AS toppings_text
                                 FROM order_items oi WHERE oi.order_id=@id ORDER BY oi.order_item_id";
            var list = new List<OrderItem>();
            using (var c = Db.Open())
            using (var r = Db.Command(c, sql, "@id", orderId).ExecuteReader())
                while (r.Read())
                    list.Add(new OrderItem
                    {
                        OrderItemId = Db.Int(r, "order_item_id"),
                        PizzaId = Db.Int(r, "pizza_id"),
                        PizzaName = Db.Str(r, "pizza_name"),
                        BasePrice = Db.Dec(r, "base_price"),
                        ToppingsPrice = Db.Dec(r, "toppings_price"),
                        Quantity = Db.Int(r, "quantity"),
                        LineTotal = Db.Dec(r, "line_total"),
                        ToppingsText = Db.Str(r, "toppings_text") ?? "No extra toppings"
                    });
            return list;
        }

        /// <summary>Admin updates status and delivery details (US-16). Payment status follows Delivered/Cancelled for COD.</summary>
        public void UpdateOrder(int orderId, string status, DeliveryInfo delivery)
        {
            if (!OrderStatus.IsValid(status)) throw new OrderException("Invalid order status.");
            using (var c = Db.Open())
            using (var tx = c.BeginTransaction())
            {
                var current = Db.Command(c, tx, "SELECT status FROM orders WHERE order_id=@id FOR UPDATE", "@id", orderId).ExecuteScalar() as string;
                if (current == null) throw new OrderException("Order not found.");
                if (!OrderStatus.CanChange(current, status))
                    throw new OrderException("Cannot change order status from \"" + current + "\" to \"" + status + "\".");

                const string sql = @"UPDATE orders SET status=@s, recipient_name=@n, phone=@p, address=@a, note=@note, updated_at=NOW()
                                     WHERE order_id=@id";
                Db.Command(c, tx, sql, "@s", status, "@n", delivery.RecipientName.Trim(), "@p", delivery.Phone.Trim(),
                    "@a", delivery.Address.Trim(), "@note", string.IsNullOrWhiteSpace(delivery.Note) ? null : delivery.Note.Trim(), "@id", orderId).ExecuteNonQuery();

                if (status == OrderStatus.Delivered)
                    Db.Command(c, tx, "UPDATE payments SET status='Paid (COD collected)' WHERE order_id=@id AND method='COD'", "@id", orderId).ExecuteNonQuery();
                else if (status == OrderStatus.Cancelled)
                    Db.Command(c, tx, "UPDATE payments SET status='Cancelled' WHERE order_id=@id", "@id", orderId).ExecuteNonQuery();
                tx.Commit();
            }
        }

        /// <summary>Sales between two dates, both inclusive; cancelled orders are excluded (US-17).</summary>
        public SalesReport GetSales(DateTime from, DateTime to)
        {
            if (from.Date > to.Date) throw new OrderException("'From' date must be on or before 'To' date.");
            var report = new SalesReport { From = from.Date, To = to.Date };
            using (var c = Db.Open())
            {
                report.Orders = ReadOrders(Db.Command(c,
                    OrderSelect + "WHERE o.status <> @cancel AND o.created_at >= @f AND o.created_at < @t ORDER BY o.created_at",
                    "@cancel", OrderStatus.Cancelled, "@f", from.Date, "@t", to.Date.AddDays(1)));
                report.PizzaCount = report.Orders.Sum(o => o.ItemCount);
            }
            return report;
        }

        public DashboardStats GetDashboard()
        {
            using (var c = Db.Open())
            {
                Func<string, object> scalar = sql => Db.Command(c, sql, "@today", DateTime.Today, "@tomorrow", DateTime.Today.AddDays(1), "@cancel", OrderStatus.Cancelled, "@pending", OrderStatus.Pending).ExecuteScalar();
                return new DashboardStats
                {
                    OrdersToday = Convert.ToInt32(scalar("SELECT COUNT(*) FROM orders WHERE created_at >= @today AND created_at < @tomorrow")),
                    RevenueToday = Convert.ToDecimal(scalar("SELECT COALESCE(SUM(total),0) FROM orders WHERE created_at >= @today AND created_at < @tomorrow AND status <> @cancel")),
                    PendingOrders = Convert.ToInt32(scalar("SELECT COUNT(*) FROM orders WHERE status = @pending")),
                    ActivePizzas = Convert.ToInt32(scalar("SELECT COUNT(*) FROM pizzas WHERE is_active = 1")),
                    Customers = Convert.ToInt32(scalar("SELECT COUNT(*) FROM customers")),
                    FeedbackCount = Convert.ToInt32(scalar("SELECT COUNT(*) FROM feedback"))
                };
            }
        }

        private static List<Order> ReadOrders(MySqlCommand cmd)
        {
            var list = new List<Order>();
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    list.Add(new Order
                    {
                        OrderId = Db.Int(r, "order_id"),
                        CustomerId = Db.Int(r, "customer_id"),
                        CustomerName = Db.Str(r, "customer_name"),
                        RecipientName = Db.Str(r, "recipient_name"),
                        Phone = Db.Str(r, "phone"),
                        Address = Db.Str(r, "address"),
                        Note = Db.Str(r, "note"),
                        Subtotal = Db.Dec(r, "subtotal"),
                        DeliveryFee = Db.Dec(r, "delivery_fee"),
                        Total = Db.Dec(r, "total"),
                        Status = Db.Str(r, "status"),
                        PaymentMethod = Db.Str(r, "payment_method"),
                        PaymentStatus = Db.Str(r, "payment_status"),
                        CreatedAt = Db.Date(r, "created_at"),
                        UpdatedAt = Db.Date(r, "updated_at"),
                        ItemCount = Db.Int(r, "item_count")
                    });
            return list;
        }

        private class PricedLine
        {
            public int PizzaId { get; set; }
            public string Name { get; set; }
            public decimal BasePrice { get; set; }
            public List<Topping> Toppings { get; set; }
            public int Quantity { get; set; }
            public decimal LineTotal { get; set; }
        }
    }

    /// <summary>A business-rule error whose message can be shown to the user.</summary>
    public class OrderException : Exception
    {
        public OrderException(string message) : base(message) { }
    }

    /// <summary>Customer feedback (US-18) and admin feedback view (US-19).</summary>
    public class FeedbackRepository
    {
        public void Add(int customerId, string subject, string message)
        {
            using (var c = Db.Open())
                Db.Command(c, "INSERT INTO feedback (customer_id, subject, message) VALUES (@c, @s, @m)",
                    "@c", customerId, "@s", string.IsNullOrWhiteSpace(subject) ? null : subject.Trim(), "@m", message.Trim()).ExecuteNonQuery();
        }

        public List<Feedback> GetAll()
        {
            const string sql = @"SELECT f.*, cu.full_name AS customer_name FROM feedback f
                                 JOIN customers cu ON cu.customer_id = f.customer_id ORDER BY f.created_at DESC";
            var list = new List<Feedback>();
            using (var c = Db.Open())
            using (var r = Db.Command(c, sql).ExecuteReader())
                while (r.Read())
                    list.Add(new Feedback
                    {
                        FeedbackId = Db.Int(r, "feedback_id"),
                        CustomerId = Db.Int(r, "customer_id"),
                        CustomerName = Db.Str(r, "customer_name"),
                        Subject = Db.Str(r, "subject"),
                        Message = Db.Str(r, "message"),
                        CreatedAt = Db.Date(r, "created_at")
                    });
            return list;
        }
    }
}
