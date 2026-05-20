using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using OnlineShoppingCartSystem.Classes;

namespace OnlineShoppingCartSystem.Forms
{
    public partial class ProductsForm : Form
    {
        DashboardForm dashboard;

        string connectionString =
            "Data Source=shopping.db;Version=3;BusyTimeout=5000;";
        public ProductsForm(DashboardForm dash)
        {
            InitializeComponent();

            dashboard = dash;

            LoadProducts();
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
        }
        private void LoadProducts()
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn =
                new SQLiteConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Products";

                using (SQLiteCommand cmd =
                    new SQLiteCommand(query, conn))
                {
                    using (SQLiteDataAdapter adapter =
                        new SQLiteDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }

                    conn.Close();
           
            }
                dgvProducts.DataSource = dt;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SQLiteConnection conn =
                    new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query =
                    @"INSERT INTO Products
            (ProductName, Price, Quantity, Category, Description)
            VALUES
            (@name, @price, @quantity, @category, @description)";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@name", txtProductName.Text);

                        cmd.Parameters.AddWithValue(
                            "@price", txtPrice.Text);

                        cmd.Parameters.AddWithValue(
                            "@quantity", txtQuantity.Text);

                        cmd.Parameters.AddWithValue(
                            "@category", txtCategory.Text);

                        cmd.Parameters.AddWithValue(
                            "@description", txtDescription.Text);

                        cmd.ExecuteNonQuery();
                    }

                    conn.Close();
                }

                MessageBox.Show("Product Added Successfully");

                System.Threading.Thread.Sleep(500);

                LoadProducts();

                dashboard.LoadDashboardData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtProductName.Text =
        dgvProducts.CurrentRow.Cells["ProductName"].Value.ToString();

            txtPrice.Text =
                dgvProducts.CurrentRow.Cells["Price"].Value.ToString();

            txtQuantity.Text =
                dgvProducts.CurrentRow.Cells["Quantity"].Value.ToString();

            txtCategory.Text =
                dgvProducts.CurrentRow.Cells["Category"].Value.ToString();

            txtDescription.Text =
                dgvProducts.CurrentRow.Cells["Description"].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            int id =
            Convert.ToInt32(
                dgvProducts.CurrentRow.Cells["ProductID"].Value);

            SQLiteConnection connection =
              new SQLiteConnection(connectionString);

            connection.Open();

            string query =
            "UPDATE Products SET " +
            "ProductName=@name, " +
            "Price=@price, " +
            "Quantity=@quantity, " +
            "Category=@category, " +
            "Description=@description " +
            "WHERE ProductID=@id";

            SQLiteCommand cmd =
                new SQLiteCommand(query, connection);

            cmd.Parameters.AddWithValue("@name", txtProductName.Text);
            cmd.Parameters.AddWithValue("@price", txtPrice.Text);
            cmd.Parameters.AddWithValue("@quantity", txtQuantity.Text);
            cmd.Parameters.AddWithValue("@category", txtCategory.Text);
            cmd.Parameters.AddWithValue("@description", txtDescription.Text);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();

            connection.Close();

            MessageBox.Show("Product Updated");

            LoadProducts();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id =
            Convert.ToInt32(
                dgvProducts.CurrentRow.Cells["ProductID"].Value);

            SQLiteConnection connection =
                new SQLiteConnection(connectionString);

            connection.Open();

            string query =
                "DELETE FROM Products WHERE ProductID=@id";

            SQLiteCommand cmd =
                new SQLiteCommand(query, connection);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();

            connection.Close();

            MessageBox.Show("Product Deleted");

            LoadProducts();

            dashboard.LoadDashboardData();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtProductName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtCategory.Clear();
            txtDescription.Clear();
        }
    }    
    
}
