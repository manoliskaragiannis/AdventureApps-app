using System;
using Microsoft.Data.SqlClient;

namespace CleanAdventureApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=.\\SQLEXPRESS; Database=AdventureWorks2019; Integrated Security=True; TrustServerCertificate=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    Console.WriteLine("✅ Επιτυχής σύνδεση με την AdventureWorks!");

                    string query = "INSERT INTO Production.ProductCategory (Name) VALUES (@NewName);";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NewName", "Ηλεκτρονικά");

                        Console.WriteLine("Προσπάθεια εισαγωγής νέας κατηγορίας...");

                        int rowsAffected = command.ExecuteNonQuery();
                        
                        if (rowsAffected > 0)
                        {
                            Console.WriteLine("🚀 Η νέα κατηγορία προστέθηκε με επιτυχία!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Σφάλμα: " + ex.Message);
                }
            }
        }
    }
}
