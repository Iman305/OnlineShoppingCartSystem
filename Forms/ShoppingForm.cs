using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineShoppingCartSystem.Forms
{
    public partial class ShoppingForm : Form
    {
        DashboardForm dashboard;

        string connectionString =
            "Data Source=shopping.db;Version=3;";
        public ShoppingForm(DashboardForm dash)
        {
            InitializeComponent();

            dashboard = dash;

            LoadProducts();
        }
        private void LoadProducts()
        {
            SQLiteConnection connection =
                new SQLiteConnection(connectionString);

            connection.Open();

            string query =
                "SELECT * FROM Products";

            SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(query, connection);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            dgvShopping.DataSource = table;

            dgvShopping.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

            connection.Close();
        }

        private void ShoppingForm_Load(object sender, EventArgs e)
        {

        }

        private void dgvShopping_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvShopping_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtProductName.Text =
              dgvShopping.CurrentRow
              .Cells["ProductName"]
              .Value.ToString();

            txtPrice.Text =
                dgvShopping.CurrentRow
                .Cells["Price"]
                .Value.ToString();
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            double price =
                Convert.ToDouble(txtPrice.Text);

            int quantity =
                Convert.ToInt32(numQuantity.Value);

            double total =
                price * quantity;

            SQLiteConnection connection =
                new SQLiteConnection(connectionString);

            connection.Open();

            string query =
                "INSERT INTO Cart " +
                "(ProductName, Price, Quantity, Total) " +
                "VALUES " +
                "(@name, @price, @quantity, @total)";

            SQLiteCommand cmd =
                new SQLiteCommand(query, connection);

            cmd.Parameters.AddWithValue(
                "@name",
                txtProductName.Text);

            cmd.Parameters.AddWithValue(
                "@price",
                price);

            cmd.Parameters.AddWithValue(
                "@quantity",
                quantity);

            cmd.Parameters.AddWithValue(
                "@total",
                total);

            cmd.ExecuteNonQuery();

            connection.Close();

            MessageBox.Show("Added To Cart");

            dashboard.LoadDashboardData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SQLiteConnection connection =
                new SQLiteConnection(connectionString);

            connection.Open();

            string query =
                "SELECT * FROM Products " +
                "WHERE ProductName LIKE @search";

            SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(query, connection);

            adapter.SelectCommand.Parameters
                .AddWithValue(
                "@search",
                "%" + txtSearch.Text + "%");

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            dgvShopping.DataSource = table;

            connection.Close();
        }
    }
}
