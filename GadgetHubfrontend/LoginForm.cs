using System;
using System.Windows.Forms;

namespace GadgetHubfrontend
{
    public partial class LoginForm : Form
    {
        private ServiceHelper serviceHelper;
        private bool isApplicationExiting = false;

        public LoginForm()
        {
            InitializeComponent();
            serviceHelper = new ServiceHelper();
            
            // Handle form closing to determine if we should exit the application
            this.FormClosing += LoginForm_FormClosing;
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // If this is the main form and user closes it, exit the application
            if (e.CloseReason == CloseReason.UserClosing && !isApplicationExiting)
            {
                var result = MessageBox.Show("Are you sure you want to exit GadgetHub?", "Exit Application", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                    return;
                }
                
                isApplicationExiting = true;
                Application.Exit();
            }
        }

        private void InitializeComponent()
        {
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnDatabaseTest = new System.Windows.Forms.Button();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.SuspendLayout();
            
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(120, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(160, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "GadgetHub Login";
            
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(50, 80);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(58, 13);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Username:";
            
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(120, 77);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(200, 20);
            this.txtUsername.TabIndex = 2;
            
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(50, 115);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(56, 13);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Password:";
            
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(120, 112);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(200, 20);
            this.txtPassword.TabIndex = 4;
            
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(170, 150);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(75, 23);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            
            // 
            // btnDatabaseTest
            // 
            this.btnDatabaseTest.Location = new System.Drawing.Point(50, 190);
            this.btnDatabaseTest.Name = "btnDatabaseTest";
            this.btnDatabaseTest.Size = new System.Drawing.Size(100, 23);
            this.btnDatabaseTest.TabIndex = 6;
            this.btnDatabaseTest.Text = "Test Database";
            this.btnDatabaseTest.UseVisualStyleBackColor = true;
            this.btnDatabaseTest.Click += new System.EventHandler(this.btnDatabaseTest_Click);
            
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lblInstructions.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblInstructions.Location = new System.Drawing.Point(30, 230);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(340, 65);
            this.lblInstructions.TabIndex = 7;
            this.lblInstructions.Text = "Database Users (password: pass123):\r\n" +
                                   "gadgethub_admin, techworld_user, electrocom_user,\r\n" +
                                   "gadgetcentral_user, customer_jane\r\n\r\n" +
                                   "Demo Users (password: password or 123): admin, customer1, dist1, dist2, dist3";
            
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 320);
            this.Controls.Add(this.lblInstructions);
            this.Controls.Add(this.btnDatabaseTest);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GadgetHub - Login";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnDatabaseTest;
        private System.Windows.Forms.Label lblInstructions;

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Please enter both username and password.", "Input Required", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Show loading message
                this.Cursor = Cursors.WaitCursor;
                btnLogin.Enabled = false;
                btnLogin.Text = "Logging in...";

                // Call the service helper login method (tries database first, then fallback)
                var user = await serviceHelper.LoginAsync(txtUsername.Text, txtPassword.Text);

                if (user != null)
                {
                    MessageBox.Show($"Login successful! Welcome {user.Username}\nRole: {user.UserRole}", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Navigate to appropriate dashboard based on user role
                    Form dashboardForm = null;
                    
                    switch (user.UserRole.ToLower())
                    {
                        case "admin":
                        case "gadgethub":
                            dashboardForm = new AdminDashboard(user);
                            break;
                        case "customer":
                            dashboardForm = new CustomerDashboard(user);
                            break;
                        case "distributor":
                            dashboardForm = new DistributorDashboard(user);
                            break;
                        default:
                            MessageBox.Show($"Unknown user role: {user.UserRole}. Please contact administrator.", "Error", 
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                    }

                    if (dashboardForm != null)
                    {
                        this.Hide();
                        
                        // Set up proper logout handling - show login form again instead of closing app
                        dashboardForm.FormClosed += (s, args) => 
                        {
                            // Clear login fields and show login form again
                            ClearLoginFields();
                            
                            // Make sure we're not in an exit state
                            if (!isApplicationExiting)
                            {
                                this.Show();
                                this.WindowState = FormWindowState.Normal;
                                this.BringToFront();
                                this.Focus();
                            }
                        };
                        
                        dashboardForm.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid username or password. Please try again.\n\n" +
                                  "Check the instructions below for valid usernames.", "Login Failed", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during login: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Reset UI
                this.Cursor = Cursors.Default;
                btnLogin.Enabled = true;
                btnLogin.Text = "Login";
            }
        }

        private void ClearLoginFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        private void btnDatabaseTest_Click(object sender, EventArgs e)
        {
            var testForm = new DatabaseTestForm();
            testForm.ShowDialog();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                serviceHelper?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}