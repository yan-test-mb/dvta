// Copyright (c) 2026 Cass

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Security.Cryptography;
using System.Data.SqlClient;
using System.Data;


namespace DBAccess
{
    public class DBAccessClass
    {
        String decryptedDatabasePassword;
        SqlConnection connection;

        /// <summary>
        /// Decrypts the database password stored in application settings using AES-256-CBC.
        /// Inputs: none (reads DBPASSWORD, AESKEY, and IV from application settings).
        /// </summary>
        /// <returns>The decrypted database password as a <see cref="String"/>.</returns>
        public String decryptPassword()
        {
            String databasePassword = System.Configuration.ConfigurationManager.AppSettings["DBPASSWORD"].ToString();
            String aesKey = System.Configuration.ConfigurationManager.AppSettings["AESKEY"].ToString();
            String initializationVector = System.Configuration.ConfigurationManager.AppSettings["IV"].ToString();

            byte[] encryptedBytes = Convert.FromBase64String(databasePassword);

            AesCryptoServiceProvider aesProvider = new AesCryptoServiceProvider();

            aesProvider.BlockSize = 128;
            aesProvider.KeySize = 256;
            aesProvider.Key = System.Text.ASCIIEncoding.ASCII.GetBytes(aesKey);
            aesProvider.IV = System.Text.ASCIIEncoding.ASCII.GetBytes(initializationVector);
            aesProvider.Padding = PaddingMode.PKCS7;
            aesProvider.Mode = CipherMode.CBC;
            ICryptoTransform decryptor = aesProvider.CreateDecryptor(aesProvider.Key, aesProvider.IV);
            byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
            decryptedDatabasePassword = System.Text.ASCIIEncoding.ASCII.GetString(decryptedBytes);

            // checking if password is successfully decrypted
            Console.WriteLine(decryptedDatabasePassword);

            return decryptedDatabasePassword;
        }

        /// <summary>
        /// Opens a SQL Server database connection using settings from application configuration.
        /// Inputs: none (reads DBSERVER, DBNAME, and DBUSERNAME from application settings).
        /// </summary>
        /// <returns>None (<c>void</c>); opens the internal <see cref="SqlConnection"/>.</returns>
        public void openConnection()
        {
            String databaseServer = System.Configuration.ConfigurationManager.AppSettings["DBSERVER"].ToString();
            String databaseName = System.Configuration.ConfigurationManager.AppSettings["DBNAME"].ToString();
            String databaseUsername = System.Configuration.ConfigurationManager.AppSettings["DBUSERNAME"].ToString();

            String databasePassword = decryptPassword();

            Console.WriteLine("Decrypted dbpasword: " + databasePassword);

            String connectionString = "Data Source = " + databaseServer + "; Initial Catalog=" + databaseName + "; User Id=" + databaseUsername + "; Password=" + databasePassword + ";Integrated Security=false";

            Console.WriteLine(connectionString);

            connection = new SqlConnection();
            connection.ConnectionString = connectionString;
            connection.Open();
        }

        /// <summary>
        /// Queries the users table to validate a user's login credentials.
        /// </summary>
        /// <param name="clientUsername">The username supplied by the client.</param>
        /// <param name="clientPassword">The password supplied by the client.</param>
        /// <returns>A <see cref="SqlDataReader"/> containing matching user records.</returns>
        public SqlDataReader checkLogin(String clientUsername, String clientPassword)
        {
            String username = clientUsername;
            String password = clientPassword;

            String sqlQuery = "SELECT * FROM users where username='" + username + "' and password='" + password + "'";
            Console.WriteLine(sqlQuery);

            SqlCommand sqlCommand = new SqlCommand(sqlQuery, connection);

            SqlDataReader dataReader = sqlCommand.ExecuteReader();

            return dataReader;
        }

        /// <summary>
        /// Registers a new non-admin user in the users table.
        /// </summary>
        /// <param name="clientUsername">The username for the new account.</param>
        /// <param name="clientPassword">The password for the new account.</param>
        /// <param name="clientEmailAddress">The email address for the new account.</param>
        /// <returns><c>true</c> if the user record was inserted successfully; otherwise, <c>false</c>.</returns>
        public bool RegisterUser(String clientUsername, String clientPassword, String clientEmailAddress)
        {
            bool output = false;
            int isAdmin = 0;
            string sqlQuery = "insert into users values('" + clientUsername + "','" + clientPassword + "','" + clientEmailAddress + "','" + isAdmin + "')";
            SqlCommand sqlCommand = new SqlCommand(sqlQuery, connection);

            try
            {
                sqlCommand.ExecuteNonQuery();
                output = true;
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
            }

            return output;
        }

        /// <summary>
        /// Inserts a new expense record into the expenses table.
        /// </summary>
        /// <param name="expenseDate">The date of the expense.</param>
        /// <param name="expenseItem">The category or name of the expense item.</param>
        /// <param name="expensePrice">The price of the expense.</param>
        /// <param name="userEmail">The email address of the user who owns the expense.</param>
        /// <param name="expenseTime">The time the expense was recorded.</param>
        /// <returns><c>true</c> if the expense was inserted successfully; otherwise, <c>false</c>.</returns>
        public bool addExpenses(String expenseDate, String expenseItem, String expensePrice, String userEmail, String expenseTime)
        {
            bool output = false;
            string sqlQuery = "insert into expenses values('" + userEmail + "','" + expenseItem + "','" + expensePrice + "','" + expenseDate + "','" + expenseTime + "')";
            SqlCommand sqlCommand = new SqlCommand(sqlQuery, connection);

            try
            {
                sqlCommand.ExecuteNonQuery();
                output = true;
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
            }

            return output;
        }

        /// <summary>
        /// Retrieves all expenses belonging to a specific user.
        /// </summary>
        /// <param name="emailAddress">The email address of the user whose expenses are queried.</param>
        /// <returns>A <see cref="DataTable"/> containing the item, price, date, and time of each matching expense.</returns>
        public DataTable viewExpenses(String emailAddress)
        {
            SqlCommand sqlCommand = new SqlCommand("select item, price, date,time from expenses where email='" + emailAddress + "'", connection);

            SqlDataReader dataReader = sqlCommand.ExecuteReader();

            DataTable expensesTable = new DataTable();

            expensesTable.Load(dataReader);

            return expensesTable;
        }

        /// <summary>
        /// Retrieves all expense records across all users.
        /// Inputs: none.
        /// </summary>
        /// <returns>A <see cref="DataTable"/> containing all rows and columns from the expenses table.</returns>
        public DataTable getExpensesOfAll()
        {
            SqlCommand sqlCommand = new SqlCommand("select * from expenses", connection);

            SqlDataReader dataReader = sqlCommand.ExecuteReader();

            DataTable expensesTable = new DataTable();

            expensesTable.Load(dataReader);

            return expensesTable;
        }

        /// <summary>
        /// Deletes all expense records belonging to a specific user.
        /// </summary>
        /// <param name="emailAddress">The email address of the user whose expenses should be deleted.</param>
        /// <returns><c>true</c> if the delete command succeeded; otherwise, <c>false</c>.</returns>
        public bool clearExpenses(String emailAddress)
        {
            bool output = false;
            String sqlQuery = "DELETE FROM expenses where email='" + emailAddress + "'";
            SqlCommand sqlCommand = new SqlCommand(sqlQuery, connection);

            try
            {
                sqlCommand.ExecuteNonQuery();
                output = true;
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
            }

            return output;
        }

        /// <summary>
        /// Closes the active SQL Server database connection.
        /// Inputs: none.
        /// </summary>
        /// <returns>None (<c>void</c>); closes the internal <see cref="SqlConnection"/>.</returns>
        public void closeConnection()
        {
            connection.Close();
        }
    }
}
