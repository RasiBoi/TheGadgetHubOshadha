using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GadgetHubfrontend
{
    public partial class CustomerDashboard : Form
    {
        private ServiceHelper serviceHelper;
        private SystemUser currentUser;

        public CustomerDashboard(SystemUser user)
        {
            InitializeComponent();
            serviceHelper = new ServiceHelper();
            currentUser = user;
            LoadProducts();
        }

        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblProducts = new System.Windows.Forms.Label();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.lblOrderDetails = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.dgvOrderItems = new System.Windows.Forms.DataGridView();
            this.btnAddToOrder = new System.Windows.Forms.Button();
            this.txtQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.btnSubmitOrder = new System.Windows.Forms.Button();
            this.btnCheckStatus = new System.Windows.Forms.Button();
            this.txtOrderId = new System.Windows.Forms.TextBox();
            this.lblOrderId = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtQuantity)).BeginInit();
            this.SuspendLayout();
            
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Location = new System.Drawing.Point(20, 20);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(250, 24);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Customer Dashboard";
            
            // 
            // lblProducts
            // 
            this.lblProducts.AutoSize = true;
            this.lblProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblProducts.Location = new System.Drawing.Point(20, 60);
            this.lblProducts.Name = "lblProducts";
            this.lblProducts.Size = new System.Drawing.Size(126, 17);
            this.lblProducts.TabIndex = 1;
            this.lblProducts.Text = "Available Products:";
            
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(20, 90);
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(400, 200);
            this.dgvProducts.TabIndex = 2;
            
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(440, 90);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(49, 13);
            this.lblQuantity.TabIndex = 3;
            this.lblQuantity.Text = "Quantity:";
            
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(440, 110);
            this.txtQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(100, 20);
            this.txtQuantity.TabIndex = 4;
            this.txtQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            
            // 
            // btnAddToOrder
            // 
            this.btnAddToOrder.Location = new System.Drawing.Point(440, 140);
            this.btnAddToOrder.Name = "btnAddToOrder";
            this.btnAddToOrder.Size = new System.Drawing.Size(100, 30);
            this.btnAddToOrder.TabIndex = 5;
            this.btnAddToOrder.Text = "Add to Order";
            this.btnAddToOrder.UseVisualStyleBackColor = true;
            this.btnAddToOrder.Click += new System.EventHandler(this.btnAddToOrder_Click);
            
            // 
            // lblOrderDetails
            // 
            this.lblOrderDetails.AutoSize = true;
            this.lblOrderDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblOrderDetails.Location = new System.Drawing.Point(20, 310);
            this.lblOrderDetails.Name = "lblOrderDetails";
            this.lblOrderDetails.Size = new System.Drawing.Size(93, 17);
            this.lblOrderDetails.TabIndex = 6;
            this.lblOrderDetails.Text = "Order Details:";
            
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Location = new System.Drawing.Point(20, 340);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(85, 13);
            this.lblCustomerName.TabIndex = 7;
            this.lblCustomerName.Text = "Customer Name:";
            
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Location = new System.Drawing.Point(120, 337);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(200, 20);
            this.txtCustomerName.TabIndex = 8;
            
            // 
            // dgvOrderItems
            // 
            this.dgvOrderItems.AllowUserToAddRows = false;
            this.dgvOrderItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrderItems.Location = new System.Drawing.Point(20, 370);
            this.dgvOrderItems.Name = "dgvOrderItems";
            this.dgvOrderItems.Size = new System.Drawing.Size(520, 150);
            this.dgvOrderItems.TabIndex = 9;
            
            // 
            // btnSubmitOrder
            // 
            this.btnSubmitOrder.Location = new System.Drawing.Point(20, 540);
            this.btnSubmitOrder.Name = "btnSubmitOrder";
            this.btnSubmitOrder.Size = new System.Drawing.Size(100, 30);
            this.btnSubmitOrder.TabIndex = 10;
            this.btnSubmitOrder.Text = "Submit Order";
            this.btnSubmitOrder.UseVisualStyleBackColor = true;
            this.btnSubmitOrder.Click += new System.EventHandler(this.btnSubmitOrder_Click);
            
            // 
            // lblOrderId
            // 
            this.lblOrderId.AutoSize = true;
            this.lblOrderId.Location = new System.Drawing.Point(200, 547);
            this.lblOrderId.Name = "lblOrderId";
            this.lblOrderId.Size = new System.Drawing.Size(75, 13);
            this.lblOrderId.TabIndex = 11;
            this.lblOrderId.Text = "Check Status:";
            
            // 
            // txtOrderId
            // 
            this.txtOrderId.Location = new System.Drawing.Point(285, 544);
            this.txtOrderId.Name = "txtOrderId";
            this.txtOrderId.Size = new System.Drawing.Size(80, 20);
            this.txtOrderId.TabIndex = 12;
            
            // 
            // btnCheckStatus
            // 
            this.btnCheckStatus.Location = new System.Drawing.Point(375, 540);
            this.btnCheckStatus.Name = "btnCheckStatus";
            this.btnCheckStatus.Size = new System.Drawing.Size(100, 30);
            this.btnCheckStatus.TabIndex = 13;
            this.btnCheckStatus.Text = "Check Status";
            this.btnCheckStatus.UseVisualStyleBackColor = true;
            this.btnCheckStatus.Click += new System.EventHandler(this.btnCheckStatus_Click);
            
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(480, 540);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(75, 30);
            this.btnLogout.TabIndex = 14;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            
            // 
            // CustomerDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 590);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnCheckStatus);
            this.Controls.Add(this.txtOrderId);
            this.Controls.Add(this.lblOrderId);
            this.Controls.Add(this.btnSubmitOrder);
            this.Controls.Add(this.dgvOrderItems);
            this.Controls.Add(this.txtCustomerName);
            this.Controls.Add(this.lblCustomerName);
            this.Controls.Add(this.lblOrderDetails);
            this.Controls.Add(this.btnAddToOrder);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.lblProducts);
            this.Controls.Add(this.lblWelcome);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GadgetHub - Customer Dashboard";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblProducts;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label lblOrderDetails;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.DataGridView dgvOrderItems;
        private System.Windows.Forms.Button btnAddToOrder;
        private System.Windows.Forms.NumericUpDown txtQuantity;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Button btnSubmitOrder;
        private System.Windows.Forms.Button btnCheckStatus;
        private System.Windows.Forms.TextBox txtOrderId;
        private System.Windows.Forms.Label lblOrderId;
        private System.Windows.Forms.Button btnLogout;

        private List<CustomerOrderItem> orderItems = new List<CustomerOrderItem>();

        private async void LoadProducts()
        {
            try
            {
                var products = await serviceHelper.GetAllProductsAsync();
                dgvProducts.DataSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddToOrder_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to add to order.", "Selection Required", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedProduct = (Product)dgvProducts.SelectedRows[0].DataBoundItem;
            var quantity = (int)txtQuantity.Value;

            // Check if product already exists in order
            var existingItem = orderItems.FirstOrDefault(item => item.ProductID == selectedProduct.ProductID);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                orderItems.Add(new CustomerOrderItem
                {
                    ProductID = selectedProduct.ProductID,
                    ProductName = selectedProduct.ProductName,
                    Quantity = quantity
                });
            }

            RefreshOrderItems();
            txtQuantity.Value = 1;
        }

        private void RefreshOrderItems()
        {
            dgvOrderItems.DataSource = null;
            dgvOrderItems.DataSource = orderItems.ToList();
        }

        private async void btnSubmitOrder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Please enter customer name.", "Input Required", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (orderItems.Count == 0)
            {
                MessageBox.Show("Please add at least one item to the order.", "Empty Order", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Show processing message
                this.Cursor = Cursors.WaitCursor;
                btnSubmitOrder.Enabled = false;
                btnSubmitOrder.Text = "Processing...";

                // Create customer order object
                var customerOrder = new CustomerOrder
                {
                    CustomerName = txtCustomerName.Text,
                    Items = orderItems.ToArray()
                };

                // Submit order to backend - this will create the order and quotation request
                var quotationRequestId = await SubmitCustomerOrderAsync(customerOrder);
                
                if (quotationRequestId > 0)
                {
                    MessageBox.Show($"Order submitted successfully!\n\n" +
                                  $"Your order has been sent for quotations from our distributors.\n" +
                                  $"Quotation Request ID: {quotationRequestId}\n\n" +
                                  $"You will be notified once we receive the best quotations and process your order.\n" +
                                  $"Status: Pending Quotations", 
                                  "Order Submitted", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Store the quotation request ID for tracking
                    txtOrderId.Text = quotationRequestId.ToString();

                    // Clear the current order
                    orderItems.Clear();
                    RefreshOrderItems();
                    txtCustomerName.Clear();
                }
                else
                {
                    MessageBox.Show("Failed to submit order. Please try again.", "Submission Failed", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting order: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Reset UI
                this.Cursor = Cursors.Default;
                btnSubmitOrder.Enabled = true;
                btnSubmitOrder.Text = "Submit Order";
            }
        }

        private async Task<int> SubmitCustomerOrderAsync(CustomerOrder order)
        {
            try
            {
                // Call the enhanced ServiceHelper method that connects to backend
                return await serviceHelper.SubmitCustomerOrderAsync(order);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in SubmitCustomerOrderAsync: {ex.Message}");
                return -1;
            }
        }

        private async void btnCheckStatus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderId.Text) || !int.TryParse(txtOrderId.Text, out int requestId))
            {
                MessageBox.Show("Please enter a valid Request ID.", "Invalid Input", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnCheckStatus.Enabled = false;

                // Check order status based on quotation request
                var status = await GetOrderStatusAsync(requestId);
                
                // If order is confirmed, show the detailed notification
                if (status.Status == "Order Confirmed" || status.Status == "Confirmed")
                {
                    var viewDetails = MessageBox.Show(
                        $"?? GOOD NEWS! Your order has been confirmed!\n\n" +
                        $"Request ID: {requestId}\n" +
                        $"Status: {status.Status}\n" +
                        $"Customer: {status.CustomerName}\n" +
                        $"Last Updated: {DateTime.Now:yyyy-MM-dd HH:mm}\n\n" +
                        $"Would you like to view your detailed confirmation message?", 
                        "Order Confirmed!", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    
                    if (viewDetails == DialogResult.Yes)
                    {
                        // Show the customer notification form
                        var orderNumber = $"ORD-{DateTime.Now:yyyyMMdd}-{requestId}";
                        var notification = new CustomerNotificationForm(
                            orderNumber, 
                            "Selected Distributor", 
                            1500.00m, // Demo total
                            3); // Demo delivery days
                        notification.ShowDialog();
                    }
                }
                else
                {
                    MessageBox.Show($"Order Status Report\n" +
                                  $"====================\n" +
                                  $"Request ID: {requestId}\n" +
                                  $"Status: {status.Status}\n" +
                                  $"Customer: {status.CustomerName}\n" +
                                  $"Last Updated: {DateTime.Now:yyyy-MM-dd HH:mm}\n\n" +
                                  $"Status Meanings:\n" +
                                  $"• Pending Quotations: Waiting for distributor responses\n" +
                                  $"• Sent to Distributors: Request sent to all distributors\n" +
                                  $"• Comparing Quotes: GadgetHub is evaluating best options\n" +
                                  $"• Order Confirmed: Order placed with selected distributor\n" +
                                  $"• Processing: Distributor is preparing your order\n" +
                                  $"• Shipped: Order is on the way to you\n" +
                                  $"• Delivered: Order completed successfully", 
                                  "Order Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking order status: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnCheckStatus.Enabled = true;
            }
        }

        private async Task<CustomerOrder> GetOrderStatusAsync(int requestId)
        {
            // Simulate checking order status
            await Task.Delay(500);

            var statuses = new[] 
            { 
                "Pending Quotations", 
                "Comparing Quotes", 
                "Order Confirmed", 
                "Processing", 
                "Shipped", 
                "Delivered" 
            };
            
            var randomStatus = statuses[new Random().Next(statuses.Length)];
            
            return new CustomerOrder 
            { 
                Status = randomStatus, 
                CustomerName = txtCustomerName.Text ?? "Customer" 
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