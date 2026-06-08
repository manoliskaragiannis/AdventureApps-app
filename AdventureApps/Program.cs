using System;
using Microsoft.Data.SqlClient; // Το σύγχρονο, σωστό πακέτο

namespace CleanAdventureApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Αν ο Server σου έχει άλλο όνομα, άλλαξε το "localhost"
            string connectionString = "Server=.\\SQLEXPRESS; Database=AdventureWorks2019; Integrated Security=True; TrustServerCertificate=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    Console.WriteLine("✅ Επιτυχής σύνδεση με την AdventureWorks!\n");


                    string query = "SELECT P.Name, PS.ProductCategoryID FROM Production.Product AS P LEFT JOIN Production.ProductSubcategory AS PS ON  P.ProductSubCategoryID = PS.ProductSubCategoryID;";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            Console.WriteLine("Λίστα Προϊόντων:");
                            Console.WriteLine("----------------");
                            
                            while (reader.Read()) 
                            {
                                string productName = reader.GetString(0);
                                string productCat = "No Category";
                                if(!reader.IsDBNull(1)){
                                    int categoryID = reader.GetInt32(1);
                                    productCat = categoryID.ToString();
                                    Console.WriteLine($"- {productName} (Κατηγορία: {productCat})");
                                }   
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Σφάλμα σύνδεσης: " + ex.Message);
                }
            }
        }
    }
}