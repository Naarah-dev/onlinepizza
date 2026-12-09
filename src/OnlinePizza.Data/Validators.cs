using System.Text.RegularExpressions;

namespace OnlinePizza.Data
{
    /// <summary>Server-side input rules shared by all pages (NFR-05: validate every input).</summary>
    public static class Validators
    {
        private static readonly Regex PhoneRx = new Regex(@"^0\d{9}$");
        private static readonly Regex UsernameRx = new Regex(@"^[A-Za-z0-9_]{4,30}$");
        private static readonly Regex EmailRx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        public static bool IsPhone(string s) => s != null && PhoneRx.IsMatch(s.Trim());
        public static bool IsUsername(string s) => s != null && UsernameRx.IsMatch(s.Trim());
        public static bool IsEmail(string s) => s != null && s.Length <= 100 && EmailRx.IsMatch(s.Trim());

        /// <summary>At least 8 characters with at least one letter and one digit.</summary>
        public static bool IsStrongPassword(string s) =>
            s != null && s.Length >= 8 && Regex.IsMatch(s, "[A-Za-z]") && Regex.IsMatch(s, "[0-9]");

        public const string PasswordRuleText = "At least 8 characters, including letters and numbers.";
        public const string PhoneRuleText = "10 digits starting with 0, e.g. 0905123456.";
    }
}
