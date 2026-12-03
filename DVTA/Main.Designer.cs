// Copyright (c) 2026 Cass

namespace DVTA
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.welcome = new System.Windows.Forms.Label();
            this.userLoggedIn = new System.Windows.Forms.Label();
            this.logoutButton = new System.Windows.Forms.Button();
            this.addExpensesButton = new System.Windows.Forms.Button();
            this.viewExpensesButton = new System.Windows.Forms.Button();
            this.clearExpensesButton = new System.Windows.Forms.Button();
            this.viewProfileButton = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.exportExcelButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // welcome
            // 
            this.welcome.AutoSize = true;
            this.welcome.BackColor = System.Drawing.SystemColors.Control;
            this.welcome.Location = new System.Drawing.Point(49, 34);
            this.welcome.Name = "welcome";
            this.welcome.Size = new System.Drawing.Size(58, 13);
            this.welcome.TabIndex = 0;
            this.welcome.Text = "Welcome..";
            this.welcome.Click += new System.EventHandler(this.label1_Click);
            // 
            // userLoggedIn
            // 
            this.userLoggedIn.AutoSize = true;
            this.userLoggedIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userLoggedIn.Location = new System.Drawing.Point(113, 32);
            this.userLoggedIn.Name = "userLoggedIn";
            this.userLoggedIn.Size = new System.Drawing.Size(0, 16);
            this.userLoggedIn.TabIndex = 1;
            this.userLoggedIn.Click += new System.EventHandler(this.userLoggedIn_Click);
            // 
            // logoutButton
            // 
            this.logoutButton.Location = new System.Drawing.Point(650, 25);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Size = new System.Drawing.Size(75, 23);
            this.logoutButton.TabIndex = 2;
            this.logoutButton.Text = "Logout";
            this.logoutButton.UseVisualStyleBackColor = true;
            this.logoutButton.Click += new System.EventHandler(this.logoutButton_Click);
            // 
            // addExpensesButton
            // 
            this.addExpensesButton.Location = new System.Drawing.Point(510, 114);
            this.addExpensesButton.Name = "addExpensesButton";
            this.addExpensesButton.Size = new System.Drawing.Size(186, 23);
            this.addExpensesButton.TabIndex = 3;
            this.addExpensesButton.Text = "Add  Expenses";
            this.addExpensesButton.UseVisualStyleBackColor = true;
            this.addExpensesButton.Click += new System.EventHandler(this.addExpensesButton_Click);
            // 
            // viewExpensesButton
            // 
            this.viewExpensesButton.Location = new System.Drawing.Point(510, 162);
            this.viewExpensesButton.Name = "viewExpensesButton";
            this.viewExpensesButton.Size = new System.Drawing.Size(186, 23);
            this.viewExpensesButton.TabIndex = 4;
            this.viewExpensesButton.Text = "View Expenses";
            this.viewExpensesButton.UseVisualStyleBackColor = true;
            this.viewExpensesButton.Click += new System.EventHandler(this.viewExpensesButton_Click);
            // 
            // clearExpensesButton
            // 
            this.clearExpensesButton.Location = new System.Drawing.Point(510, 215);
            this.clearExpensesButton.Name = "clearExpensesButton";
            this.clearExpensesButton.Size = new System.Drawing.Size(186, 23);
            this.clearExpensesButton.TabIndex = 5;
            this.clearExpensesButton.Text = "Clear Expenses";
            this.clearExpensesButton.UseVisualStyleBackColor = true;
            this.clearExpensesButton.Click += new System.EventHandler(this.clearExpensesButton_Click);
            // 
            // viewProfileButton
            // 
            this.viewProfileButton.Location = new System.Drawing.Point(569, 25);
            this.viewProfileButton.Name = "viewProfileButton";
            this.viewProfileButton.Size = new System.Drawing.Size(75, 23);
            this.viewProfileButton.TabIndex = 7;
            this.viewProfileButton.Text = "View Profile";
            this.viewProfileButton.UseVisualStyleBackColor = true;
            this.viewProfileButton.Click += new System.EventHandler(this.viewProfileButton_Click);
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.SystemColors.Control;
            this.dataGridView1.Location = new System.Drawing.Point(86, 114);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dataGridView1.Size = new System.Drawing.Size(386, 188);
            this.dataGridView1.TabIndex = 8;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            // 
            // exportExcelButton
            // 
            this.exportExcelButton.Location = new System.Drawing.Point(510, 265);
            this.exportExcelButton.Name = "exportExcelButton";
            this.exportExcelButton.Size = new System.Drawing.Size(186, 23);
            this.exportExcelButton.TabIndex = 9;
            this.exportExcelButton.Text = "Backup Data to Excel";
            this.exportExcelButton.UseVisualStyleBackColor = true;
            this.exportExcelButton.Click += new System.EventHandler(this.exportExcelButton_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(758, 386);
            this.Controls.Add(this.exportExcelButton);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.viewProfileButton);
            this.Controls.Add(this.clearExpensesButton);
            this.Controls.Add(this.viewExpensesButton);
            this.Controls.Add(this.addExpensesButton);
            this.Controls.Add(this.logoutButton);
            this.Controls.Add(this.userLoggedIn);
            this.Controls.Add(this.welcome);
            this.ForeColor = System.Drawing.SystemColors.MenuText;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label welcome;
        private System.Windows.Forms.Label userLoggedIn;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.Button addExpensesButton;
        private System.Windows.Forms.Button viewExpensesButton;
        private System.Windows.Forms.Button clearExpensesButton;
        private System.Windows.Forms.Button viewProfileButton;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button exportExcelButton;
    }
}
