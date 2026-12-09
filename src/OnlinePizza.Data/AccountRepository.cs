using System;
using MySql.Data.MySqlClient;

namespace OnlinePizza.Data
{
    /// <summary>Customer registration, login and password change (US-01, US-02, US-20); admin login (US-13).</summary>
    public class AccountRepository
    {
        public bool UsernameExists(string username)
        {
            using (var c = Db.Open())
                return Convert.ToInt32(Db.Command(c, "SELECT COUNT(*) FROM customers WHERE username=@u", "@u", username.Trim()).ExecuteScalar()) > 0;
        }

        public bool EmailExists(string email)
        {
            using (var c = Db.Open())
                return Convert.ToInt32(Db.Command(c, "SELECT COUNT(*) FROM customers WHERE email=@e", "@e", email.Trim()).ExecuteScalar()) > 0;
        }

        public int RegisterCustomer(Customer cu, string password)
        {
            const string sql = @"INSERT INTO customers (full_name, username, email, phone, address, password_hash)
                                 VALUES (@n, @u, @e, @p, @a, @h); SELECT LAST_INSERT_ID();";
            using (var c = Db.Open())
                return Convert.ToInt32(Db.Command(c, sql,
                    "@n", cu.FullName.Trim(), "@u", cu.Username.Trim(), "@e", cu.Email.Trim(),
                    "@p", cu.Phone.Trim(), "@a", cu.Address.Trim(), "@h", PasswordHasher.Hash(password)).ExecuteScalar());
        }

        /// <summary>Returns the customer when username/password are correct, otherwise null.</summary>
        public Customer AuthenticateCustomer(string username, string password)
        {
            const string sql = "SELECT * FROM customers WHERE username=@u";
            using (var c = Db.Open())
            using (var r = Db.Command(c, sql, "@u", (username ?? "").Trim()).ExecuteReader())
            {
                if (!r.Read()) return null;
                if (!PasswordHasher.Verify(password, Db.Str(r, "password_hash"))) return null;
                return ReadCustomer(r);
            }
        }

        public Customer GetCustomer(int customerId)
        {
            using (var c = Db.Open())
            using (var r = Db.Command(c, "SELECT * FROM customers WHERE customer_id=@id", "@id", customerId).ExecuteReader())
                return r.Read() ? ReadCustomer(r) : null;
        }

        /// <summary>Changes the password after verifying the current one. Returns false if the current password is wrong.</summary>
        public bool ChangePassword(int customerId, string currentPassword, string newPassword)
        {
            using (var c = Db.Open())
            {
                var stored = Db.Command(c, "SELECT password_hash FROM customers WHERE customer_id=@id", "@id", customerId).ExecuteScalar() as string;
                if (stored == null || !PasswordHasher.Verify(currentPassword, stored)) return false;
                Db.Command(c, "UPDATE customers SET password_hash=@h WHERE customer_id=@id",
                    "@h", PasswordHasher.Hash(newPassword), "@id", customerId).ExecuteNonQuery();
                return true;
            }
        }

        public Admin AuthenticateAdmin(string username, string password)
        {
            using (var c = Db.Open())
            using (var r = Db.Command(c, "SELECT * FROM admins WHERE username=@u", "@u", (username ?? "").Trim()).ExecuteReader())
            {
                if (!r.Read()) return null;
                if (!PasswordHasher.Verify(password, Db.Str(r, "password_hash"))) return null;
                return new Admin { AdminId = Db.Int(r, "admin_id"), Username = Db.Str(r, "username"), FullName = Db.Str(r, "full_name") };
            }
        }

        private static Customer ReadCustomer(MySqlDataReader r) => new Customer
        {
            CustomerId = Db.Int(r, "customer_id"),
            FullName = Db.Str(r, "full_name"),
            Username = Db.Str(r, "username"),
            Email = Db.Str(r, "email"),
            Phone = Db.Str(r, "phone"),
            Address = Db.Str(r, "address"),
            CreatedAt = Db.Date(r, "created_at")
        };
    }
}
