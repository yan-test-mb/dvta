// Copyright (c) 2026 Cass

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.IO;
using DBAccess;

namespace DVTA
{
    public partial class Admin : Form
    {
        String ftpServer = System.Configuration.ConfigurationManager.AppSettings["FTPSERVER"].ToString();
        string downloadPath = null;
        String time;

        /// <summary>
        /// Initializes a new instance of the <see cref="Admin"/> form and its UI controls.
        /// Inputs: none.
        /// </summary>
        /// <returns>None (constructor); initializes the form instance.</returns>
        public Admin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs eventArgs)
        {

        }

        private void ftpBackupButton_Click(object sender, EventArgs eventArgs)
        {
            ftpStatusLabel.Text = "Please wait while uploading your data";

            Thread backgroundThread = new Thread(new ThreadStart(() =>
            {
                DBAccessClass databaseAccess = new DBAccessClass();

                databaseAccess.openConnection();

                DataTable expensesTable = databaseAccess.getExpensesOfAll();

                downloadPath = Path.GetTempPath();
                downloadPath = downloadPath + "ftp-";
                Console.WriteLine(downloadPath);
                expensesTable.WriteToCsvFile(downloadPath + "admin.csv");
                string uploadFileName = downloadPath + "admin.csv";
                databaseAccess.closeConnection();

                Upload("ftp://" + ftpServer, "dvta", "p@ssw0rd", uploadFileName);
                Console.WriteLine(uploadFileName);
            }));
            backgroundThread.Start();
        }

        private static void Upload(string ftpServerAddress, string userName, string password, string fileName)
        {
            using (System.Net.WebClient webClient = new System.Net.WebClient())
            {
                try
                {
                    webClient.Credentials = new System.Net.NetworkCredential(userName, password);
                    webClient.UploadFile(ftpServerAddress + "/" + new FileInfo(fileName).Name, "STOR", fileName);

                    MessageBox.Show("Success");
                    return;
                }
                catch (Exception ftpException)
                {
                    MessageBox.Show("Looks like this file already exists on the server");
                    Console.WriteLine(ftpException);
                }
            }
        }

        private void label2_Click(object sender, EventArgs eventArgs)
        {

        }

        private void Admin_Load(object sender, EventArgs eventArgs)
        {

        }
    }
}
