// Copyright (c) 2026 Cass

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using DBAccess;
using System.Configuration;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;

namespace DVTA
{
    public partial class Login : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Login"/> form, checks debugger attachment, and updates server configuration controls.
        /// Inputs: none.
        /// </summary>
        /// <returns>None (constructor); initializes the form instance.</returns>
        public Login()
        {
            InitializeComponent();

            if (IsBeingDebugged())
            {
                System.Environment.Exit(1);
            }

            if (isServerConfigured())
            {
                MessageBox.Show("This application is usable only after configuring the server");
            }
            else
            {
                configureServerButton.Enabled = false;
            }
        }

        private bool isServerConfigured()
        {
            return false;
        }

        private bool IsBeingDebugged()
        {
            if (System.Diagnostics.Debugger.IsAttached)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void label1_Click(object sender, EventArgs eventArgs)
        {

        }

        private void loginButton_Click(object sender, EventArgs eventArgs)
        {
            String username = loginUsernameTextBox.Text.Trim();
            String password = loginPasswordTextBox.Text.Trim();
            if (username == string.Empty || password == string.Empty)
            {
                MessageBox.Show("Please enter all the fields!");
                return;
            }

            DBAccessClass databaseAccess = new DBAccessClass();

            databaseAccess.openConnection();

            SqlDataReader loginReader = databaseAccess.checkLogin(username, password);
            if (loginReader.HasRows)
            {
                String user;
                String userPassword;
                String email;
                int isAdmin = 0;

                while (loginReader.Read())
                {
                    user = loginReader.GetString(1);
                    userPassword = loginReader.GetString(2);
                    email = loginReader.GetString(3);
                    isAdmin = (int)loginReader.GetValue(4);

                    if (user != "admin")
                    {
                        Microsoft.Win32.RegistryKey registryKey;
                        registryKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("dvta");
                        registryKey.SetValue("username", user);
                        registryKey.SetValue("password", userPassword);
                        registryKey.SetValue("email", email);
                        registryKey.SetValue("isLoggedIn", "true");
                        registryKey.Close();
                    }
                }
                loginUsernameTextBox.Text = "";
                loginPasswordTextBox.Text = "";

                // redirecting to main screen
                if (isAdmin != 1)
                {
                    this.Close();
                    Main mainForm = new Main();
                    mainForm.ShowDialog();
                    Application.Exit();
                }
                else
                {
                    this.Hide();
                    Admin adminForm = new Admin();
                    adminForm.ShowDialog();
                    Application.Exit();
                }

                return;
            }
            else
            {
                MessageBox.Show("Invalid Login");
                loginUsernameTextBox.Text = "";
                loginPasswordTextBox.Text = "";
            }
            databaseAccess.closeConnection();
        }

        private void textBox1_TextChanged(object sender, EventArgs eventArgs)
        {

        }

        private void registerButton_Click(object sender, EventArgs eventArgs)
        {
            this.Hide();
            Register registerForm = new Register();
            registerForm.ShowDialog();
            Application.Exit();
        }

        private void Login_Load(object sender, EventArgs eventArgs)
        {

        }

        private void button1_Click(object sender, EventArgs eventArgs)
        {
            string serverAddress = serverAddressTextBox.Text;
            string databaseServer = serverAddress + "\\SQLEXPRESS";

            var configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            // update database server
            var databaseServerEntry = configuration.AppSettings.Settings["DBSERVER"];
            if (databaseServerEntry == null)
                configuration.AppSettings.Settings.Add("DBSERVER", databaseServer);
            else
                configuration.AppSettings.Settings["DBSERVER"].Value = databaseServer;

            // update FTP server
            var ftpServerEntry = configuration.AppSettings.Settings["FTPSERVER"];
            if (ftpServerEntry == null)
                configuration.AppSettings.Settings.Add("FTPSERVER", serverAddress);
            else
                configuration.AppSettings.Settings["FTPSERVER"].Value = serverAddress;

            configuration.Save(ConfigurationSaveMode.Modified);
            serverAddressTextBox.Text = "";
            MessageBox.Show("Server successfully configured");
        }

        private void textBox1_TextChanged_1(object sender, EventArgs eventArgs)
        {

        }
    }
}
