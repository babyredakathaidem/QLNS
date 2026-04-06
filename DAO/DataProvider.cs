using System;
using System.Data;
using System.Data.SqlClient;

namespace QLNS.DAO
{
    public class DataProvider
    {
        private static string _connectionString = @"Server=BABYRED;Database=QUANLYNS;Integrated Security=True";

        // Thực thi truy vấn trả về DataTable
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                con.Close();
            }
            return dt;
        }

        // Thực thi truy vấn không trả về dữ liệu (INSERT, UPDATE, DELETE)
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int affectedRows = 0;
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                affectedRows = cmd.ExecuteNonQuery();
                con.Close();
            }
            return affectedRows;
        }

        // Thực thi truy vấn trả về giá trị đơn (COUNT, SUM, ...)
        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            object result = null;
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                result = cmd.ExecuteScalar();
                con.Close();
            }
            return result;
        }
        public static SqlDataReader ExecuteReader(string query, SqlParameter[] parameters = null)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand(query, con);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            con.Open();
            // Dùng CommandBehavior.CloseConnection để tự động đóng connection khi reader bị đóng
            return cmd.ExecuteReader(CommandBehavior.CloseConnection);
        }

    }
}