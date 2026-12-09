using System;
using System.Configuration;
using System.Globalization;
using OnlinePizza.Data;

/// <summary>Formatting helpers used in page markup and code-behind.</summary>
public static class Ui
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Money(object value)
    {
        if (value == null || value == DBNull.Value) return "";
        return string.Format(Inv, "{0:#,##0} đ", Convert.ToDecimal(value, Inv));
    }

    public static string Img(object path)
    {
        var p = path as string;
        return string.IsNullOrEmpty(p) ? "~/Images/placeholder.png" : p;
    }

    public static string DateTimeText(object value)
    {
        if (value == null || value == DBNull.Value) return "";
        return Convert.ToDateTime(value).ToString("dd/MM/yyyy HH:mm", Inv);
    }

    public static string StatusCss(object status)
    {
        var s = status as string;
        if (s == OrderStatus.Delivered) return "badge badge-green";
        if (s == OrderStatus.Cancelled) return "badge badge-red";
        if (s == OrderStatus.Pending) return "badge badge-amber";
        return "badge badge-blue";
    }

    public static string CategoryCss(object category)
    {
        return (category as string) == "Veg" ? "badge badge-green" : "badge badge-red";
    }

    public static decimal DeliveryFee
    {
        get
        {
            decimal fee;
            var raw = ConfigurationManager.AppSettings["DeliveryFee"];
            return decimal.TryParse(raw, NumberStyles.Number, Inv, out fee) && fee >= 0 ? fee : 0m;
        }
    }

    /// <summary>Only allow redirects to local paths (prevents open-redirect through returnUrl).</summary>
    public static string SafeReturnUrl(string url, string fallback)
    {
        return WebRules.SafeReturnUrl(url, fallback);
    }

    /// <summary>Accepts "#000123", "123" or " 123 " and returns the numeric Order ID.</summary>
    public static bool TryParseOrderId(string input, out int orderId)
    {
        return WebRules.TryParseOrderId(input, out orderId);
    }
}
