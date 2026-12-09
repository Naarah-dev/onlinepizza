using System;
using System.Collections.Generic;
using System.Web;
using System.Web.SessionState;
using OnlinePizza.Data;

/// <summary>Typed access to session state: signed-in customer/admin, cart, Buy Now item and one-time messages.</summary>
public static class AppSession
{
    private static HttpSessionState S { get { return HttpContext.Current.Session; } }

    public static int? CustomerId { get { return S["CustomerId"] as int?; } }
    public static string CustomerName { get { return S["CustomerName"] as string; } }
    public static int? AdminId { get { return S["AdminId"] as int?; } }
    public static string AdminName { get { return S["AdminName"] as string; } }
    public static bool IsCustomer { get { return CustomerId.HasValue; } }
    public static bool IsAdmin { get { return AdminId.HasValue; } }

    public static void SignInCustomer(Customer c)
    {
        S["CustomerId"] = c.CustomerId;
        S["CustomerName"] = c.FullName;
    }

    public static void SignOutCustomer()
    {
        S.Remove("CustomerId");
        S.Remove("CustomerName");
        S.Remove("Cart");
        S.Remove("BuyNow");
    }

    public static void SignInAdmin(Admin a)
    {
        S["AdminId"] = a.AdminId;
        S["AdminName"] = a.FullName;
    }

    public static void SignOutAdmin()
    {
        S.Remove("AdminId");
        S.Remove("AdminName");
    }

    public static List<CartItem> Cart
    {
        get
        {
            var cart = S["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                S["Cart"] = cart;
            }
            return cart;
        }
    }

    public static int CartCount
    {
        get
        {
            var cart = S["Cart"] as List<CartItem>;
            var n = 0;
            if (cart != null) foreach (var i in cart) n += i.Quantity;
            return n;
        }
    }

    /// <summary>Adds an item; the same pizza with the same toppings is merged (max 20). Returns false if the quantity was capped.</summary>
    public static bool AddToCart(CartItem item)
    {
        return WebRules.AddToCart(Cart, item);
    }

    public static CartItem BuyNow
    {
        get { return S["BuyNow"] as CartItem; }
        set { S["BuyNow"] = value; }
    }

    /// <summary>Message shown once on the next page (e.g. after a redirect).</summary>
    public static string Flash
    {
        set { S["Flash"] = value; }
    }

    public static string TakeFlash()
    {
        var m = S["Flash"] as string;
        S.Remove("Flash");
        return m;
    }
}
