using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace OnlinePizza.Data
{
    /// <summary>
    /// Pure decision logic used by the web pages (Order ID parsing, safe redirects, cart merge, admin upload/price rules).
    /// Kept in the class library, without any HttpContext dependency, so it can be unit-tested (white-box test cases WB-ID, WB-RU, WB-CA, WB-IM).
    /// </summary>
    public static class WebRules
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public const int MaxImageBytes = 2 * 1024 * 1024;
        public const int MinPizzaPrice = 1000;
        public const int MaxPizzaPrice = 10000000;

        /// <summary>Accepts "#000123", "123" or " 123 " and returns the numeric Order ID (US-12).</summary>
        public static bool TryParseOrderId(string input, out int orderId)
        {
            orderId = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;
            var s = input.Trim().TrimStart('#');
            return int.TryParse(s, NumberStyles.None, Inv, out orderId) && orderId > 0;
        }

        /// <summary>Only local paths are allowed as return URL after login (prevents open redirect).</summary>
        public static string SafeReturnUrl(string url, string fallback)
        {
            if (!string.IsNullOrEmpty(url) && url.StartsWith("/") && !url.StartsWith("//") && !url.StartsWith("/\\"))
                return url;
            return fallback;
        }

        /// <summary>Adds an item; the same pizza with the same toppings is merged (max 20). Returns false if the quantity was capped (US-07).</summary>
        public static bool AddToCart(IList<CartItem> cart, CartItem item)
        {
            if (cart == null) throw new ArgumentNullException(nameof(cart));
            if (item == null) throw new ArgumentNullException(nameof(item));
            foreach (var line in cart)
            {
                if (line.Key == item.Key)
                {
                    var wanted = line.Quantity + item.Quantity;
                    line.Quantity = Math.Min(wanted, PriceCalculator.MaxQuantity);
                    return wanted <= PriceCalculator.MaxQuantity;
                }
            }
            cart.Add(item);
            return true;
        }

        /// <summary>Admin pizza price: whole number 1,000–10,000,000 VND, no sign or thousands separator (US-14).</summary>
        public static bool TryParsePrice(string text, out int price)
        {
            price = 0;
            if (text == null) return false;
            return int.TryParse(text.Trim(), NumberStyles.None, Inv, out price) && price >= MinPizzaPrice && price <= MaxPizzaPrice;
        }

        /// <summary>Checks an uploaded pizza image. Returns null when it is acceptable, otherwise the error message (US-14).</summary>
        public static string CheckImage(string fileName, int contentLength, string contentType)
        {
            var ext = (Path.GetExtension(fileName ?? "") ?? "").ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png") return "The image must be a JPG or PNG file.";
            if (contentLength > MaxImageBytes) return "The image must be 2 MB or smaller.";
            if (contentType == null || !contentType.StartsWith("image/")) return "The uploaded file is not an image.";
            return null;
        }
    }
}
