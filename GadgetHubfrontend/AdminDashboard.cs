using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GadgetHubfrontend
{
    public partial class AdminDashboard : Form
    {
        private ServiceHelper serviceHelper;
        private SystemUser currentUser;

        public AdminDashboard(SystemUser user)
        {
            InitializeComponent();
            serviceHelper = new ServiceHelper();
            currentUser = user;
            LoadPendingRequests();
        }

        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.dgvPendingRequests = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnViewQuotations = new System.Windows.Forms.Button();
            this.btnConfirmOrder = new System.Windows.Forms.Button();
            this.lblPendingRequests = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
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
            this.lblWelcome.Text = "Admin Dashboard - GadgetHub";
            
            // 
            // lblPendingRequests
            // 
            this.lblPendingRequests.AutoSize = true;
            this.lblPendingRequests.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblPendingRequests.Location = new System.Drawing.Point(20, 60);
            this.lblPendingRequests.Name = "lblPendingRequests";
            this.lblPendingRequests.Size = new System.Drawing.Size(178, 17);
            this.lblPendingRequests.TabIndex = 1;
            this.lblPendingRequests.Text = "Pending Quotation Requests:";
            
            // 
            // dgvPendingRequests
            // 
            this.dgvPendingRequests.AllowUserToAddRows = false;
            this.dgvPendingRequests.AllowUserToDeleteRows = false;
            this.dgvPendingRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPendingRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendingRequests.Location = new System.Drawing.Point(20, 90);
            this.dgvPendingRequests.MultiSelect = false;
            this.dgvPendingRequests.Name = "dgvPendingRequests";
            this.dgvPendingRequests.ReadOnly = true;
            this.dgvPendingRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPendingRequests.Size = new System.Drawing.Size(760, 300);
            this.dgvPendingRequests.TabIndex = 2;
            
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(20, 410);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            
            // 
            // btnViewQuotations
            // 
            this.btnViewQuotations.Location = new System.Drawing.Point(140, 410);
            this.btnViewQuotations.Name = "btnViewQuotations";
            this.btnViewQuotations.Size = new System.Drawing.Size(120, 30);
            this.btnViewQuotations.TabIndex = 4;
            this.btnViewQuotations.Text = "View Quotations";
            this.btnViewQuotations.UseVisualStyleBackColor = true;
            this.btnViewQuotations.Click += new System.EventHandler(this.btnViewQuotations_Click);
            
            // 
            // btnConfirmOrder
            // 
            this.btnConfirmOrder.Location = new System.Drawing.Point(280, 410);
            this.btnConfirmOrder.Name = "btnConfirmOrder";
            this.btnConfirmOrder.Size = new System.Drawing.Size(120, 30);
            this.btnConfirmOrder.TabIndex = 5;
            this.btnConfirmOrder.Text = "Confirm Order";
            this.btnConfirmOrder.UseVisualStyleBackColor = true;
            this.btnConfirmOrder.Click += new System.EventHandler(this.btnConfirmOrder_Click);
            
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(680, 410);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 30);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 470);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnConfirmOrder);
            this.Controls.Add(this.btnViewQuotations);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvPendingRequests);
            this.Controls.Add(this.lblPendingRequests);
            this.Controls.Add(this.lblWelcome);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GadgetHub - Admin Dashboard";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingRequests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.DataGridView dgvPendingRequests;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnViewQuotations;
        private System.Windows.Forms.Button btnConfirmOrder;
        private System.Windows.Forms.Label lblPendingRequests;
        private System.Windows.Forms.Button btnLogout;

        private async void LoadPendingRequests()
        {
            try
            {
                // Get pending requests from the backend (these come from customer orders)
                var requests = await serviceHelper.GetPendingRequestsForAdminAsync();
                
                // Enhance the display with more detailed information
                var enhancedRequests = requests.Select(r => new
                {
                    r.RequestID,
                    r.CustomerOrderID,
                    r.CustomerName,
                    RequestDate = r.RequestDate.ToString("yyyy-MM-dd HH:mm"),
                    r.Status,
                    DaysWaiting = (DateTime.Now - r.RequestDate).Days,
                    Priority = GetPriority(r.RequestDate),
                    Action = "Process Request"
                }).ToList();
                
                dgvPendingRequests.DataSource = enhancedRequests;
                
                // Update status
                lblPendingRequests.Text = $"Customer Orders Awaiting Quotations ({enhancedRequests.Count} pending):";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading pending requests: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetPriority(DateTime requestDate)
        {
            var hoursWaiting = (DateTime.Now - requestDate).TotalHours;
            if (hoursWaiting >= 24) return "?? Urgent";
            if (hoursWaiting >= 6) return "?? High";
            return "?? Normal";
        }

        private async void btnViewQuotations_Click(object sender, EventArgs e)
        {
            if (dgvPendingRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a request to view quotations.", "Selection Required", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedRequestId = GetSelectedRequestId();
                
                // First, check if we need to send this request to distributors
                var sendResult = MessageBox.Show(
                    $"Send this request to distributors for quotations?\n\n" +
                    $"Request ID: {selectedRequestId}\n" +
                    $"This will send the quotation request to all 3 distributors:\n" +
                    $"• TechWorld\n" +
                    $"• ElectroCom  \n" +
                    $"• Gadget Central\n\n" +
                    $"Continue?", 
                    "Send to Distributors", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (sendResult == DialogResult.Yes)
                {
                    // Send to distributors first
                    this.Cursor = Cursors.WaitCursor;
                    var sendMessage = await serviceHelper.SendQuotationToDistributorsAsync(selectedRequestId);
                    this.Cursor = Cursors.Default;
                    
                    MessageBox.Show($"{sendMessage}\n\nNow retrieving quotations from distributors...", 
                        "Sent to Distributors", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Small delay to simulate distributors responding
                    await Task.Delay(2000);
                }
                
                // Get quotations from all distributors
                this.Cursor = Cursors.WaitCursor;
                var quotations = await serviceHelper.GetQuotationsForRequestAsync(selectedRequestId);
                this.Cursor = Cursors.Default;
                
                if (quotations.Count == 0)
                {
                    MessageBox.Show("No quotations received yet. Please wait for distributors to respond or try again later.", 
                        "No Quotations", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Show quotation comparison form
                var quotationForm = new QuotationComparisonForm(quotations, selectedRequestId);
                var result = quotationForm.ShowDialog();
                
                if (result == DialogResult.OK)
                {
                    // Refresh the list after processing quotations
                    LoadPendingRequests();
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show($"Error processing quotations: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (dgvPendingRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a request to confirm order.", "Selection Required", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedRequestId = GetSelectedRequestId();
                
                this.Cursor = Cursors.WaitCursor;
                var quotations = await serviceHelper.GetQuotationsForRequestAsync(selectedRequestId);
                this.Cursor = Cursors.Default;
                
                if (quotations.Count == 0)
                {
                    MessageBox.Show("No quotations available. Please send request to distributors first.", "No Quotations", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Find the best quotation (lowest total cost considering delivery time)
                var bestQuotation = FindBestQuotation(quotations);
                
                var result = MessageBox.Show(
                    $"Confirm order with the best quotation?\n\n" +
                    $"BEST QUOTE SELECTED:\n" +
                    $"====================\n" +
                    $"Distributor: {bestQuotation.DistributorName}\n" +
                    $"Product: {bestQuotation.ProductName}\n" +
                    $"Price per Unit: ${bestQuotation.QuotedPrice:F2}\n" +
                    $"Quantity: {bestQuotation.RequestedQuantity}\n" +
                    $"Total Cost: ${(bestQuotation.QuotedPrice * bestQuotation.RequestedQuantity):F2}\n" +
                    $"Delivery: {bestQuotation.DeliveryEstimateDays} days\n\n" +
                    $"This will:\n" +
                    $"? Place order with {bestQuotation.DistributorName}\n" +
                    $"? Generate order confirmation\n" +
                    $"? Notify customer of order status\n" +
                    $"? Update order tracking system\n\n" +
                    $"Proceed with order confirmation?", 
                    "Confirm Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    this.Cursor = Cursors.WaitCursor;
                    var confirmResult = await serviceHelper.ConfirmOrderWithBestQuoteAsync(selectedRequestId, bestQuotation);
                    this.Cursor = Cursors.Default;
                    
                    MessageBox.Show(
                        $"ORDER CONFIRMED SUCCESSFULLY! ??\n\n" +
                        $"Order Details:\n" +
                        $"==============\n" +
                        $"• Distributor: {bestQuotation.DistributorName}\n" +
                        $"• Product: {bestQuotation.ProductName}\n" +
                        $"• Quantity: {bestQuotation.RequestedQuantity}\n" +
                        $"• Total Amount: ${(bestQuotation.QuotedPrice * bestQuotation.RequestedQuantity):F2}\n" +
                        $"• Expected Delivery: {bestQuotation.DeliveryEstimateDays} days\n\n" +
                        $"Actions Completed:\n" +
                        $"==================\n" +
                        $"? Order placed with distributor\n" +
                        $"? Customer notification sent\n" +
                        $"? Order tracking initiated\n" +
                        $"? Inventory reserved\n\n" +
                        $"Result: {confirmResult}\n\n" +
                        $"The customer will receive a confirmation message with order details and tracking information.", 
                        "?? Order Confirmation Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Show what the customer receives
                    var showCustomerMessage = MessageBox.Show(
                        "Would you like to see the confirmation message that was sent to the customer?", 
                        "View Customer Notification", 
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    
                    if (showCustomerMessage == DialogResult.Yes)
                    {
                        var orderNumber = $"ORD-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
                        var customerNotification = new CustomerNotificationForm(
                            orderNumber, 
                            bestQuotation.DistributorName, 
                            bestQuotation.QuotedPrice * bestQuotation.RequestedQuantity, 
                            bestQuotation.DeliveryEstimateDays);
                        customerNotification.ShowDialog();
                    }
                    
                    LoadPendingRequests(); // Refresh the list
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show($"Error confirming order: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetSelectedRequestId()
        {
            var selectedRow = dgvPendingRequests.SelectedRows[0];
            return (int)selectedRow.Cells["RequestID"].Value;
        }

        private async Task<List<QuotationResponse>> GetQuotationsForRequestAsync(int requestId)
        {
            // Simulate getting quotations from multiple distributors
            await Task.Delay(500);
            
            return new List<QuotationResponse>
            {
                new QuotationResponse 
                { 
                    RequestID = requestId,
                    DistributorID = 1,
                    DistributorName = "TechWorld",
                    ProductID = 1,
                    ProductName = "Sample Product",
                    QuotedPrice = 150.00m,
                    AvailableQuantity = 10,
                    DeliveryEstimateDays = 3,
                    RequestedQuantity = 5
                },
                new QuotationResponse 
                { 
                    RequestID = requestId,
                    DistributorID = 2,
                    DistributorName = "ElectroCom",
                    ProductID = 1,
                    ProductName = "Sample Product",
                    QuotedPrice = 140.00m,
                    AvailableQuantity = 8,
                    DeliveryEstimateDays = 5,
                    RequestedQuantity = 5
                },
                new QuotationResponse 
                { 
                    RequestID = requestId,
                    DistributorID = 3,
                    DistributorName = "Gadget Central",
                    ProductID = 1,
                    ProductName = "Sample Product",
                    QuotedPrice = 145.00m,
                    AvailableQuantity = 12,
                    DeliveryEstimateDays = 4,
                    RequestedQuantity = 5
                }
            };
        }

        private QuotationResponse FindBestQuotation(List<QuotationResponse> quotations)
        {
            // Scoring algorithm: consider price (70%) and delivery time (30%)
            var scoredQuotations = quotations.Select(q => new
            {
                Quotation = q,
                Score = (q.QuotedPrice * 0.7m) + (q.DeliveryEstimateDays * 10 * 0.3m) // Lower is better
            }).OrderBy(sq => sq.Score);

            return scoredQuotations.First().Quotation;
        }

        private async Task<string> ConfirmOrderAsync(int requestId, QuotationResponse bestQuote)
        {
            // Simulate order confirmation process
            await Task.Delay(1000);
            
            return $"Order #{new Random().Next(10000, 99999)} confirmed with {bestQuote.DistributorName}";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPendingRequests();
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