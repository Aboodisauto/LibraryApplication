using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class BranchDAL
    {
        public static int InsertBranch(string BranchName, string Address, string PhoneNo1, string PhoneNo2, string Email)
        {
            int id = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Branches_Insert", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BranchName", BranchName);
                    command.Parameters.AddWithValue("@Address", Address);
                    command.Parameters.AddWithValue("@PhoneNo1", PhoneNo1);
                    command.Parameters.AddWithValue("@PhoneNo2", PhoneNo2);
                    command.Parameters.AddWithValue("@Email", Email);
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
        public static bool DeleteBranch(int ID)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Branches_Delete", connection))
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
        public static bool UpdateBranch(int ID, string BranchName, string Address, string PhoneNo1, string PhoneNo2, string Email)
        {
            int rowsAffected = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Branches_Update", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    command.Parameters.AddWithValue("@BranchName", BranchName);
                    command.Parameters.AddWithValue("@Address", Address);
                    command.Parameters.AddWithValue("@PhoneNo1", PhoneNo1);
                    command.Parameters.AddWithValue("@PhoneNo2", PhoneNo2);
                    command.Parameters.AddWithValue("@Email", Email);
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                connection.Close();
            }
            return rowsAffected != -1;
        }
        public static bool FindBranch(int ID, ref string BranchName, ref string Address, ref string PhoneNo1, ref string PhoneNo2, ref string Email)
        {
            bool found = false;
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Branches_GetByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id", ID);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            found = true;
                            BranchName = reader["BranchName"].ToString();
                            Address = reader["Address"].ToString();
                            PhoneNo1 = reader["PhoneNo1"].ToString();
                            PhoneNo2 = reader["PhoneNo2"].ToString();
                            Email = reader["Email"].ToString();
                        }
                    }
                }
                connection.Close();
            }
            return found;
        }
        public static DataTable GetAllBranches()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_Branches_GetAll", connection))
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
