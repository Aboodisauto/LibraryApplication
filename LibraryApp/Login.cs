using BussinessLayer;
using LibraryApp.Properties;
using LibraryApp.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class Login : Form
    {
        User _loggedUser;
        public Login()
        {
            InitializeComponent();
        }
        private User _LoginProcess()
        {
            string username = usernameTB.Text;
            string password = clsUtil.ComputeSHA256Hash(passwordTB.Text);
            return User.login(username, password);

        }
        private void _AddAdminUser()
        {
            string username = "admin";
            string password = clsUtil.ComputeSHA256Hash("admin123");
            _loggedUser = new User();
            _loggedUser.UserName = username;
            _loggedUser.Password = password;
            _loggedUser.permissions = 1;
            if(_loggedUser.Save())
            {
                MessageBox.Show("Admin user created successfully.");
            }
            else
            {
                MessageBox.Show("Failed to create admin user.");
            }
        }
        private void _ValidateInput()
        {
            if(String.IsNullOrEmpty(usernameTB.Text) || String.IsNullOrEmpty(passwordTB.Text))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }
        }
        private void Loginbtn_Click(object sender, EventArgs e)
        {
            Loginbtn.Enabled = false;
            Loginbtn.Text = "Logging in...";
            _ValidateInput();
            try
            {
            _loggedUser = _LoginProcess();
                if (_loggedUser != null)
                {
                    this.Hide();
                    Mainfrm mainForm = new Mainfrm(_loggedUser);
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid username or password. Please try again.\n If you forgot the username-password please contact your administrator.");
                    passwordTB.Clear();
                    usernameTB.Focus();
                } 
            }catch(Exception ex)
            {
                MessageBox.Show("An error occurred during login: " + ex.Message);
            }
            finally
            {
                Loginbtn.Enabled = true;
                Loginbtn.Text = "Login";
            }
        }
    }
}
