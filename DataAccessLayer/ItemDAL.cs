using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class ItemDAL
    {
        public static int InsertItem(string item_name, decimal item_price, string item_description, int category_id, decimal item_cost, string item_image)
        {
            int id = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Items_Insert", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@item_name", item_name);
                    command.Parameters.AddWithValue("@item_price", item_price);
                    command.Parameters.AddWithValue("@item_description", item_description ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@category_id", category_id);
                    command.Parameters.AddWithValue("@item_cost", item_cost);
                    if(!string.IsNullOrWhiteSpace(item_image))
                    {
                        command.Parameters.AddWithValue("@item_image", item_image);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@item_image", DBNull.Value);
                    }
                    SqlParameter outputParameter = new SqlParameter("@NewID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParameter);
                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        id = (int)command.Parameters["@NewID"].Value;
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine("SQL Error:");
                        Console.WriteLine(ex.Message);
                        Console.WriteLine(ex.StackTrace);
                        // return default -1
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("General Error:");
                        Console.WriteLine(ex.Message);
                        Console.WriteLine(ex.StackTrace);
                    }
                }
                connection.Close();
            }
            return id;
        }

        public static bool DeleteItem(int ID)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Items_Delete", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    try
                    {
                        connection.Open();
                        rowsAffected = (int)command.ExecuteScalar();
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine("SQL Error:");
                        Console.WriteLine(ex.Message);
                        Console.WriteLine(ex.StackTrace);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("General Error:");
                        Console.WriteLine(ex.Message);
                        Console.WriteLine(ex.StackTrace);
                    }
                }
                connection.Close();
            }
            return rowsAffected != -1;
        }

        public static bool UpdateItem(int ID, string item_name, decimal item_price, string item_description, int category_id, decimal item_cost, string item_image)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Items_Update", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    command.Parameters.AddWithValue("@item_name", item_name);
                    command.Parameters.AddWithValue("@item_price", item_price);
                    command.Parameters.AddWithValue("@item_description", item_description ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@category_id", category_id);
                    command.Parameters.AddWithValue("@item_cost", item_cost);
                    if(!string.IsNullOrWhiteSpace(item_image))
                        command.Parameters.AddWithValue("@item_image", item_image);
                    else
                        command.Parameters.AddWithValue("@item_image", DBNull.Value);
                    try
                        {
                            connection.Open();
                            rowsAffected =Convert.ToInt32(command.ExecuteScalar());
                        }
                        catch (SqlException ex)
                        {
                            Console.WriteLine("SQL Error:");
                            Console.WriteLine(ex.Message);
                            Console.WriteLine(ex.StackTrace);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("General Error:");
                            Console.WriteLine(ex.Message);
                            Console.WriteLine(ex.StackTrace);
                        }
                }
                connection.Close();
            }

            return rowsAffected != -1;
        }

        public static bool FindItem(int ID, ref string item_name, ref decimal item_price, ref string item_description, ref int category_id, ref decimal item_cost, ref string item_image)
        {
            bool found = false;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Items_GetByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                found = true;
                                item_name = reader["item_name"].ToString();
                                item_price = (decimal)reader["item_price"];
                                item_description = reader["item_description"].ToString();
                                category_id = (int)reader["category_id"];
                                item_cost = (decimal)reader["item_cost"];
                                item_image = reader["item_image"].ToString();
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine("SQL Error:");
                        Console.WriteLine(ex.Message);
                        Console.WriteLine(ex.StackTrace);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("General Error:");
                        Console.WriteLine(ex.Message);
                        Console.WriteLine(ex.StackTrace);
                    }
                }
                connection.Close();
            }
            return found;
        }

        public static DataTable GetAllItems()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Items_GetAll", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                                dt.Load(reader);
                        }
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine("SQL Error:");
                        Console.WriteLine(ex.Message);
                        Console.WriteLine(ex.StackTrace);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("General Error:");
                        Console.WriteLine(ex.Message);
                        Console.WriteLine(ex.StackTrace);
                    }
                }
                connection.Close();
            }
            return dt;
        }
    }
}
