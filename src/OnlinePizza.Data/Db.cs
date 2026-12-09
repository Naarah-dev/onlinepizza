using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace OnlinePizza.Data
{
    /// <summary>Opens MySQL connections and builds parameterized commands (no string-concatenated SQL – risk R08).</summary>
    public static class Db
    {
        public const string ConnectionName = "OnlinePizzaDb";

        public static string ConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings[ConnectionName];
                if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                    throw new InvalidOperationException("Connection string '" + ConnectionName + "' is missing in Web.config.");
                return cs.ConnectionString;
            }
        }

        public static MySqlConnection Open()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            // MySQL 8 hosting defaults to utf8mb3, which MySql.Data 6.9.12 cannot read.
            // Force the session to utf8mb4 so result columns use a character set the driver knows.
            using (var cmd = new MySqlCommand("SET NAMES utf8mb4 COLLATE utf8mb4_unicode_ci", conn))
                cmd.ExecuteNonQuery();
            return conn;
        }

        /// <summary>Creates a command. Parameters are given as name/value pairs: "@id", 5, "@name", "x".</summary>
        public static MySqlCommand Command(MySqlConnection conn, string sql, params object[] nameValuePairs)
        {
            return Command(conn, (MySqlTransaction)null, sql, nameValuePairs);
        }

        public static MySqlCommand Command(MySqlConnection conn, MySqlTransaction tx, string sql, params object[] nameValuePairs)
        {
            if (nameValuePairs.Length % 2 != 0) throw new ArgumentException("Parameters must be name/value pairs.");
            var cmd = new MySqlCommand(sql, conn, tx);
            for (var i = 0; i < nameValuePairs.Length; i += 2)
                cmd.Parameters.AddWithValue((string)nameValuePairs[i], nameValuePairs[i + 1] ?? DBNull.Value);
            return cmd;
        }

        // ---- safe readers ----
        public static string Str(MySqlDataReader r, string col) => r.IsDBNull(r.GetOrdinal(col)) ? null : r.GetString(col);
        public static int Int(MySqlDataReader r, string col) => r.IsDBNull(r.GetOrdinal(col)) ? 0 : Convert.ToInt32(r[col]);
        public static decimal Dec(MySqlDataReader r, string col) => r.IsDBNull(r.GetOrdinal(col)) ? 0m : Convert.ToDecimal(r[col]);
        public static bool Bool(MySqlDataReader r, string col) => !r.IsDBNull(r.GetOrdinal(col)) && Convert.ToInt32(r[col]) != 0;
        public static DateTime Date(MySqlDataReader r, string col) => r.IsDBNull(r.GetOrdinal(col)) ? DateTime.MinValue : Convert.ToDateTime(r[col]);
    }
}
