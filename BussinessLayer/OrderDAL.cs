using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class OrderDAL
    {
        public static int InsertOrder(DateTime book_date, DateTime arrival_date, decimal total_cost, int branch_id)
        {
            int id = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Orders_Insert", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@book_date", book_date);
                    command.Parameters.AddWithValue("@arrival_date", arrival_date == DateTime.MinValue ? (object)DBNull.Value : arrival_date);
                    command.Parameters.AddWithValue("@total_cost", total_cost);
                    command.Parameters.AddWithValue("@branch_id", branch_id);
                    SqlParameter outputParameter = new SqlParameter("@NewID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParameter);
                    connection.Open();
                    command.ExecuteNonQuery();
                    id = (int)command.Parameters["@NewID"].Value;
                }
                connection.Close();
            }
            return id;
        }
        public static bool DeleteOrder(int ID)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Orders_Delete", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                connection.Close();
            }
            return rowsAffected != -1;
        }
        public static bool UpdateOrder(int ID, DateTime book_date, DateTime arrival_date, decimal total_cost, int branch_id)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Orders_Update", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    command.Parameters.AddWithValue("@book_date", book_date);
                    command.Parameters.AddWithValue("@arrival_date", arrival_date == DateTime.MinValue ? (object)DBNull.Value : arrival_date);
                    command.Parameters.AddWithValue("@total_cost", total_cost);
                    command.Parameters.AddWithValue("@branch_id", branch_id);
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                connection.Close();
            }
            return rowsAffected != -1;
        }
        public static bool FindOrder(int ID, ref DateTime book_date, ref DateTime arrival_date, ref decimal total_cost, ref int branch_id)
        {
            bool found = false;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Orders_GetByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            found = true;
                            book_date = (DateTime)reader["book_date"];
                            arrival_date = reader["arrival_date"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["arrival_date"];
                            total_cost = (decimal)reader["total_cost"];
                            branch_id = (int)reader["branch_id"];
                        }
                    }
                }
                connection.Close();
            }
            return found;
        }
        public static DataTable GetAllOrders()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Orders_GetAll", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                            dt.Load(reader);
                    }
                }
                connection.Close();
            }
            return dt;
        }
    }
}
