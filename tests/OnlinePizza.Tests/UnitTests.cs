using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OnlinePizza.Data;

// White-box UNIT tests (no database). Each method name starts with the test-case ID from
// 08_Test_Case_Design_BlackBox_WhiteBox.xlsx so results can be traced back to the design.
namespace OnlinePizza.Tests
{
    [TestClass]
    public class PriceCalculatorTests
    {
        [TestMethod, TestCategory("Unit")]
        public void WB_PC_01_IsValidQuantity_5_True() { Assert.IsTrue(PriceCalculator.IsValidQuantity(5)); }

        [TestMethod, TestCategory("Unit")]
        public void WB_PC_02_IsValidQuantity_0_False() { Assert.IsFalse(PriceCalculator.IsValidQuantity(0)); }

        [TestMethod, TestCategory("Unit")]
        public void WB_PC_03_IsValidQuantity_21_False() { Assert.IsFalse(PriceCalculator.IsValidQuantity(21)); }

        [TestMethod, TestCategory("Unit")]
        public void WB_PC_04_LineTotal_ValidQuantity() { Assert.AreEqual(388000m, PriceCalculator.LineTotal(194000m, 2)); }

        [TestMethod, TestCategory("Unit")]
        public void WB_PC_05_LineTotal_InvalidQuantity_Throws()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => PriceCalculator.LineTotal(194000m, 0));
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_PC_06_UnitPrice_NegativeBase_Throws()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => PriceCalculator.UnitPrice(-1m, null));
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_PC_07_UnitPrice_NullToppings_LoopZero() { Assert.AreEqual(149000m, PriceCalculator.UnitPrice(149000m, null)); }

        [TestMethod, TestCategory("Unit")]
        public void WB_PC_08_UnitPrice_OneTopping() { Assert.AreEqual(174000m, PriceCalculator.UnitPrice(149000m, new[] { 25000m })); }

        [TestMethod, TestCategory("Unit")]
        public void WB_PC_09_UnitPrice_AllTenToppings()
        {
            var all = new[] { 20000m, 15000m, 10000m, 15000m, 10000m, 10000m, 10000m, 25000m, 25000m, 30000m };
            Assert.AreEqual(319000m, PriceCalculator.UnitPrice(149000m, all));
        }
    }

    [TestClass]
    public class ValidatorsTests
    {
        [TestMethod, TestCategory("Unit")] public void WB_VA_01_StrongPassword_Null_False() { Assert.IsFalse(Validators.IsStrongPassword(null)); }
        [TestMethod, TestCategory("Unit")] public void WB_VA_02_StrongPassword_7Chars_False() { Assert.IsFalse(Validators.IsStrongPassword("Abcde12")); }
        [TestMethod, TestCategory("Unit")] public void WB_VA_03_StrongPassword_NoLetter_False() { Assert.IsFalse(Validators.IsStrongPassword("12345678")); }
        [TestMethod, TestCategory("Unit")] public void WB_VA_04_StrongPassword_NoDigit_False() { Assert.IsFalse(Validators.IsStrongPassword("abcdefgh")); }
        [TestMethod, TestCategory("Unit")] public void WB_VA_05_StrongPassword_AllTrue() { Assert.IsTrue(Validators.IsStrongPassword("abcdefg1")); }

        [TestMethod, TestCategory("Unit")]
        public void WB_VA_06_IsPhone_NullAndTrim()
        {
            Assert.IsFalse(Validators.IsPhone(null));
            Assert.IsTrue(Validators.IsPhone(" 0905123456 "));
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_VA_07_IsEmail_LengthBoundary()
        {
            var email101 = new string('a', 96) + "@b.co";
            Assert.AreEqual(101, email101.Length);
            Assert.IsFalse(Validators.IsEmail(email101));
            Assert.IsTrue(Validators.IsEmail("a@b.c"));
        }

        [TestMethod, TestCategory("Unit")] public void WB_VA_08_IsUsername_Null_False() { Assert.IsFalse(Validators.IsUsername(null)); }
    }

    [TestClass]
    public class PasswordHasherTests
    {
        // customer1 / Customer@123 hash taken from database/02_seed.sql
        private const string Customer1Hash = "PBKDF2-SHA256$50000$FEV/mOZseknIVr9ASusIyQ==$bFaD7gBTDTEpGmlDhZ1P4DMN7ifyxHcVeWym6VlhKXg=";

        [TestMethod, TestCategory("Unit")] public void WB_PH_01_Verify_EmptyPassword_False() { Assert.IsFalse(PasswordHasher.Verify("", Customer1Hash)); }
        [TestMethod, TestCategory("Unit")] public void WB_PH_02_Verify_NullStored_False() { Assert.IsFalse(PasswordHasher.Verify("x", null)); }
        [TestMethod, TestCategory("Unit")] public void WB_PH_03_Verify_ThreeParts_False() { Assert.IsFalse(PasswordHasher.Verify("x", "a$b$c")); }
        [TestMethod, TestCategory("Unit")] public void WB_PH_04_Verify_WrongPrefix_False() { Assert.IsFalse(PasswordHasher.Verify("x", "MD5$1$AAAA$AAAA")); }
        [TestMethod, TestCategory("Unit")] public void WB_PH_05_Verify_IterationsNotNumber_False() { Assert.IsFalse(PasswordHasher.Verify("x", "PBKDF2-SHA256$x$AAAA$AAAA")); }
        [TestMethod, TestCategory("Unit")] public void WB_PH_06_Verify_IterationsZero_False() { Assert.IsFalse(PasswordHasher.Verify("x", "PBKDF2-SHA256$0$AAAA$AAAA")); }
        [TestMethod, TestCategory("Unit")] public void WB_PH_07_Verify_SaltNotBase64_CaughtFalse() { Assert.IsFalse(PasswordHasher.Verify("x", "PBKDF2-SHA256$1000$%%%$AAAA")); }
        [TestMethod, TestCategory("Unit")] public void WB_PH_08_Verify_CorrectPassword_True() { Assert.IsTrue(PasswordHasher.Verify("Customer@123", Customer1Hash)); }
        [TestMethod, TestCategory("Unit")] public void WB_PH_09_Verify_WrongPassword_False() { Assert.IsFalse(PasswordHasher.Verify("Customer@124", Customer1Hash)); }

        [TestMethod, TestCategory("Unit")]
        public void WB_PH_10_Hash_RandomSalt_BothVerify()
        {
            var h1 = PasswordHasher.Hash("Test@1234");
            var h2 = PasswordHasher.Hash("Test@1234");
            Assert.AreNotEqual(h1, h2);
            StringAssert.StartsWith(h1, "PBKDF2-SHA256$50000$");
            Assert.IsTrue(PasswordHasher.Verify("Test@1234", h1));
            Assert.IsTrue(PasswordHasher.Verify("Test@1234", h2));
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_PH_11_Hash_Null_Throws() { Assert.ThrowsException<ArgumentNullException>(() => PasswordHasher.Hash(null)); }
    }

    [TestClass]
    public class WebRulesTests
    {
        private static int Parse(string s, out bool ok) { int id; ok = WebRules.TryParseOrderId(s, out id); return id; }

        [TestMethod, TestCategory("Unit")]
        public void WB_ID_01_OrderId_Whitespace_False() { bool ok; Assert.AreEqual(0, Parse("   ", out ok)); Assert.IsFalse(ok); }

        [TestMethod, TestCategory("Unit")]
        public void WB_ID_02_OrderId_NotParsable_False()
        {
            bool ok;
            Parse("#12a", out ok); Assert.IsFalse(ok);
            Parse("-5", out ok); Assert.IsFalse(ok);
            Parse("2147483648", out ok); Assert.IsFalse(ok);
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_ID_03_OrderId_Zero_False() { bool ok; Parse("#000000", out ok); Assert.IsFalse(ok); }

        [TestMethod, TestCategory("Unit")]
        public void WB_ID_04_OrderId_Valid_True()
        {
            bool ok;
            Assert.AreEqual(123, Parse("#000123", out ok)); Assert.IsTrue(ok);
            Assert.AreEqual(42, Parse(" 42 ", out ok)); Assert.IsTrue(ok);
        }

        private const string Fallback = "~/Default.aspx";
        [TestMethod, TestCategory("Unit")] public void WB_RU_01_ReturnUrl_Null_Fallback() { Assert.AreEqual(Fallback, WebRules.SafeReturnUrl(null, Fallback)); }
        [TestMethod, TestCategory("Unit")] public void WB_RU_02_ReturnUrl_Absolute_Fallback() { Assert.AreEqual(Fallback, WebRules.SafeReturnUrl("http://evil.example", Fallback)); }
        [TestMethod, TestCategory("Unit")] public void WB_RU_03_ReturnUrl_ProtocolRelative_Fallback() { Assert.AreEqual(Fallback, WebRules.SafeReturnUrl("//evil.example", Fallback)); }
        [TestMethod, TestCategory("Unit")] public void WB_RU_04_ReturnUrl_Backslash_Fallback() { Assert.AreEqual(Fallback, WebRules.SafeReturnUrl("/\\evil.example", Fallback)); }
        [TestMethod, TestCategory("Unit")] public void WB_RU_05_ReturnUrl_LocalPath_Kept() { Assert.AreEqual("/MyOrders.aspx", WebRules.SafeReturnUrl("/MyOrders.aspx", Fallback)); }

        private static CartItem Item(int pizzaId, int qty, params int[] toppingIds)
        {
            var item = new CartItem { PizzaId = pizzaId, PizzaName = "P" + pizzaId, BasePrice = 149000m, Quantity = qty };
            foreach (var t in toppingIds) item.Toppings.Add(new Topping { ToppingId = t, Name = "T" + t, Price = 10000m });
            return item;
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_CA_01_AddToCart_EmptyCart_Appends()
        {
            var cart = new List<CartItem>();
            Assert.IsTrue(WebRules.AddToCart(cart, Item(5, 2, 9)));
            Assert.AreEqual(1, cart.Count); Assert.AreEqual(2, cart[0].Quantity);
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_CA_02_AddToCart_DifferentKey_Appends()
        {
            var cart = new List<CartItem> { Item(5, 2, 9) };
            Assert.IsTrue(WebRules.AddToCart(cart, Item(5, 1, 10)));
            Assert.AreEqual(2, cart.Count);
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_CA_03_AddToCart_SameKey_Merges()
        {
            var cart = new List<CartItem> { Item(5, 2, 9) };
            Assert.IsTrue(WebRules.AddToCart(cart, Item(5, 3, 9)));
            Assert.AreEqual(1, cart.Count); Assert.AreEqual(5, cart[0].Quantity);
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_CA_04_AddToCart_MergeExactly20()
        {
            var cart = new List<CartItem> { Item(1, 15) };
            Assert.IsTrue(WebRules.AddToCart(cart, Item(1, 5)));
            Assert.AreEqual(20, cart[0].Quantity);
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_CA_05_AddToCart_Merge21_CappedAt20()
        {
            var cart = new List<CartItem> { Item(1, 15) };
            Assert.IsFalse(WebRules.AddToCart(cart, Item(1, 6)));
            Assert.AreEqual(20, cart[0].Quantity);
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_CA_06_CartKey_ToppingOrderIndependent()
        {
            Assert.AreEqual("5:1,9", Item(5, 1, 9, 1).Key);
            Assert.AreEqual(Item(5, 1, 9, 1).Key, Item(5, 1, 1, 9).Key);
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_IM_02_Image_UpperCaseJpg_Accepted() { Assert.IsNull(WebRules.CheckImage("photo.JPG", 1000, "image/jpeg")); }

        [TestMethod, TestCategory("Unit")]
        public void WB_IM_03_Image_ContentTypeNotImage_Rejected()
        {
            Assert.AreEqual("The uploaded file is not an image.", WebRules.CheckImage("notes.png", 1000, "text/plain"));
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_IM_05_Image_TypeAndSizeBoundaries()
        {
            Assert.AreEqual("The image must be a JPG or PNG file.", WebRules.CheckImage("image.gif", 1000, "image/gif"));
            Assert.IsNull(WebRules.CheckImage("big.png", 2097152, "image/png"));
            Assert.AreEqual("The image must be 2 MB or smaller.", WebRules.CheckImage("big.png", 2097153, "image/png"));
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_IM_04_Price_ParseRulesAndBoundaries()
        {
            int p;
            Assert.IsFalse(WebRules.TryParsePrice("+1000", out p));
            Assert.IsFalse(WebRules.TryParsePrice("1,000", out p));
            Assert.IsTrue(WebRules.TryParsePrice(" 1000 ", out p)); Assert.AreEqual(1000, p);
            Assert.IsFalse(WebRules.TryParsePrice("999", out p));
            Assert.IsTrue(WebRules.TryParsePrice("10000000", out p));
            Assert.IsFalse(WebRules.TryParsePrice("10000001", out p));
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_OS_01_CanChange_AllBasisPaths()
        {
            Assert.IsFalse(OrderStatus.CanChange(OrderStatus.Pending, "Shipped"));                 // next invalid
            Assert.IsTrue(OrderStatus.CanChange(OrderStatus.Delivered, OrderStatus.Delivered));    // same status
            Assert.IsFalse(OrderStatus.CanChange(OrderStatus.Delivered, OrderStatus.Pending));     // final -> any
            Assert.IsFalse(OrderStatus.CanChange(OrderStatus.Cancelled, OrderStatus.Delivered));   // final -> any
            Assert.IsTrue(OrderStatus.CanChange(OrderStatus.Preparing, OrderStatus.Cancelled));    // cancel non-final
            Assert.IsTrue(OrderStatus.CanChange(OrderStatus.Pending, OrderStatus.Delivered));      // forward (skip)
            Assert.IsFalse(OrderStatus.CanChange(OrderStatus.Preparing, OrderStatus.Confirmed));   // backward
        }

        [TestMethod, TestCategory("Unit")]
        public void WB_SR_04_AverageOrderValue_NoOrders_Zero() { Assert.AreEqual(0m, new SalesReport().AverageOrderValue); }
    }
}
