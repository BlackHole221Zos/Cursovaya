using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
namespace StudyAdmin
{
    public static class DatabaseHelper
    {
        private static string AuthDbPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AuthDB.accdb");
        private static string MainDbPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GradeDB.accdb");
        public static OleDbConnection GetAuthConnection()
            => new OleDbConnection($"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={AuthDbPath};");
        public static OleDbConnection GetMainConnection()
            => new OleDbConnection($"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={MainDbPath};");

        public static DataTable ExecuteQuery(OleDbConnection c, string sql, params OleDbParameter[] p)
        {
            var dt = new DataTable();
            using (var cmd = new OleDbCommand(sql, c))
            {
                if (p != null) foreach (var x in p) cmd.Parameters.Add(x);
                using (var da = new OleDbDataAdapter(cmd)) { c.Open(); da.Fill(dt); c.Close(); }
            }
            return dt;
        }
        public static int ExecuteNonQuery(OleDbConnection c, string sql, params OleDbParameter[] p)
        {
            using (var cmd = new OleDbCommand(sql, c))
            {
                if (p != null) foreach (var x in p) cmd.Parameters.Add(x);
                c.Open(); int r = cmd.ExecuteNonQuery(); c.Close(); return r;
            }
        }
        public static object? ExecuteScalar(OleDbConnection c, string sql, params OleDbParameter[] p)
        {
            using (var cmd = new OleDbCommand(sql, c))
            {
                if (p != null) foreach (var x in p) cmd.Parameters.Add(x);
                c.Open(); var r = cmd.ExecuteScalar(); c.Close(); return r;
            }
        }
        public static DataTable ExecuteQueryByName(OleDbConnection c, string name, params OleDbParameter[] p)
        {
            var dt = new DataTable();
            using (var cmd = new OleDbCommand())
            {
                cmd.Connection = c; cmd.CommandType = CommandType.StoredProcedure; cmd.CommandText = name;
                if (p != null) foreach (var x in p) cmd.Parameters.Add(x);
                using (var da = new OleDbDataAdapter(cmd)) { c.Open(); da.Fill(dt); c.Close(); }
            }
            return dt;
        }
    }
}
