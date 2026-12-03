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
using System.Configuration;
using System.Data.SqlClient;
using DBAccess;
using ExcelLibrary.CompoundDocumentFormat;
using ExcelLibrary.SpreadSheet;
using ExcelLibrary;

namespace DVTA
{
    public partial class Main : Form
    {
        DataTable expensesTable;

        /// <summary>
        /// Initializes a new instance of the <see cref="Main"/> form and verifies the logged-in user state from the Windows Registry.
        /// Inputs: none.
        /// </summary>
        /// <returns>None (constructor); initializes the form instance or redirects to <see cref="Login"/> if not logged in.</returns>
        public Main()
        {
            InitializeComponent();
            string loggedInUser, loggedInValue;
            Microsoft.Win32.RegistryKey registryKey;
            registryKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("dvta");

            loggedInUser = (string)registryKey.GetValue("username", "null");

            loggedInValue = (string)registryKey.GetValue("isLoggedIn", "null");

            if (loggedInUser == "null" || loggedInValue == "false")
            {
                this.Hide();
                Login loginForm = new Login();
                loginForm.ShowDialog();
                this.Close();
                Application.Exit();
            }
            else
            {
                userLoggedIn.Text = loggedInUser;
            }

            registryKey.Close();
        }

        private void Form1_Load(object sender, EventArgs eventArgs)
        {

        }

        private void label1_Click(object sender, EventArgs eventArgs)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs eventArgs)
        {

        }

        private void logoutButton_Click(object sender, EventArgs eventArgs)
        {
            Microsoft.Win32.RegistryKey registryKey;
            registryKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("dvta");

            registryKey.SetValue("username", "null");
            registryKey.SetValue("password", "null");
            registryKey.SetValue("email", "null");
            registryKey.SetValue("isLoggedIn", "false");
            registryKey.Close();

            this.Hide();
            Login loginForm = new Login();
            loginForm.ShowDialog();

            return;
        }

        private void userLoggedIn_Click(object sender, EventArgs eventArgs)
        {

        }

        private void viewProfileButton_Click(object sender, EventArgs eventArgs)
        {
            Microsoft.Win32.RegistryKey registryKey;
            registryKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("dvta");

            String username = (string)registryKey.GetValue("username", null);
            String email = (string)registryKey.GetValue("email", null);
            MessageBox.Show("Username: " + username + "\n" + "Email ID: " + email);
        }

        private void addExpensesButton_Click(object sender, EventArgs eventArgs)
        {
            addExpenses addExpensesForm = new addExpenses();
            addExpensesForm.ShowDialog();
        }

        private void tableLayoutPanel1_Paint_1(object sender, PaintEventArgs eventArgs)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs eventArgs)
        {

        }

        private void viewExpensesButton_Click(object sender, EventArgs eventArgs)
        {
            DBAccessClass databaseAccess = new DBAccessClass();

            databaseAccess.openConnection();

            Microsoft.Win32.RegistryKey registryKey;
            registryKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("dvta");

            String email = (string)registryKey.GetValue("email", "null");

            expensesTable = databaseAccess.viewExpenses(email);

            dataGridView1.DataSource = expensesTable;

            databaseAccess.closeConnection();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs eventArgs)
        {

        }

        private void clearExpensesButton_Click(object sender, EventArgs eventArgs)
        {
            DialogResult dialogResult = MessageBox.Show("Do you want to clear all your expenses?", "Caution", MessageBoxButtons.YesNo);

            if (dialogResult == DialogResult.Yes)
            {
                DBAccessClass databaseAccess = new DBAccessClass();
                databaseAccess.openConnection();

                Microsoft.Win32.RegistryKey registryKey;
                registryKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("dvta");

                String email = (string)registryKey.GetValue("email", "null");

                if (databaseAccess.clearExpenses(email))
                {
                    MessageBox.Show("Success");
                }
                else
                {
                    MessageBox.Show("Failed");
                }

                databaseAccess.closeConnection();
            }
            else
            {
                Console.WriteLine("User chose not to clear the expenses");
            }
        }

        private void exportExcelButton_Click(object sender, EventArgs eventArgs)
        {
            // export expenses to CSV file
            try
            {
                string downloadPath = Environment.GetEnvironmentVariable("USERPROFILE") + @"\" + "Downloads";

                expensesTable.WriteToCsvFile(downloadPath + "\\" + "expenses.csv");

                MessageBox.Show("Success!  Check your Downloads folder");
            }
            catch (Exception exportException)
            {
                MessageBox.Show("Click View Expenses before doing this");
                Console.WriteLine(exportException);
            }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs eventArgs)
        {

        }
    }
}
