using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OnlineShoppingCartSystem.Forms;
using System.Data.SQLite;

namespace OnlineShoppingCartSystem.Forms
{
    public partial class DashboardForm : Form
    {
        string connectionString =
    "Data Source=shopping.db;Version=3;";

        public DashboardForm()
        {
            InitializeComponent();
        }
        public void LoadDashboardData()
        {
            SQLiteConnection connection =
    new SQLiteConnection(connectionString);

            connection.Open();


            // TOTAL PRODUCTS

            string productsQuery =
                "SELECT COUNT(*) FROM Products";

            SQLiteCommand productsCmd =
                new SQLiteCommand(productsQuery, connection);

            int totalProducts =
                Convert.ToInt32(
                productsCmd.ExecuteScalar());

            lblProducts.Text =
                totalProducts.ToString();


            // TOTAL ORDERS

            string ordersQuery =
                "SELECT COUNT(*) FROM Cart";

            SQLiteCommand ordersCmd =
                new SQLiteCommand(ordersQuery, connection);

            int totalOrders =
                Convert.ToInt32(
                ordersCmd.ExecuteScalar());

            lblOrders.Text =
                totalOrders.ToString();


            // TOTAL SALES

            string salesQuery =
                "SELECT IFNULL(SUM(Total),0) FROM Cart";

            SQLiteCommand salesCmd =
                new SQLiteCommand(salesQuery, connection);

            double totalSales =
                Convert.ToDouble(
                salesCmd.ExecuteScalar());

            lblSales.Text =
                totalSales.ToString();

            connection.Close();

        }


        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardData();

        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductsForm products = new ProductsForm(this);

            products.Show();
        }

        private void btnShopping_Click(object sender, EventArgs e)
        {
            ShoppingForm shopping = new ShoppingForm(this);

            shopping.Show();
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            CartForm form =
                new CartForm(this);

            form.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to logout?",
                    "Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();

                login.Show();

                this.Hide();
            }
        }
    }
}
