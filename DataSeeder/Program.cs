using System.Data;
using Microsoft.Data.SqlClient;

class Program
{
    static string connectionString = "Server=localhost\\MSSQLSERVER01;Database=IKF_Assignment_DB;Trusted_Connection=True;TrustServerCertificate=True;";

    static void Main(string[] args)
    {
        Console.WriteLine("Generating 500,000 records...");
        var dataTable = new DataTable();
        dataTable.Columns.Add("Name", typeof(string));
        dataTable.Columns.Add("Description", typeof(string));
        dataTable.Columns.Add("Category", typeof(string));
        dataTable.Columns.Add("CreatedAt", typeof(DateTime));

        var random = new Random();
        string[] categories = { "Electronics", "Books", "Clothing", "Home", "Garden", "Toys", "Sports", "Automotive" };

        for (int i = 0; i < 500000; i++)
        {
            string category = (i % 3 == 0) ? "Electronics" : categories[random.Next(categories.Length)];
            dataTable.Rows.Add($"Item {i}", $"Desc {i}", category, DateTime.UtcNow.AddDays(-random.Next(0, 365)));
        }

        using (var bulk = new SqlBulkCopy(connectionString))
        {
            bulk.DestinationTableName = "Items";
            bulk.BulkCopyTimeout = 0;
            bulk.WriteToServer(dataTable);
        }
        Console.WriteLine("Done!");
    }
}