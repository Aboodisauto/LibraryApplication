using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class PaymentMethodDAL
    {
        public static int InsertPaymentMethod(string name)
        {
            int id = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_PaymentMethods_Insert", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@name", name);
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
        public static bool DeletePaymentMethod(int ID)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_PaymentMethods_Delete", connection))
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
        public static bool UpdatePaymentMethod(int ID, string name)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_PaymentMethods_Update", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    command.Parameters.AddWithValue("@name", name);
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                connection.Close();
            }
            return rowsAffected != -1;
        }
        public static bool FindPaymentMethod(int ID, ref string name)
        {
            bool found = false;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_PaymentMethods_GetByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            found = true;
                            name = reader["name"].ToString();
                        }
                    }
                }
                connection.Close();
            }
            return found;
        }
        public static DataTable GetAllPaymentMethods()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_PaymentMethods_GetAll", connection))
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
