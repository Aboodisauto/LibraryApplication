using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class BookDAL
    {
        public static int InsertBook(int author_id, int pagesNo, int item_id, string description)
        {
            int id = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Books_Insert", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@author_id", author_id);
                    command.Parameters.AddWithValue("@pagesNo", pagesNo);
                    command.Parameters.AddWithValue("@item_id", item_id);
                    command.Parameters.AddWithValue("@description", description ?? (object)DBNull.Value);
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
        public static bool DeleteBook(int ID)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Books_Delete", connection))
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
        public static bool UpdateBook(int ID, int author_id, int pagesNo, int item_id, string description)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Books_Update", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    command.Parameters.AddWithValue("@author_id", author_id);
                    command.Parameters.AddWithValue("@pagesNo", pagesNo);
                    command.Parameters.AddWithValue("@item_id", item_id);
                    command.Parameters.AddWithValue("@description", description ?? (object)DBNull.Value);
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                connection.Close();
            }
            return rowsAffected != -1;
        }
        public static bool FindBook(int ID, ref int author_id, ref int pagesNo, ref int item_id, ref string description)
        {
            bool found = false;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Books_GetByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            found = true;
                            author_id = (int)reader["author_id"];
                            pagesNo = (int)reader["pagesNo"];
                            item_id = (int)reader["item_id"];
                            description = reader["description"].ToString();
                        }
                    }
                }
                connection.Close();
            }
            return found;
        }
        public static DataTable GetAllBooks()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Books_GetAll", connection))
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
