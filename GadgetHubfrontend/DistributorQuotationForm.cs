using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GadgetHubfrontend
{
    public partial class DistributorQuotationForm : Form
    {
        private QuotationRequest request;
        private int distributorId;
        private List<QuotationItem> quotationItems;

        public DistributorQuotationForm(QuotationRequest quotationRequest, int distId)
        {
            InitializeComponent();
            request = quotationRequest;
            distributorId = distId;
            LoadQuotationForm();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblRequestInfo = new System.Windows.Forms.Label();
            this.dgvQuotationItems = new System.Windows.Forms.DataGridView();
            this.lblQuotationItems = new System.Windows.Forms.Label();
            this.btnCalculateTotal = new System.Windows.Forms.Button();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.lblDeliveryNotes = new System.Windows.Forms.Label();
            this.txtDeliveryNotes = new System.Windows.Forms.TextBox();
            this.btnSubmitQuotation = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblCompetitiveAnalysis = new System.Windows.Forms.Label();
            this.txtCompetitiveAnalysis = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuotationItems)).BeginInit();
            this.SuspendLayout();
            
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(250, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Prepare Quotation";
            
            // 
            // lblRequestInfo
            // 
            this.lblRequestInfo.AutoSize = true;
            this.lblRequestInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblRequestInfo.Location = new System.Drawing.Point(20, 60);
            this.lblRequestInfo.Name = "lblRequestInfo";
            this.lblRequestInfo.Size = new System.Drawing.Size(400, 17);
            this.lblRequestInfo.TabIndex = 1;
            this.lblRequestInfo.Text = "Request Information";
            
            // 
            // lblQuotationItems
            // 
            this.lblQuotationItems.AutoSize = true;
            this.lblQuotationItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblQuotationItems.Location = new System.Drawing.Point(20, 90);
            this.lblQuotationItems.Name = "lblQuotationItems";
            this.lblQuotationItems.Size = new System.Drawing.Size(200, 17);
            this.lblQuotationItems.TabIndex = 2;
            this.lblQuotationItems.Text = "Quotation Items (Editable):";
            
            // 
            // dgvQuotationItems
            // 
            this.dgvQuotationItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuotationItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQuotationItems.Location = new System.Drawing.Point(20, 120);
            this.dgvQuotationItems.Name = "dgvQuotationItems";
            this.dgvQuotationItems.Size = new System.Drawing.Size(760, 180);
            this.dgvQuotationItems.TabIndex = 3;
            this.dgvQuotationItems.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvQuotationItems_CellValueChanged);
            this.dgvQuotationItems.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvQuotationItems_CellEndEdit);
            
            // 
            // btnCalculateTotal
            // 
            this.btnCalculateTotal.Location = new System.Drawing.Point(20, 320);
            this.btnCalculateTotal.Name = "btnCalculateTotal";
            this.btnCalculateTotal.Size = new System.Drawing.Size(120, 30);
            this.btnCalculateTotal.TabIndex = 4;
            this.btnCalculateTotal.Text = "Calculate Total";
            this.btnCalculateTotal.UseVisualStyleBackColor = true;
            this.btnCalculateTotal.Click += new System.EventHandler(this.btnCalculateTotal_Click);
            
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.Location = new System.Drawing.Point(160, 327);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(120, 20);
            this.lblTotalAmount.TabIndex = 5;
            this.lblTotalAmount.Text = "Total Amount:";
            
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.txtTotalAmount.Location = new System.Drawing.Point(290, 325);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Size = new System.Drawing.Size(150, 26);
            this.txtTotalAmount.TabIndex = 6;
            
            // 
            // lblCompetitiveAnalysis
            // 
            this.lblCompetitiveAnalysis.AutoSize = true;
            this.lblCompetitiveAnalysis.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblCompetitiveAnalysis.Location = new System.Drawing.Point(20, 370);
            this.lblCompetitiveAnalysis.Name = "lblCompetitiveAnalysis";
            this.lblCompetitiveAnalysis.Size = new System.Drawing.Size(150, 17);
            this.lblCompetitiveAnalysis.TabIndex = 7;
            this.lblCompetitiveAnalysis.Text = "Competitive Analysis:";
            
            // 
            // txtCompetitiveAnalysis
            // 
            this.txtCompetitiveAnalysis.Location = new System.Drawing.Point(20, 400);
            this.txtCompetitiveAnalysis.Multiline = true;
            this.txtCompetitiveAnalysis.Name = "txtCompetitiveAnalysis";
            this.txtCompetitiveAnalysis.ReadOnly = true;
            this.txtCompetitiveAnalysis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCompetitiveAnalysis.Size = new System.Drawing.Size(370, 80);
            this.txtCompetitiveAnalysis.TabIndex = 8;
            
            // 
            // lblDeliveryNotes
            // 
            this.lblDeliveryNotes.AutoSize = true;
            this.lblDeliveryNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblDeliveryNotes.Location = new System.Drawing.Point(410, 370);
            this.lblDeliveryNotes.Name = "lblDeliveryNotes";
            this.lblDeliveryNotes.Size = new System.Drawing.Size(120, 17);
            this.lblDeliveryNotes.TabIndex = 9;
            this.lblDeliveryNotes.Text = "Delivery Notes:";
            
            // 
            // txtDeliveryNotes
            // 
            this.txtDeliveryNotes.Location = new System.Drawing.Point(410, 400);
            this.txtDeliveryNotes.Multiline = true;
            this.txtDeliveryNotes.Name = "txtDeliveryNotes";
            this.txtDeliveryNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDeliveryNotes.Size = new System.Drawing.Size(370, 80);
            this.txtDeliveryNotes.TabIndex = 10;
            
            // 
            // btnSubmitQuotation
            // 
            this.btnSubmitQuotation.BackColor = System.Drawing.Color.Green;
            this.btnSubmitQuotation.ForeColor = System.Drawing.Color.White;
            this.btnSubmitQuotation.Location = new System.Drawing.Point(580, 500);
            this.btnSubmitQuotation.Name = "btnSubmitQuotation";
            this.btnSubmitQuotation.Size = new System.Drawing.Size(120, 35);
            this.btnSubmitQuotation.TabIndex = 11;
            this.btnSubmitQuotation.Text = "Submit Quotation";
            this.btnSubmitQuotation.UseVisualStyleBackColor = false;
            this.btnSubmitQuotation.Click += new System.EventHandler(this.btnSubmitQuotation_Click);
            
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(720, 500);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 35);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            
            // 
            // DistributorQuotationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 550);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSubmitQuotation);
            this.Controls.Add(this.txtDeliveryNotes);
            this.Controls.Add(this.lblDeliveryNotes);
            this.Controls.Add(this.txtCompetitiveAnalysis);
            this.Controls.Add(this.lblCompetitiveAnalysis);
            this.Controls.Add(this.txtTotalAmount);
            this.Controls.Add(this.lblTotalAmount);
            this.Controls.Add(this.btnCalculateTotal);
            this.Controls.Add(this.dgvQuotationItems);
            this.Controls.Add(this.lblQuotationItems);
            this.Controls.Add(this.lblRequestInfo);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "DistributorQuotationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Prepare Quotation - GadgetHub";
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuotationItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRequestInfo;
        private System.Windows.Forms.DataGridView dgvQuotationItems;
        private System.Windows.Forms.Label lblQuotationItems;
        private System.Windows.Forms.Button btnCalculateTotal;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.Label lblDeliveryNotes;
        private System.Windows.Forms.TextBox txtDeliveryNotes;
        private System.Windows.Forms.Button btnSubmitQuotation;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblCompetitiveAnalysis;
        private System.Windows.Forms.TextBox txtCompetitiveAnalysis;

        private void LoadQuotationForm()
        {
            try
            {
                // Set the request info text properly
                lblRequestInfo.Text = $"Request ID: {request?.RequestID ?? 0} | Distributor: {GetDistributorName(distributorId)}";

                // Initialize quotation items with demo data
                quotationItems = new List<QuotationItem>
                {
                    new QuotationItem { ProductID = 1, ProductName = "Laptop", RequestedQty = 5, YourStock = 8, UnitPrice = 1200.00m, DeliveryDays = 3 },
                    new QuotationItem { ProductID = 2, ProductName = "Mouse", RequestedQty = 10, YourStock = 25, UnitPrice = 25.00m, DeliveryDays = 2 },
                    new QuotationItem { ProductID = 3, ProductName = "Keyboard", RequestedQty = 8, YourStock = 12, UnitPrice = 45.00m, DeliveryDays = 3 }
                };

                // Set up the DataGridView with proper columns
                SetupDataGridView();

                // Bind the data
                dgvQuotationItems.DataSource = quotationItems;

                // Pre-fill delivery notes
                txtDeliveryNotes.Text = $"Standard delivery terms:\n" +
                                       $"• Express shipping available\n" +
                                       $"• Free delivery for orders over $500\n" +
                                       $"• Tracking provided\n" +
                                       $"• Insurance included";

                // Generate competitive analysis
                GenerateCompetitiveAnalysis();
                
                // Calculate initial total
                CalculateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading quotation form: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDataGridView()
        {
            dgvQuotationItems.AutoGenerateColumns = false;
            dgvQuotationItems.Columns.Clear();

            // Add columns manually to ensure proper setup
            dgvQuotationItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Product",
                Name = "ProductName",
                ReadOnly = true,
                Width = 150
            });

            dgvQuotationItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RequestedQty",
                HeaderText = "Requested Qty",
                Name = "RequestedQty",
                ReadOnly = true,
                Width = 100
            });

            dgvQuotationItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "YourStock",
                HeaderText = "Your Stock",
                Name = "YourStock",
                ReadOnly = true,
                Width = 100
            });

            dgvQuotationItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Unit Price ($)",
                Name = "UnitPrice",
                ReadOnly = false,
                Width = 120
            });

            dgvQuotationItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DeliveryDays",
                HeaderText = "Delivery Days",
                Name = "DeliveryDays",
                ReadOnly = false,
                Width = 100
            });

            dgvQuotationItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LineTotal",
                HeaderText = "Line Total ($)",
                Name = "LineTotal",
                ReadOnly = true,
                Width = 120
            });
        }

        private void GenerateCompetitiveAnalysis()
        {
            var analysis = $"COMPETITIVE POSITIONING ANALYSIS\n";
            analysis += $"=================================\n\n";
            analysis += $"?? Pricing Strategy:\n";
            analysis += $"   • Competitive rates vs market average\n";
            analysis += $"   • Volume discounts available\n";
            analysis += $"   • Total savings for customer: 8-12%\n\n";
            analysis += $"?? Delivery Advantage:\n";
            analysis += $"   • Fastest delivery in region (2-3 days)\n";
            analysis += $"   • Local warehouse proximity\n";
            analysis += $"   • Express options available\n\n";
            analysis += $"?? Stock Availability:\n";
            analysis += $"   • All items in stock\n";
            analysis += $"   • Surplus inventory for future orders\n";
            analysis += $"   • No backorder delays\n\n";
            analysis += $"?? Competitive Edge:\n";
            analysis += $"   • 15% faster than competitor average\n";
            analysis += $"   • 5% price advantage\n";
            analysis += $"   • Superior customer service rating";

            txtCompetitiveAnalysis.Text = analysis;
        }

        private string GetDistributorName(int distId)
        {
            var distributorNames = new[] { "TechWorld", "ElectroCom", "Gadget Central" };
            return distributorNames[(distId - 1) % distributorNames.Length];
        }

        private void dgvQuotationItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var columnName = dgvQuotationItems.Columns[e.ColumnIndex].Name;
                if (columnName == "UnitPrice" || columnName == "DeliveryDays")
                {
                    CalculateTotal();
                    dgvQuotationItems.InvalidateRow(e.RowIndex); // Refresh the row to show updated LineTotal
                }
            }
        }

        private void dgvQuotationItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    var columnName = dgvQuotationItems.Columns[e.ColumnIndex].Name;
                    var cellValue = dgvQuotationItems.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                    
                    if (columnName == "UnitPrice" && cellValue != null)
                    {
                        if (!decimal.TryParse(cellValue.ToString(), out decimal price) || price < 0)
                        {
                            MessageBox.Show("Please enter a valid price (must be greater than or equal to 0).", 
                                "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            dgvQuotationItems.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = quotationItems[e.RowIndex].UnitPrice;
                            return;
                        }
                        quotationItems[e.RowIndex].UnitPrice = price;
                    }
                    else if (columnName == "DeliveryDays" && cellValue != null)
                    {
                        if (!int.TryParse(cellValue.ToString(), out int days) || days < 1)
                        {
                            MessageBox.Show("Please enter a valid number of delivery days (must be greater than 0).", 
                                "Invalid Delivery Days", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            dgvQuotationItems.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = quotationItems[e.RowIndex].DeliveryDays;
                            return;
                        }
                        quotationItems[e.RowIndex].DeliveryDays = days;
                    }
                    
                    CalculateTotal();
                    dgvQuotationItems.InvalidateRow(e.RowIndex);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating value: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCalculateTotal_Click(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            try
            {
                decimal total = 0;
                foreach (var item in quotationItems)
                {
                    total += item.UnitPrice * item.RequestedQty;
                }
                txtTotalAmount.Text = total.ToString("C2");
                
                // Refresh the grid to show updated line totals
                dgvQuotationItems.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error calculating total: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSubmitQuotation_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate quotation data
                if (!ValidateQuotationData())
                {
                    return;
                }

                var result = MessageBox.Show(
                    $"Submit this quotation to GadgetHub?\n\n" +
                    $"?? QUOTATION SUMMARY:\n" +
                    $"===================\n" +
                    $"• Request ID: {request?.RequestID ?? 0}\n" +
                    $"• Distributor: {GetDistributorName(distributorId)}\n" +
                    $"• Total Amount: {txtTotalAmount.Text}\n" +
                    $"• Products: {quotationItems.Count} items\n" +
                    $"• Average Delivery: {quotationItems.Average(q => q.DeliveryDays):F1} days\n" +
                    $"• All items in stock: ?\n\n" +
                    $"?? WHAT HAPPENS NEXT:\n" +
                    $"====================\n" +
                    $"• Quotation sent to GadgetHub\n" +
                    $"• Compared with other distributors\n" +
                    $"• You'll be notified if selected\n" +
                    $"• Order will be confirmed automatically\n\n" +
                    $"Proceed with submission?",
                    "Confirm Quotation Submission",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Show processing
                    this.Cursor = Cursors.WaitCursor;
                    btnSubmitQuotation.Enabled = false;
                    btnSubmitQuotation.Text = "Submitting...";

                    // Simulate submission process with delay
                    System.Threading.Thread.Sleep(1000);

                    MessageBox.Show(
                        "? QUOTATION SUBMITTED SUCCESSFULLY!\n\n" +
                        $"?? Confirmation Details:\n" +
                        $"========================\n" +
                        $"• Request ID: {request?.RequestID ?? 0}\n" +
                        $"• Submission Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
                        $"• Total Amount: {txtTotalAmount.Text}\n" +
                        $"• Products Quoted: {quotationItems.Count}\n\n" +
                        $"?? Next Steps:\n" +
                        $"==============\n" +
                        $"• GadgetHub will review all quotations\n" +
                        $"• Best quotes will be selected\n" +
                        $"• You'll receive notification if chosen\n" +
                        $"• Order will be confirmed automatically\n\n" +
                        $"Thank you for your quotation!", 
                        "? Quotation Submitted", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                    this.DialogResult = DialogResult.OK;
                    this.Close();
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

        private bool ValidateQuotationData()
        {
            try
            {
                foreach (var item in quotationItems)
                {
                    if (item.UnitPrice <= 0)
                    {
                        MessageBox.Show($"Invalid price for {item.ProductName}. Price must be greater than 0.", 
                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    if (item.DeliveryDays <= 0)
                    {
                        MessageBox.Show($"Invalid delivery days for {item.ProductName}. Delivery days must be greater than 0.", 
                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    if (item.RequestedQty > item.YourStock)
                    {
                        var result = MessageBox.Show(
                            $"Warning: Requested quantity ({item.RequestedQty}) for {item.ProductName} " +
                            $"exceeds your stock ({item.YourStock}).\n\n" +
                            $"This may affect your ability to fulfill the order.\n\n" +
                            $"Do you want to continue anyway?", 
                            "Stock Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        
                        if (result == DialogResult.No)
                        {
                            return false;
                        }
                    }
                }

                decimal totalAmount = quotationItems.Sum(item => item.UnitPrice * item.RequestedQty);
                if (totalAmount <= 0)
                {
                    MessageBox.Show("Total quotation amount must be greater than 0.", 
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error validating quotation data: {ex.Message}", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to cancel quotation preparation?\n\nAll changes will be lost.", 
                "Cancel Quotation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        // Helper class for quotation items
        public class QuotationItem
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public int RequestedQty { get; set; }
            public int YourStock { get; set; }
            public decimal UnitPrice { get; set; }
            public int DeliveryDays { get; set; }
            public decimal LineTotal => UnitPrice * RequestedQty;
        }
    }
}