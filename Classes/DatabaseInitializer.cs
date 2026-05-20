using System.Data.SQLite;
using BCrypt.Net;

namespace OnlineShoppingCartSystem.Classes
{
    internal class DatabaseInitializer
    {
        public static void InitializeDatabase()
        {
            string connectionString =
            @"Data Source=shopping.db;
    Version=3;
    Journal Mode=WAL;
    Pooling=True;
    BusyTimeout=5000;";

            using (SQLiteConnection conn =
                new SQLiteConnection(connectionString))
            {
                conn.Open();

                string usersTable = @"
        CREATE TABLE IF NOT EXISTS Users(
            UserID INTEGER PRIMARY KEY AUTOINCREMENT,
            Username TEXT,
            Password TEXT,
            Role TEXT
        );";

                string productsTable = @"
        CREATE TABLE IF NOT EXISTS Products(
            ProductID INTEGER PRIMARY KEY AUTOINCREMENT,
            ProductName TEXT NOT NULL,
            Price REAL NOT NULL,
            Category TEXT,
            Quantity INTEGER,
            Description TEXT
        );";

                string cartTable = @"
        CREATE TABLE IF NOT EXISTS Cart(
            CartID INTEGER PRIMARY KEY AUTOINCREMENT,
            ProductName TEXT,
            Price REAL,
            Quantity INTEGER,
            Total REAL
        );";

                using (SQLiteCommand cmd =
                    new SQLiteCommand(usersTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd =
                    new SQLiteCommand(productsTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd =
                    new SQLiteCommand(cartTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                string hashedPassword =
                    BCrypt.Net.BCrypt.HashPassword("1234");

                string insertAdmin = @"
        INSERT INTO Users (Username, Password, Role)

        SELECT @username, @password, @role

        WHERE NOT EXISTS(
            SELECT 1 FROM Users
            WHERE Username='admin'
        );";

                using (SQLiteCommand adminCmd =
                    new SQLiteCommand(insertAdmin, conn))
                {
                    adminCmd.Parameters.AddWithValue(
                        "@username", "admin");

                    adminCmd.Parameters.AddWithValue(
                        "@password", hashedPassword);

                    adminCmd.Parameters.AddWithValue(
                        "@role", "Admin");

                    adminCmd.ExecuteNonQuery();
                }

                conn.Close();
            }
        }
    }
}