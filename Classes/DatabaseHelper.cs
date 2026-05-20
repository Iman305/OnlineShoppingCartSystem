using System.Data.SQLite;

namespace OnlineShoppingCartSystem.Classes
{
    internal class DatabaseHelper
    {
        private string connectionString =
            "Data Source=shopping.db;Version=3;";

        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}