using System;
using System.IO;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;
using OnlinePizza.Data;

namespace OnlinePizza.Tests
{
    /// <summary>Helpers for integration tests: rebuilds the test database from database/01_schema.sql + 02_seed.sql.</summary>
    internal static class TestDb
    {
        private static string ScriptDir
        {
            get { return Path.Combine(Path.GetDirectoryName(typeof(TestDb).Assembly.Location), "Sql"); }
        }

        public static void Reset()
        {
            var csb = new MySqlConnectionStringBuilder(Db.ConnectionString);
            var dbName = csb.Database;
            if (string.IsNullOrEmpty(dbName) || dbName.Equals("onlinepizza", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Integration tests must use a separate database (e.g. onlinepizza_test), never the demo database.");

            var sql = File.ReadAllText(Path.Combine(ScriptDir, "01_schema.sql")) + "\n" + File.ReadAllText(Path.Combine(ScriptDir, "02_seed.sql"));
            sql = Regex.Replace(sql, @"--[^\n]*", "");               // drop SQL comments (no '--' occurs inside the data)
            sql = Regex.Replace(sql, @"\bonlinepizza\b", dbName);

            csb.Database = "";
            using (var c = new MySqlConnection(csb.ConnectionString))
            {
                c.Open();
                new MySqlScript(c, sql).Execute();
            }
        }

        public static object Scalar(string sql, params object[] nameValuePairs)
        {
            using (var c = Db.Open())
                return Db.Command(c, sql, nameValuePairs).ExecuteScalar();
        }

        public static int Count(string sql, params object[] nameValuePairs)
        {
            return Convert.ToInt32(Scalar(sql, nameValuePairs));
        }

        public static void Exec(string sql, params object[] nameValuePairs)
        {
            using (var c = Db.Open())
                Db.Command(c, sql, nameValuePairs).ExecuteNonQuery();
        }
    }
}
