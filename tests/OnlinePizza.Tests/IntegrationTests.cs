using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OnlinePizza.Data;

// White-box INTEGRATION tests: repositories against MySQL/MariaDB (XAMPP must be running).
// Every test starts from a fresh copy of the seed data in the separate database 'onlinepizza_test' (see App.config).
namespace OnlinePizza.Tests
{
    public abstract class DbTestBase
    {
        [TestInitialize]
        public void ResetDatabase() { TestDb.Reset(); }

        protected static DeliveryInfo Delivery(string note = "")
        {
            return new DeliveryInfo { RecipientName = "Test User", Phone = "0905000111", Address = "1 Le Loi, Da Nang", Note = note };
        }

        protected static CartItem Pizza(int id, string name, decimal price, int qty, params Topping[] toppings)
        {
            var item = new CartItem { PizzaId = id, PizzaName = name, BasePrice = price, Quantity = qty };
            item.Toppings.AddRange(toppings);
            return item;
        }

        protected static readonly Topping Bacon = new Topping { ToppingId = 9, Name = "Bacon", Price = 25000m };
        protected static readonly Topping ExtraCheese = new Topping { ToppingId = 1, Name = "Extra cheese", Price = 20000m };

        protected static int[] Counts()
        {
            return new[] { TestDb.Count("SELECT COUNT(*) FROM orders"), TestDb.Count("SELECT COUNT(*) FROM order_items"), TestDb.Count("SELECT COUNT(*) FROM payments") };
        }
    }

    [TestClass]
    public class PlaceOrderTests : DbTestBase
    {
        private readonly OrderRepository repo = new OrderRepository();
        private const decimal Fee = 15000m;

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_01_NullItems_Throws()
        {
            var ex = Assert.ThrowsException<OrderException>(() => repo.PlaceOrder(1, Delivery(), null, PaymentMethods.Cod, Fee));
            Assert.AreEqual("Your cart is empty.", ex.Message);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_02_EmptyItems_Throws()
        {
            var ex = Assert.ThrowsException<OrderException>(() => repo.PlaceOrder(1, Delivery(), new List<CartItem>(), PaymentMethods.Cod, Fee));
            Assert.AreEqual("Your cart is empty.", ex.Message);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_03_InvalidPaymentMethod_Throws()
        {
            var items = new List<CartItem> { Pizza(5, "Pepperoni", 149000m, 1) };
            var ex = Assert.ThrowsException<OrderException>(() => repo.PlaceOrder(1, Delivery(), items, "BTC", Fee));
            Assert.AreEqual("Please choose a valid payment method.", ex.Message);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_04_Baseline_OneItem_Cod()
        {
            var id = repo.PlaceOrder(1, Delivery(), new List<CartItem> { Pizza(5, "Pepperoni", 149000m, 1) }, PaymentMethods.Cod, Fee);
            var o = repo.GetOrder(id);
            Assert.AreEqual(5, id);
            Assert.AreEqual(149000m, o.Subtotal);
            Assert.AreEqual(15000m, o.DeliveryFee);
            Assert.AreEqual(164000m, o.Total);
            Assert.AreEqual(OrderStatus.Pending, o.Status);
            Assert.IsNull(o.Note);
            Assert.AreEqual("COD", o.PaymentMethod);
            Assert.AreEqual("Unpaid (COD)", o.PaymentStatus);
            Assert.AreEqual(1, repo.GetItems(id).Count);
            Assert.AreEqual(164000m, Convert.ToDecimal(TestDb.Scalar("SELECT amount FROM payments WHERE order_id=@id", "@id", id)));
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_05_NegativeFee_BecomesZero()
        {
            var id = repo.PlaceOrder(1, Delivery(), new List<CartItem> { Pizza(5, "Pepperoni", 149000m, 1) }, PaymentMethods.Cod, -5000m);
            var o = repo.GetOrder(id);
            Assert.AreEqual(0m, o.DeliveryFee);
            Assert.AreEqual(149000m, o.Total);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_06_TwoItems_LoopMoreThanOnce()
        {
            var items = new List<CartItem> { Pizza(5, "Pepperoni", 149000m, 1), Pizza(1, "Margherita", 129000m, 2) };
            var id = repo.PlaceOrder(1, Delivery(), items, PaymentMethods.Cod, Fee);
            Assert.AreEqual(2, repo.GetItems(id).Count);
            Assert.AreEqual(407000m, repo.GetOrder(id).Subtotal);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_07_QuantityOutOfRange_ThrowsNoRows()
        {
            var before = Counts();
            var ex = Assert.ThrowsException<OrderException>(() => repo.PlaceOrder(1, Delivery(), new List<CartItem> { Pizza(5, "Pepperoni", 149000m, 21) }, PaymentMethods.Cod, Fee));
            StringAssert.Contains(ex.Message, "between 1 and 20");
            CollectionAssert.AreEqual(before, Counts());
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_08_InactivePizza_ThrowsNoRows()
        {
            TestDb.Exec("UPDATE pizzas SET is_active=0 WHERE pizza_id=8");
            var before = Counts();
            var ex = Assert.ThrowsException<OrderException>(() => repo.PlaceOrder(1, Delivery(), new List<CartItem> { Pizza(8, "Hawaiian", 149000m, 1) }, PaymentMethods.Cod, Fee));
            StringAssert.StartsWith(ex.Message, "Hawaiian is no longer available");
            CollectionAssert.AreEqual(before, Counts());
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_09_TwoToppings_ToppingLoop()
        {
            var id = repo.PlaceOrder(1, Delivery(), new List<CartItem> { Pizza(5, "Pepperoni", 149000m, 2, Bacon, ExtraCheese) }, PaymentMethods.Cod, Fee);
            var line = repo.GetItems(id).Single();
            Assert.AreEqual(388000m, line.LineTotal);
            Assert.AreEqual(45000m, line.ToppingsPrice);
            Assert.AreEqual(2, TestDb.Count("SELECT COUNT(*) FROM order_item_toppings WHERE order_item_id=@i", "@i", line.OrderItemId));
            Assert.AreEqual(403000m, repo.GetOrder(id).Total);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_10_TamperedCartPrice_UsesDatabasePrice()
        {
            var id = repo.PlaceOrder(1, Delivery(), new List<CartItem> { Pizza(5, "Pepperoni", 1000m, 1) }, PaymentMethods.Cod, Fee);
            Assert.AreEqual(149000m, repo.GetOrder(id).Subtotal);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_11_ToppingNotAllowedForPizza_Throws()
        {
            var ex = Assert.ThrowsException<OrderException>(() => repo.PlaceOrder(1, Delivery(), new List<CartItem> { Pizza(1, "Margherita", 129000m, 1, Bacon) }, PaymentMethods.Cod, Fee));
            Assert.AreEqual("Topping Bacon is no longer available for Margherita.", ex.Message);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_12_Note_StoredTrimmed()
        {
            var id = repo.PlaceOrder(1, Delivery("  Ring twice  "), new List<CartItem> { Pizza(5, "Pepperoni", 149000m, 1) }, PaymentMethods.Cod, Fee);
            Assert.AreEqual("Ring twice", repo.GetOrder(id).Note);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_13_OnlinePayment_PaidSimulated()
        {
            foreach (var m in new[] { PaymentMethods.EWallet, PaymentMethods.Card, PaymentMethods.Bank })
            {
                var id = repo.PlaceOrder(1, Delivery(), new List<CartItem> { Pizza(5, "Pepperoni", 149000m, 1) }, m, Fee);
                Assert.AreEqual("Paid (simulated)", repo.GetOrder(id).PaymentStatus, m);
            }
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_PO_14_FailureOnSecondItem_RollsBack()
        {
            TestDb.Exec("UPDATE pizzas SET is_active=0 WHERE pizza_id=8");
            var before = Counts();
            var items = new List<CartItem> { Pizza(5, "Pepperoni", 149000m, 1), Pizza(8, "Hawaiian", 149000m, 1) };
            Assert.ThrowsException<OrderException>(() => repo.PlaceOrder(1, Delivery(), items, PaymentMethods.Cod, Fee));
            CollectionAssert.AreEqual(before, Counts());
        }
    }

    [TestClass]
    public class UpdateOrderTests : DbTestBase
    {
        private readonly OrderRepository repo = new OrderRepository();

        [TestMethod, TestCategory("Integration")]
        public void WB_UO_01_InvalidStatus_Throws()
        {
            var ex = Assert.ThrowsException<OrderException>(() => repo.UpdateOrder(4, "Shipped", Delivery()));
            Assert.AreEqual("Invalid order status.", ex.Message);
            Assert.AreEqual(OrderStatus.Pending, repo.GetOrder(4).Status);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_UO_02_DeliveredCod_PaymentCollected()
        {
            repo.UpdateOrder(4, OrderStatus.Delivered, Delivery());
            var o = repo.GetOrder(4);
            Assert.AreEqual(OrderStatus.Delivered, o.Status);
            Assert.AreEqual("Paid (COD collected)", o.PaymentStatus);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_UO_03_DeliveredEWallet_PaymentUnchanged()
        {
            repo.UpdateOrder(2, OrderStatus.Delivered, Delivery());
            Assert.AreEqual("Paid (simulated)", repo.GetOrder(2).PaymentStatus);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_UO_04_Cancelled_PaymentCancelled()
        {
            repo.UpdateOrder(4, OrderStatus.Cancelled, Delivery());
            Assert.AreEqual("Cancelled", repo.GetOrder(4).PaymentStatus);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_UO_06_UnknownOrder_Throws()
        {
            var ex = Assert.ThrowsException<OrderException>(() => repo.UpdateOrder(999, OrderStatus.Confirmed, Delivery()));
            Assert.AreEqual("Order not found.", ex.Message);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_UO_07_FinalOrder_TransitionRejected()
        {
            var ex = Assert.ThrowsException<OrderException>(() => repo.UpdateOrder(1, OrderStatus.Pending, Delivery()));
            StringAssert.StartsWith(ex.Message, "Cannot change order status");
            Assert.AreEqual(OrderStatus.Delivered, repo.GetOrder(1).Status);
            Assert.ThrowsException<OrderException>(() => repo.UpdateOrder(3, OrderStatus.Delivered, Delivery()));
            Assert.AreEqual("Cancelled", repo.GetOrder(3).PaymentStatus);
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_UO_05_OtherStatus_BlankNote_Null()
        {
            repo.UpdateOrder(4, OrderStatus.Preparing, Delivery("   "));
            var o = repo.GetOrder(4);
            Assert.AreEqual(OrderStatus.Preparing, o.Status);
            Assert.IsNull(o.Note);
            Assert.AreEqual("Unpaid (COD)", o.PaymentStatus);
        }
    }

    [TestClass]
    public class SalesAndCatalogTests : DbTestBase
    {
        private readonly OrderRepository orders = new OrderRepository();

        [TestMethod, TestCategory("Integration")]
        public void WB_SR_01_FromAfterTo_Throws()
        {
            Assert.ThrowsException<OrderException>(() => orders.GetSales(new DateTime(2026, 11, 30), new DateTime(2026, 11, 1)));
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_SR_02_November_ExcludesCancelled()
        {
            var r = orders.GetSales(new DateTime(2026, 11, 1), new DateTime(2026, 11, 30));
            Assert.AreEqual(3, r.OrderCount);
            Assert.AreEqual(4, r.PizzaCount);
            Assert.AreEqual(661000m, r.Revenue);
            Assert.AreEqual(220333m, r.AverageOrderValue);
            Assert.IsFalse(r.Orders.Any(o => o.Status == OrderStatus.Cancelled));
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_SR_03_HalfOpenInterval_Boundary()
        {
            const string sql = "INSERT INTO orders (customer_id, recipient_name, phone, address, subtotal, delivery_fee, total, status, created_at, updated_at) " +
                               "VALUES (1,'Boundary','0905000111','A',@t,0,@t,'Delivered',@d,@d)";
            TestDb.Exec(sql, "@t", 111000m, "@d", new DateTime(2026, 11, 30, 23, 59, 59));
            TestDb.Exec(sql, "@t", 222000m, "@d", new DateTime(2026, 12, 1, 0, 0, 0));
            var r = orders.GetSales(new DateTime(2026, 11, 1), new DateTime(2026, 11, 30));
            Assert.IsTrue(r.Orders.Any(o => o.Total == 111000m), "order at 30/11 23:59:59 must be included");
            Assert.IsFalse(r.Orders.Any(o => o.Total == 222000m), "order at 01/12 00:00:00 must be excluded");
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_DP_01_UnusedPizza_Deleted()
        {
            var id = Convert.ToInt32(TestDb.Scalar("INSERT INTO pizzas (category_id, name, ingredients, price) VALUES (1,'Temp','x',99000); SELECT LAST_INSERT_ID();"));
            TestDb.Exec("INSERT INTO pizza_toppings (pizza_id, topping_id) VALUES (@p, 1)", "@p", id);
            Assert.IsTrue(new CatalogRepository().DeleteOrDeactivatePizza(id));
            Assert.AreEqual(0, TestDb.Count("SELECT COUNT(*) FROM pizzas WHERE pizza_id=@p", "@p", id));
            Assert.AreEqual(0, TestDb.Count("SELECT COUNT(*) FROM pizza_toppings WHERE pizza_id=@p", "@p", id));
        }

        [TestMethod, TestCategory("Integration")]
        public void WB_DP_02_UsedPizza_Deactivated()
        {
            var itemsBefore = TestDb.Count("SELECT COUNT(*) FROM order_items WHERE pizza_id=5");
            Assert.IsFalse(new CatalogRepository().DeleteOrDeactivatePizza(5));
            Assert.AreEqual(0, TestDb.Count("SELECT is_active FROM pizzas WHERE pizza_id=5"));
            Assert.AreEqual(itemsBefore, TestDb.Count("SELECT COUNT(*) FROM order_items WHERE pizza_id=5"));
        }
    }
}
