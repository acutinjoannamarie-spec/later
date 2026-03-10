using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp19
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
             string Username = txtUsername.Text.Trim();
            string Password = txtPassword.Text.Trim();
            DBConnect dB = new DBConnect();

            try
            {
                dB.Open();
                string query = "SELECT COUNT(*) FROM student_list where Username=@UsernameValue and Password=@PasswordValue";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, dB.Connection);
                cmd.Parameters.AddWithValue("@UsernameValue", Username);
                cmd.Parameters.AddWithValue("@PasswordValue", Password);
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 0)
                {
                    MessageBox.Show("Wrong Username or Password");
                }

                else
                {
                    MessageBox.Show("Loging Successsfully!");
                    new dashboard().Show();
                    this.Hide();
                }
            }
            catch
            {
                MessageBox.Show("Something went wrong!");

            }
            finally
            {
                dB.Close();
            }
        }
    }
}
