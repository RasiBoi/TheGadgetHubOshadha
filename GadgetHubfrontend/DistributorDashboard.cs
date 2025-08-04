using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GadgetHubfrontend
{
    public partial class DistributorDashboard : Form
    {
        private ServiceHelper serviceHelper;
        private SystemUser currentUser;

        public DistributorDashboard(SystemUser user)
        {
            InitializeComponent();
            serviceHelper = new ServiceHelper();
            currentUser = user;
            SetDistributorInfo();
            LoadPendingRequests();
        }

        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblPendingRequests = new System.Windows.Forms.Label();
            this.dgvPendingRequests = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnViewRequestDetails = new System.Windows.Forms.Button();
            this.btnSubmitQuotation = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblDistributorInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingRequests)).BeginInit();
            this.SuspendLayout();
            
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Location = new System.Drawing.Point(20, 20);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(300, 24);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Distributor Dashboard";
            
            // 
            // lblDistributorInfo
            // 
            this.lblDistributorInfo.AutoSize = true;
            this.lblDistributorInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDistributorInfo.Location = new System.Drawing.Point(20, 50);
            this.lblDistributorInfo.Name = "lblDistributorInfo";
            this.lblDistributorInfo.Size = new System.Drawing.Size(200, 15);
            this.lblDistributorInfo.TabIndex = 1;
            this.lblDistributorInfo.Text = "Welcome";
            
            // 
            // lblPendingRequests
            // 
            this.lblPendingRequests.AutoSize = true;
            this.lblPendingRequests.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblPendingRequests.Location = new System.Drawing.Point(20, 80);
            this.lblPendingRequests.Name = "lblPendingRequests";
            this.lblPendingRequests.Size = new System.Drawing.Size(223, 17);
            this.lblPendingRequests.TabIndex = 2;
            this.lblPendingRequests.Text = "Pending Quotation Requests for You:";
            
            // 
            // dgvPendingRequests
            // 
            this.dgvPendingRequests.AllowUserToAddRows = false;
            this.dgvPendingRequests.AllowUserToDeleteRows = false;
            this.dgvPendingRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPendingRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendingRequests.Location = new System.Drawing.Point(20, 110);
            this.dgvPendingRequests.MultiSelect = false;
            this.dgvPendingRequests.Name = "dgvPendingRequests";
            this.dgvPendingRequests.ReadOnly = true;
            this.dgvPendingRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPendingRequests.Size = new System.Drawing.Size(660, 300);
            this.dgvPendingRequests.TabIndex = 3;
            
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(20, 430);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            
            // 
            // btnViewRequestDetails
            // 
            this.btnViewRequestDetails.Location = new System.Drawing.Point(140, 430);
            this.btnViewRequestDetails.Name = "btnViewRequestDetails";
            this.btnViewRequestDetails.Size = new System.Drawing.Size(120, 30);
            this.btnViewRequestDetails.TabIndex = 5;
            this.btnViewRequestDetails.Text = "View Details";
            this.btnViewRequestDetails.UseVisualStyleBackColor = true;
            this.btnViewRequestDetails.Click += new System.EventHandler(this.btnViewRequestDetails_Click);
            
            // 
            // btnSubmitQuotation
            // 
            this.btnSubmitQuotation.Location = new System.Drawing.Point(280, 430);
            this.btnSubmitQuotation.Name = "btnSubmitQuotation";
            this.btnSubmitQuotation.Size = new System.Drawing.Size(120, 30);
            this.btnSubmitQuotation.TabIndex = 6;
            this.btnSubmitQuotation.Text = "Submit Quotation";
            this.btnSubmitQuotation.UseVisualStyleBackColor = true;
            this.btnSubmitQuotation.Click += new System.EventHandler(this.btnSubmitQuotation_Click);
            
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(580, 430);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 30);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            
            // 
            // DistributorDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 480);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnSubmitQuotation);
            this.Controls.Add(this.btnViewRequestDetails);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvPendingRequests);
            this.Controls.Add(this.lblPendingRequests);
            this.Controls.Add(this.lblDistributorInfo);
            this.Controls.Add(this.lblWelcome);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "DistributorDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GadgetHub - Distributor Dashboard";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingRequests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblPendingRequests;
        private System.Windows.Forms.DataGridView dgvPendingRequests;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnViewRequestDetails;
        private System.Windows.Forms.Button btnSubmitQuotation;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblDistributorInfo;

        private async void SetDistributorInfo()
        {
            try
            {
                if (currentUser.DistributorID.HasValue)
                {
                    var distributorName = await serviceHelper.GetDistributorNameByIdAsync(currentUser.DistributorID.Value);
                    lblDistributorInfo.Text = $"Welcome, {currentUser.Username} - {distributorName}";
                }
                else
                {
                    lblDistributorInfo.Text = $"Welcome, {currentUser.Username} - No Distributor Assigned";
                }
            }
            catch (Exception ex)
            {
                lblDistributorInfo.Text = $"Welcome, {currentUser.Username}";
            }
        }

        private async void LoadPendingRequests()
        {
            try
            {
                if (currentUser.DistributorID.HasValue)
                {
                    var requests = await serviceHelper.GetPendingRequestsForDistributorAsync(currentUser.DistributorID.Value);
                    
                    // Enhance the display with detailed quotation information
                    var enhancedRequests = requests.Select(r => new
                    {
                        r.RequestID,
                        r.CustomerOrderID,
                        RequestDate = r.RequestDate.ToString("yyyy-MM-dd HH:mm"),
                        DaysWaiting = (DateTime.Now - r.RequestDate).Days,
                        Status = "Awaiting Response",
                        Priority = GetPriority(r.RequestDate),
                        Action = "Submit Quote"
                    }).ToList();
                    
                    dgvPendingRequests.DataSource = enhancedRequests;
                    
                    if (enhancedRequests.Count == 0)
                    {
                        MessageBox.Show("No pending quotation requests available at this time.", "No Requests", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        lblPendingRequests.Text = $"Pending Quotation Requests for You ({enhancedRequests.Count} active):";
                    }
                }
                else
                {
                    MessageBox.Show("Distributor ID not found. Please contact administrator.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading pending requests: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetPriority(DateTime requestDate)
        {
            var daysWaiting = (DateTime.Now - requestDate).Days;
            if (daysWaiting >= 2) return "?? Urgent";
            if (daysWaiting >= 1) return "?? High";
            return "?? Normal";
        }

        private void btnViewRequestDetails_Click(object sender, EventArgs e)
        {
            if (dgvPendingRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a request to view details.", "Selection Required", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRequest = GetSelectedQuotationRequest();
            
            // Show detailed request information
            var detailsForm = new QuotationRequestDetailsForm(selectedRequest, currentUser.DistributorID.Value);
            detailsForm.ShowDialog();
        }

        private async void btnSubmitQuotation_Click(object sender, EventArgs e)
        {
            if (dgvPendingRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a request to submit quotation.", "Selection Required", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRequest = GetSelectedQuotationRequest();
            
            var result = MessageBox.Show(
                $"Submit quotation for Request ID {selectedRequest.RequestID}?\n\n" +
                $"Request Details:\n" +
                $"• Customer Order ID: {selectedRequest.CustomerOrderID}\n" +
                $"• Request Date: {selectedRequest.RequestDate:yyyy-MM-dd HH:mm}\n" +
                $"• Days Waiting: {(DateTime.Now - selectedRequest.RequestDate).Days}\n\n" +
                $"This will:\n" +
                $"? Check your inventory for requested products\n" +
                $"? Calculate competitive pricing\n" +
                $"? Estimate delivery times\n" +
                $"? Submit quotation to GadgetHub\n\n" +
                $"Continue with quotation submission?", 
                "Confirm Quotation Submission", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    btnSubmitQuotation.Enabled = false;
                    btnSubmitQuotation.Text = "Processing...";

                    if (currentUser.DistributorID.HasValue)
                    {
                        // Show quotation preparation form
                        var quotationForm = new DistributorQuotationForm(selectedRequest, currentUser.DistributorID.Value);
                        var formResult = quotationForm.ShowDialog();
                        
                        if (formResult == DialogResult.OK)
                        {
                            MessageBox.Show(
                                "Quotation submitted successfully!\n\n" +
                                "Your quotation details:\n" +
                                "? Pricing calculated based on current inventory\n" +
                                "? Delivery timeline estimated\n" +
                                "? Submitted to GadgetHub for evaluation\n\n" +
                                "Status: Quotation Under Review\n" +
                                "You will be notified if your quotation is selected.", 
                                "Quotation Submitted", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            
                            LoadPendingRequests(); // Refresh the list
                        }
                    }
                    else
                    {
                        MessageBox.Show("Distributor ID not found. Please contact administrator.", "Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error submitting quotation: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = Cursors.Default;
                    btnSubmitQuotation.Enabled = true;
                    btnSubmitQuotation.Text = "Submit Quotation";
                }
            }
        }

        private QuotationRequest GetSelectedQuotationRequest()
        {
            var selectedRow = dgvPendingRequests.SelectedRows[0];
            return new QuotationRequest
            {
                RequestID = (int)selectedRow.Cells["RequestID"].Value,
                CustomerOrderID = (int)selectedRow.Cells["CustomerOrderID"].Value,
                RequestDate = DateTime.Parse(selectedRow.Cells["RequestDate"].Value.ToString()),
                Status = "Pending"
            };
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Logout", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                // Close this form, which will trigger the FormClosed event in LoginForm
                // The LoginForm will then show itself again
                this.Close();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPendingRequests();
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