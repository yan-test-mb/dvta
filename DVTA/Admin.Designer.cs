// Copyright (c) 2026 Cass

namespace DVTA
{
    partial class Admin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin));
            this.label1 = new System.Windows.Forms.Label();
            this.ftpBackupButton = new System.Windows.Forms.Button();
            this.ftpStatusLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(174, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Welcome Admin";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // ftpBackupButton
            // 
            this.ftpBackupButton.Location = new System.Drawing.Point(122, 125);
            this.ftpBackupButton.Name = "ftpBackupButton";
            this.ftpBackupButton.Size = new System.Drawing.Size(179, 23);
            this.ftpBackupButton.TabIndex = 1;
            this.ftpBackupButton.Text = "Backup Data to FTP Server";
            this.ftpBackupButton.UseVisualStyleBackColor = true;
            this.ftpBackupButton.Click += new System.EventHandler(this.ftpBackupButton_Click);
            // 
            // ftpStatusLabel
            // 
            this.ftpStatusLabel.AutoSize = true;
            this.ftpStatusLabel.Location = new System.Drawing.Point(119, 186);
            this.ftpStatusLabel.Name = "ftpStatusLabel";
            this.ftpStatusLabel.Size = new System.Drawing.Size(0, 13);
            this.ftpStatusLabel.TabIndex = 2;
            this.ftpStatusLabel.Click += new System.EventHandler(this.label2_Click);
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(410, 262);
            this.Controls.Add(this.ftpStatusLabel);
            this.Controls.Add(this.ftpBackupButton);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Admin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin";
            this.Load += new System.EventHandler(this.Admin_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button ftpBackupButton;
        private System.Windows.Forms.Label ftpStatusLabel;
    }
}