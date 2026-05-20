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
    public partial class CartForm : Form
    {
        DashboardForm dashboard;

        string connectionString =
            "Data Source=shopping.db;Version=3;";
        public CartForm(DashboardForm dash)
        {
            InitializeComponent();

            dashboard = dash;

            LoadCart();
        }
        private void LoadCart()
        {
            SQLiteConnection connection =
                new SQLiteConnection(connectionString);

            connection.Open();

            string query =
                "SELECT * FROM Cart";

            SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(query, connection);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            dgvCart.DataSource = table;

            connection.Close();

            CalculateGrandTotal();
        }
        private void CalculateGrandTotal()
        {
            double grandTotal = 0;

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (row.Cells["Total"].Value != null)
                {
                    grandTotal +=
                        Convert.ToDouble(
                            row.Cells["Total"].Value);
                }
            }

            txtGrandTotal.Text =
                grandTotal.ToString();
        }

        private void CartForm_Load(object sender, EventArgs e)
        {
            LoadCart();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int id =
                Convert.ToInt32(
                dgvCart.CurrentRow.Cells["CartID"].Value);

            SQLiteConnection connection =
                new SQLiteConnection(connectionString);

            connection.Open();

            string query =
                "DELETE FROM Cart WHERE CartID=@id";

            SQLiteCommand cmd =
                new SQLiteCommand(query, connection);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();

            connection.Close();

            MessageBox.Show("Item Removed");

            LoadCart();
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            SQLiteConnection connection =
                new SQLiteConnection(connectionString);

            connection.Open();

            string query =
                "DELETE FROM Cart";

            SQLiteCommand cmd =
                new SQLiteCommand(query, connection);

            cmd.ExecuteNonQuery();

            connection.Close();

            MessageBox.Show("Cart Cleared");

            LoadCart();
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
           
            SQLiteConnection connection =
                new SQLiteConnection(connectionString);

            connection.Open();

            string query = "DELETE FROM Cart";

            SQLiteCommand cmd =
                new SQLiteCommand(query, connection);

            cmd.ExecuteNonQuery();

            connection.Close();

            MessageBox.Show("Checkout Successful");

            LoadCart();

            CalculateGrandTotal();

            dashboard.LoadDashboardData();
        }
    }
}
