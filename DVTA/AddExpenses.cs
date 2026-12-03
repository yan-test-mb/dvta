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
using DBAccess;

namespace DVTA
{
    public partial class addExpenses : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="addExpenses"/> form and its UI controls.
        /// Inputs: none.
        /// </summary>
        /// <returns>None (constructor); initializes the form instance.</returns>
        public addExpenses()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs eventArgs)
        {

        }

        private void textDate_ValueChanged(object sender, EventArgs eventArgs)
        {

        }

        private void saveButton_Click(object sender, EventArgs eventArgs)
        {
            Microsoft.Win32.RegistryKey registryKey;
            registryKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("dvta");

            String email = (string)registryKey.GetValue("email", "null");

            String expenseDate = textDate.Text.Trim();
            String item = textItem.Text.Trim();
            String price = textPrice.Text.Trim();
            DateTime now = DateTime.Now;
            String time = now.ToString("T");

            if (expenseDate == string.Empty || item == string.Empty || price == string.Empty || email == string.Empty || time == string.Empty)
            {
                MessageBox.Show("Please enter all the fields!");
                return;
            }
            else
            {
                DBAccessClass databaseAccess = new DBAccessClass();

                databaseAccess.openConnection();

                // Read system time and insert it into the database
                if (databaseAccess.addExpenses(expenseDate, item, price, email, time))
                {
                    textDate.Text = "";
                    textItem.Text = "";
                    textPrice.Text = "";
                    time = "";

                    MessageBox.Show("Data saved succesfully");
                }
                else
                {
                    MessageBox.Show("Failed");
                }

                databaseAccess.closeConnection();
            }
        }

        /// <summary>
        /// Gets or sets the selected expense date string.
        /// </summary>
        public string ExpenseDate { get; set; }

        private void Cancel_Click(object sender, EventArgs eventArgs)
        {
            this.Hide();
        }

        private void textPrice_TextChanged(object sender, EventArgs eventArgs)
        {

        }
    }
}
