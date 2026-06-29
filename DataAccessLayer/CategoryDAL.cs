using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class CategoryDAL
    {
        public static int InsertCategory(string Name, string Description)
        {
            int id = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Categories_Insert", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", Name);
                    command.Parameters.AddWithValue("@Description", Description ?? (object)DBNull.Value);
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
        public static bool DeleteCategory(int ID)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Categories_Delete", connection))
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
        public static bool UpdateCategory(int ID, string Name, string Description)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Categories_Update", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    command.Parameters.AddWithValue("@Name", Name);
                    command.Parameters.AddWithValue("@Description", Description ?? (object)DBNull.Value);
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                connection.Close();
            }
            return rowsAffected != -1;
        }
        public static bool FindCategory(int ID, ref string Name, ref string Description)
        {
            bool found = false;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Categories_GetByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            found = true;
                            Name = reader["Name"].ToString();
                            Description = reader["Description"].ToString();
                        }
                    }
                }
                connection.Close();
            }
            return found;
        }
        public static DataTable GetAllCategories()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Categories_GetAll", connection))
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
