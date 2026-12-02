using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace PantryPal
{
    // All the database code (ADO.NET) is in this class
    public static class DatabaseHelper
    {
        private const string MasterConnection =
            @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=true;";

        private const string PantryConnection =
            @"Server=(localdb)\MSSQLLocalDB;Database=PantryPalDB;Integrated Security=true;";

        // Creates the database and the table if they do not exist yet
        public static void CreateDatabase()
        {
            SqlConnection conn = new SqlConnection(MasterConnection);
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "IF DB_ID('PantryPalDB') IS NULL CREATE DATABASE PantryPalDB", conn);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }

            SqlConnection conn2 = new SqlConnection(PantryConnection);
            try
            {
                conn2.Open();
                string sql = "IF OBJECT_ID('GroceryItems', 'U') IS NULL " +
                             "CREATE TABLE GroceryItems (" +
                             "Id INT IDENTITY(1,1) PRIMARY KEY, " +
                             "Name NVARCHAR(100) NOT NULL, " +
                             "Quantity INT NOT NULL, " +
                             "ExpirationDate DATE NOT NULL)";
                SqlCommand cmd2 = new SqlCommand(sql, conn2);
                cmd2.ExecuteNonQuery();
            }
            finally
            {
                conn2.Close();
            }
        }

        // Get all items (or only those matching the search text)
        public static List<GroceryItem> GetItems(string search)
        {
            List<GroceryItem> items = new List<GroceryItem>();

            SqlConnection conn = new SqlConnection(PantryConnection);
            try
            {
                conn.Open();
                string sql = "SELECT Id, Name, Quantity, ExpirationDate FROM GroceryItems " +
                             "WHERE Name LIKE @Search ORDER BY ExpirationDate";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Search", "%" + search + "%");

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    GroceryItem item = new GroceryItem();
                    item.Id = reader.GetInt32(0);
                    item.Name = reader.GetString(1);
                    item.Quantity = reader.GetInt32(2);
                    item.ExpirationDate = reader.GetDateTime(3);
                    items.Add(item);
                }
                reader.Close();
            }
            finally
            {
                conn.Close();
            }

            return items;
        }

        public static void AddItem(GroceryItem item)
        {
            SqlConnection conn = new SqlConnection(PantryConnection);
            try
            {
                conn.Open();
                string sql = "INSERT INTO GroceryItems (Name, Quantity, ExpirationDate) " +
                             "VALUES (@Name, @Quantity, @ExpirationDate)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Name", item.Name);
                cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                cmd.Parameters.AddWithValue("@ExpirationDate", item.ExpirationDate.Date);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
        }

        public static void UpdateItem(GroceryItem item)
        {
            SqlConnection conn = new SqlConnection(PantryConnection);
            try
            {
                conn.Open();
                string sql = "UPDATE GroceryItems SET Name = @Name, Quantity = @Quantity, " +
                             "ExpirationDate = @ExpirationDate WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Name", item.Name);
                cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                cmd.Parameters.AddWithValue("@ExpirationDate", item.ExpirationDate.Date);
                cmd.Parameters.AddWithValue("@Id", item.Id);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
        }

        public static void DeleteItem(int id)
        {
            SqlConnection conn = new SqlConnection(PantryConnection);
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM GroceryItems WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
        }
    }
}
