using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GadgetHubfrontend
{
    public partial class DatabaseTestForm : Form
    {
        private ServiceHelper serviceHelper;

        public DatabaseTestForm()
        {
            InitializeComponent();
            serviceHelper = new ServiceHelper();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.txtResults = new System.Windows.Forms.TextBox();
            this.btnTestUsers = new System.Windows.Forms.Button();
            this.groupLogin = new System.Windows.Forms.GroupBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnTestLogin = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnTestServiceAuth = new System.Windows.Forms.Button();
            this.btnQuickTest = new System.Windows.Forms.Button();
            this.groupLogin.SuspendLayout();
            this.SuspendLayout();
            
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Database Connection Test";
            
            // 
            // btnTestConnection
            // 
            this.btnTestConnection.Location = new System.Drawing.Point(20, 60);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(120, 30);
            this.btnTestConnection.TabIndex = 1;
            this.btnTestConnection.Text = "Test Connection";
            this.btnTestConnection.UseVisualStyleBackColor = true;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            
            // 
            // btnTestUsers
            // 
            this.btnTestUsers.Location = new System.Drawing.Point(160, 60);
            this.btnTestUsers.Name = "btnTestUsers";
            this.btnTestUsers.Size = new System.Drawing.Size(120, 30);
            this.btnTestUsers.TabIndex = 2;
            this.btnTestUsers.Text = "List All Users";
            this.btnTestUsers.UseVisualStyleBackColor = true;
            this.btnTestUsers.Click += new System.EventHandler(this.btnTestUsers_Click);
            
            // 
            // btnQuickTest
            // 
            this.btnQuickTest.Location = new System.Drawing.Point(300, 60);
            this.btnQuickTest.Name = "btnQuickTest";
            this.btnQuickTest.Size = new System.Drawing.Size(120, 30);
            this.btnQuickTest.TabIndex = 8;
            this.btnQuickTest.Text = "Quick Test Users";
            this.btnQuickTest.UseVisualStyleBackColor = true;
            this.btnQuickTest.Click += new System.EventHandler(this.btnQuickTest_Click);
            
            // 
            // groupLogin
            // 
            this.groupLogin.Controls.Add(this.btnTestServiceAuth);
            this.groupLogin.Controls.Add(this.btnTestLogin);
            this.groupLogin.Controls.Add(this.txtPassword);
            this.groupLogin.Controls.Add(this.lblPassword);
            this.groupLogin.Controls.Add(this.txtUsername);
            this.groupLogin.Controls.Add(this.lblUsername);
            this.groupLogin.Location = new System.Drawing.Point(20, 110);
            this.groupLogin.Name = "groupLogin";
            this.groupLogin.Size = new System.Drawing.Size(400, 130);
            this.groupLogin.TabIndex = 3;
            this.groupLogin.TabStop = false;
            this.groupLogin.Text = "Test Database Login";
            
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(20, 30);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(58, 13);
            this.lblUsername.TabIndex = 0;
            this.lblUsername.Text = "Username:";
            
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(90, 27);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(180, 20);
            this.txtUsername.TabIndex = 1;
            this.txtUsername.Text = "customer_jane";
            
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 60);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(56, 13);
            this.lblPassword.TabIndex = 2;
            this.lblPassword.Text = "Password:";
            
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(90, 57);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(180, 20);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.Text = "pass123";
            
            // 
            // btnTestLogin
            // 
            this.btnTestLogin.Location = new System.Drawing.Point(90, 90);
            this.btnTestLogin.Name = "btnTestLogin";
            this.btnTestLogin.Size = new System.Drawing.Size(100, 25);
            this.btnTestLogin.TabIndex = 4;
            this.btnTestLogin.Text = "Test DB Login";
            this.btnTestLogin.UseVisualStyleBackColor = true;
            this.btnTestLogin.Click += new System.EventHandler(this.btnTestLogin_Click);
            
            // 
            // btnTestServiceAuth
            // 
            this.btnTestServiceAuth.Location = new System.Drawing.Point(200, 90);
            this.btnTestServiceAuth.Name = "btnTestServiceAuth";
            this.btnTestServiceAuth.Size = new System.Drawing.Size(120, 25);
            this.btnTestServiceAuth.TabIndex = 5;
            this.btnTestServiceAuth.Text = "Test Service Login";
            this.btnTestServiceAuth.UseVisualStyleBackColor = true;
            this.btnTestServiceAuth.Click += new System.EventHandler(this.btnTestServiceAuth_Click);
            
            // 
            // txtResults
            // 
            this.txtResults.Location = new System.Drawing.Point(20, 260);
            this.txtResults.Multiline = true;
            this.txtResults.Name = "txtResults";
            this.txtResults.ReadOnly = true;
            this.txtResults.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResults.Size = new System.Drawing.Size(560, 200);
            this.txtResults.TabIndex = 4;
            
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(505, 480);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 25);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            
            // 
            // DatabaseTestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 520);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtResults);
            this.Controls.Add(this.groupLogin);
            this.Controls.Add(this.btnQuickTest);
            this.Controls.Add(this.btnTestUsers);
            this.Controls.Add(this.btnTestConnection);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "DatabaseTestForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Database Test Tool";
            this.groupLogin.ResumeLayout(false);
            this.groupLogin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.TextBox txtResults;
        private System.Windows.Forms.Button btnTestUsers;
        private System.Windows.Forms.GroupBox groupLogin;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnTestLogin;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnTestServiceAuth;
        private System.Windows.Forms.Button btnQuickTest;

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = @"Server=DESKTOP-T3GH1V1;Database=gadgethub;Trusted_Connection=True;";
                
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var cmd = new SqlCommand("SELECT COUNT(*) FROM SystemUsers", connection);
                    var userCount = cmd.ExecuteScalar();
                    
                    txtResults.Text += $"? Database connection successful!\r\n";
                    txtResults.Text += $"? Found {userCount} users in SystemUsers table\r\n";
                    txtResults.Text += $"? Connection String: {connectionString}\r\n\r\n";
                }
            }
            catch (Exception ex)
            {
                txtResults.Text += $"? Database connection failed!\r\n";
                txtResults.Text += $"? Error: {ex.Message}\r\n";
                txtResults.Text += $"? Please check:\r\n";
                txtResults.Text += $"  - SQL Server is running\r\n";
                txtResults.Text += $"  - Database name is correct\r\n";
                txtResults.Text += $"  - Server name is correct\r\n\r\n";
            }
        }

        private void btnTestUsers_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = @"Server=DESKTOP-T3GH1V1;Database=gadgethub;Trusted_Connection=True;";
                
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var cmd = new SqlCommand("SELECT UserID, Username, PasswordHash, UserRole, DistributorID FROM SystemUsers", connection);
                    var adapter = new SqlDataAdapter(cmd);
                    var dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    
                    txtResults.Text += $"Users in database:\r\n";
                    txtResults.Text += $"ID\tUsername\t\tPassword\tRole\t\tDistributorID\r\n";
                    txtResults.Text += $"----------------------------------------------------------------\r\n";
                    
                    foreach (DataRow row in dataTable.Rows)
                    {
                        var distributorId = row["DistributorID"] == DBNull.Value ? "NULL" : row["DistributorID"].ToString();
                        var password = row["PasswordHash"].ToString();
                        txtResults.Text += $"{row["UserID"]}\t{row["Username"],-15}\t{password}\t{row["UserRole"],-10}\t{distributorId}\r\n";
                    }
                    txtResults.Text += $"\r\n";
                }
            }
            catch (Exception ex)
            {
                txtResults.Text += $"? Error listing users: {ex.Message}\r\n\r\n";
            }
        }

        private void btnQuickTest_Click(object sender, EventArgs e)
        {
            txtResults.Text += "Testing all database users with their passwords:\r\n";
            txtResults.Text += "================================================\r\n";
            
            var testUsers = new[]
            {
                new { Username = "gadgethub_admin", Password = "pass123" },
                new { Username = "techworld_user", Password = "pass123" },
                new { Username = "electrocom_user", Password = "pass123" },
                new { Username = "gadgetcentral_user", Password = "pass123" },
                new { Username = "customer_jane", Password = "pass123" }
            };

            foreach (var testUser in testUsers)
            {
                TestLogin(testUser.Username, testUser.Password);
            }
        }

        private void btnTestLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtResults.Text += "Please enter both username and password.\r\n\r\n";
                return;
            }

            TestLogin(txtUsername.Text, txtPassword.Text);
        }

        private void TestLogin(string username, string password)
        {
            try
            {
                string connectionString = @"Server=DESKTOP-T3GH1V1;Database=gadgethub;Trusted_Connection=True;";
                
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var cmd = new SqlCommand("SELECT UserID, Username, UserRole, DistributorID FROM SystemUsers WHERE Username = @user AND PasswordHash = @pass", connection);
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);
                    
                    var adapter = new SqlDataAdapter(cmd);
                    var dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    
                    if (dataTable.Rows.Count > 0)
                    {
                        var row = dataTable.Rows[0];
                        var distributorId = row["DistributorID"] == DBNull.Value ? "None" : row["DistributorID"].ToString();
                        
                        txtResults.Text += $"? SUCCESS: {username} / {password}\r\n";
                        txtResults.Text += $"  User ID: {row["UserID"]}\r\n";
                        txtResults.Text += $"  Username: {row["Username"]}\r\n";
                        txtResults.Text += $"  Role: {row["UserRole"]}\r\n";
                        txtResults.Text += $"  Distributor ID: {distributorId}\r\n\r\n";
                    }
                    else
                    {
                        txtResults.Text += $"? FAILED: {username} / {password}\r\n";
                        txtResults.Text += $"  No user found with these credentials\r\n\r\n";
                    }
                }
            }
            catch (Exception ex)
            {
                txtResults.Text += $"? ERROR testing {username}: {ex.Message}\r\n\r\n";
            }
        }

        private async void btnTestServiceAuth_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtResults.Text += "Please enter both username and password.\r\n\r\n";
                return;
            }

            try
            {
                txtResults.Text += $"Testing ServiceHelper authentication for {txtUsername.Text}...\r\n";
                
                var user = await serviceHelper.LoginAsync(txtUsername.Text, txtPassword.Text);
                
                if (user != null)
                {
                    txtResults.Text += $"? ServiceHelper SUCCESS!\r\n";
                    txtResults.Text += $"  User ID: {user.UserID}\r\n";
                    txtResults.Text += $"  Username: {user.Username}\r\n";
                    txtResults.Text += $"  Role: {user.UserRole}\r\n";
                    txtResults.Text += $"  Distributor ID: {user.DistributorID?.ToString() ?? "None"}\r\n\r\n";
                }
                else
                {
                    txtResults.Text += $"? ServiceHelper FAILED for {txtUsername.Text}\r\n\r\n";
                }
            }
            catch (Exception ex)
            {
                txtResults.Text += $"? ServiceHelper ERROR: {ex.Message}\r\n\r\n";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}