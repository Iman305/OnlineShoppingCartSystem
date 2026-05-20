using BCrypt.Net;
using OnlineShoppingCartSystem.Classes;
using OnlineShoppingCartSystem.Forms;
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

namespace OnlineShoppingCartSystem
{
    public partial class LoginForm : Form
    {
        DatabaseHelper db = 
            new DatabaseHelper();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username =
        txtUsername.Text;

            string password =
                txtPassword.Text;

            if (username == "" ||
               password == "")
            {
                MessageBox.Show(
                    "Please fill all fields"
                );

                return;
            }

            using (SQLiteConnection conn =
                db.GetConnection())
            {
                conn.Open();

                string query =
                @"SELECT * FROM Users
        WHERE Username=@username";

                SQLiteCommand cmd =
                    new SQLiteCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@username", username);

                SQLiteDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    string storedPassword =
                        reader["Password"].ToString();

                    bool isPasswordCorrect =
                        BCrypt.Net.BCrypt.Verify(
                            password,
                            storedPassword);

                    if (isPasswordCorrect)
                    {
                        MessageBox.Show(
                            "Login Successful"
                        );

                        DashboardForm dashboard =
                            new DashboardForm();

                        dashboard.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Invalid Password"
                        );
                    }
                }
                else
                {
                    MessageBox.Show(
                        "User Not Found"
                    );
                }
            }
        }
    }
}
