using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CW2
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            string connectionString = config.GetConnectionString("DefaultConnection");

            var connection = new SqlConnection(connectionString);

            await connection.OpenAsync();
            Console.WriteLine("Connected!");

            string createTableSql = @"
                CREATE TABLE Products (
                    Id INT PRIMARY KEY IDENTITY,
                    Name NVARCHAR(100) NOT NULL,
                    Price DECIMAL(10,2) NOT NULL,
                    Stock INT NOT NULL DEFAULT 0
                );
                CREATE TABLE Orders (
                    Id INT PRIMARY KEY IDENTITY,
                    ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(Id),
                    Quantity INT NOT NULL,
                    OrderDate DATETIME DEFAULT GETDATE()
                );";

            using var cmd = new SqlCommand(createTableSql, connection);
            await cmd.ExecuteNonQueryAsync();
            Console.WriteLine("Tables created");


            string insertSql = @"
                INSERT INTO Products (Name, Price, Stock) VALUES
                ('Keyboard', 850.00, 20),
                ('Mouse', 350.00, 35),
                ('Monitor', 7200.00, 8);

                INSERT INTO Orders (ProductId, Quantity) VALUES
                (1, 2),
                (2, 5),
                (3, 1);";

            using var insertCmd = new SqlCommand(insertSql, connection);
            await insertCmd.ExecuteNonQueryAsync();
            Console.WriteLine("Data added");


            string query1 = "SELECT Name, Price, Stock FROM Products WHERE Price > 500 ORDER BY Price DESC";
            using var cmd1 = new SqlCommand(query1, connection);
            using var reader1 = await cmd1.ExecuteReaderAsync();
            Console.WriteLine("\nProducts expensive than 500:");
            while (await reader1.ReadAsync())
            {
                Console.WriteLine($" {reader1["Name"]} — {reader1["Price"]} грн (залишок:{ reader1["Stock"]})");
            }
            reader1.Close();


            string query2 = @"
                SELECT p.Name, o.Quantity, o.OrderDate
                FROM Orders o
                JOIN Products p ON p.Id = o.ProductId
                ORDER BY o.OrderDate DESC";
            using var cmd2 = new SqlCommand(query2, connection);
            using var reader2 = await cmd2.ExecuteReaderAsync();
            Console.WriteLine("\nOrder:");
            while (await reader2.ReadAsync())
            {
                Console.WriteLine($" {reader2["Name"]} — {reader2["Quantity"]} шт.({ reader2["OrderDate"]:dd.MM.yyyy})");
            }
        }
    }
}
