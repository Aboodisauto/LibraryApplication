using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class SaleDAL
    {
        public static int InsertSale(DateTime date, int user_id, decimal paid_price, int branch_id, int payment_method)
        {
            int id = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Sales_Insert", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@date", date);
                    command.Parameters.AddWithValue("@user_id", user_id);
                    command.Parameters.AddWithValue("@paid_price", paid_price);
                    command.Parameters.AddWithValue("@branch_id", branch_id);
                    command.Parameters.AddWithValue("@payment_method", payment_method);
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
        public static bool DeleteSale(int ID)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Sales_Delete", connection))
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
        public static bool UpdateSale(int ID, DateTime date, int user_id, decimal paid_price, int branch_id, int payment_method)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Sales_Update", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    command.Parameters.AddWithValue("@date", date);
                    command.Parameters.AddWithValue("@user_id", user_id);
                    command.Parameters.AddWithValue("@paid_price", paid_price);
                    command.Parameters.AddWithValue("@branch_id", branch_id);
                    command.Parameters.AddWithValue("@payment_method", payment_method);
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                connection.Close();
            }
            return rowsAffected != -1;
        }
        public static bool FindSale(int ID, ref DateTime date, ref int user_id, ref decimal paid_price, ref int branch_id, ref int payment_method)
        {
            bool found = false;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Sales_GetByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            found = true;
                            date = (DateTime)reader["date"];
                            user_id = (int)reader["user_id"];
                            paid_price = (decimal)reader["paid_price"];
                            branch_id = (int)reader["branch_id"];
                            payment_method = (int)reader["payment_method"];
                        }
                    }
                }
                connection.Close();
            }
            return found;
        }
        public static DataTable GetAllSales()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Sales_GetAll", connection))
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
