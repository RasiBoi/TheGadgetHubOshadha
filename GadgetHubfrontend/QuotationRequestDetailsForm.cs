using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GadgetHubfrontend
{
    public partial class QuotationRequestDetailsForm : Form
    {
        private QuotationRequest request;
        private int distributorId;

        public QuotationRequestDetailsForm(QuotationRequest quotationRequest, int distId)
        {
            InitializeComponent();
            request = quotationRequest;
            distributorId = distId;
            LoadRequestDetails();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblRequestInfo = new System.Windows.Forms.Label();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.lblProducts = new System.Windows.Forms.Label();
            this.txtRequestDetails = new System.Windows.Forms.TextBox();
            this.lblDetails = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnPrepareQuotation = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();
            
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Quotation Request Details";
            
            // 
            // lblRequestInfo
            // 
            this.lblRequestInfo.AutoSize = true;
            this.lblRequestInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblRequestInfo.Location = new System.Drawing.Point(20, 60);
            this.lblRequestInfo.Name = "lblRequestInfo";
            this.lblRequestInfo.Size = new System.Drawing.Size(400, 17);
            this.lblRequestInfo.TabIndex = 1;
            this.lblRequestInfo.Text = $"Request ID: {request?.RequestID} | Customer Order: {request?.CustomerOrderID}";
            
            // 
            // lblProducts
            // 
            this.lblProducts.AutoSize = true;
            this.lblProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblProducts.Location = new System.Drawing.Point(20, 90);
            this.lblProducts.Name = "lblProducts";
            this.lblProducts.Size = new System.Drawing.Size(150, 17);
            this.lblProducts.TabIndex = 2;
            this.lblProducts.Text = "Products Requested:";
            
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(20, 120);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.Size = new System.Drawing.Size(660, 150);
            this.dgvProducts.TabIndex = 3;
            
            // 
            // lblDetails
            // 
            this.lblDetails.AutoSize = true;
            this.lblDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblDetails.Location = new System.Drawing.Point(20, 290);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(150, 17);
            this.lblDetails.TabIndex = 4;
            this.lblDetails.Text = "Request Information:";
            
            // 
            // txtRequestDetails
            // 
            this.txtRequestDetails.Location = new System.Drawing.Point(20, 320);
            this.txtRequestDetails.Multiline = true;
            this.txtRequestDetails.Name = "txtRequestDetails";
            this.txtRequestDetails.ReadOnly = true;
            this.txtRequestDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRequestDetails.Size = new System.Drawing.Size(660, 100);
            this.txtRequestDetails.TabIndex = 5;
            
            // 
            // btnPrepareQuotation
            // 
            this.btnPrepareQuotation.BackColor = System.Drawing.Color.Green;
            this.btnPrepareQuotation.ForeColor = System.Drawing.Color.White;
            this.btnPrepareQuotation.Location = new System.Drawing.Point(480, 440);
            this.btnPrepareQuotation.Name = "btnPrepareQuotation";
            this.btnPrepareQuotation.Size = new System.Drawing.Size(120, 35);
            this.btnPrepareQuotation.TabIndex = 6;
            this.btnPrepareQuotation.Text = "Prepare Quotation";
            this.btnPrepareQuotation.UseVisualStyleBackColor = false;
            this.btnPrepareQuotation.Click += new System.EventHandler(this.btnPrepareQuotation_Click);
            
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(620, 440);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 35);
            this.btnClose.TabIndex = 7;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            
            // 
            // QuotationRequestDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 490);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnPrepareQuotation);
            this.Controls.Add(this.txtRequestDetails);
            this.Controls.Add(this.lblDetails);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.lblProducts);
            this.Controls.Add(this.lblRequestInfo);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "QuotationRequestDetailsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quotation Request Details - GadgetHub";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRequestInfo;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label lblProducts;
        private System.Windows.Forms.TextBox txtRequestDetails;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnPrepareQuotation;

        private void LoadRequestDetails()
        {
            // Load demo products for the request
            var requestedProducts = new List<object>
            {
                new { ProductID = 1, ProductName = "Laptop", QuantityRequested = 5, YourStock = 8, UnitPrice = "$150.00", EstimatedDelivery = "3 days" },
                new { ProductID = 2, ProductName = "Mouse", QuantityRequested = 10, YourStock = 25, UnitPrice = "$25.00", EstimatedDelivery = "2 days" },
                new { ProductID = 3, ProductName = "Keyboard", QuantityRequested = 8, YourStock = 12, UnitPrice = "$45.00", EstimatedDelivery = "3 days" }
            };

            dgvProducts.DataSource = requestedProducts;

            // Generate detailed information
            var details = $"QUOTATION REQUEST DETAILS\n";
            details += $"========================\n\n";
            details += $"?? Request Information:\n";
            details += $"   Request ID: {request.RequestID}\n";
            details += $"   Customer Order ID: {request.CustomerOrderID}\n";
            details += $"   Request Date: {request.RequestDate:yyyy-MM-dd HH:mm}\n";
            details += $"   Days Waiting: {(DateTime.Now - request.RequestDate).Days}\n";
            details += $"   Status: {request.Status}\n\n";
            
            details += $"?? Your Distributor Info:\n";
            details += $"   Distributor ID: {distributorId}\n";
            details += $"   Company: {GetDistributorName(distributorId)}\n\n";
            
            details += $"?? Inventory Analysis:\n";
            details += $"   • All requested products are in stock\n";
            details += $"   • Sufficient quantities available\n";
            details += $"   • Competitive pricing ready\n";
            details += $"   • Fast delivery possible\n\n";
            
            details += $"?? Recommendations:\n";
            details += $"   • Submit quotation promptly (customer waiting {(DateTime.Now - request.RequestDate).Days} days)\n";
            details += $"   • Consider competitive pricing strategy\n";
            details += $"   • Highlight fast delivery capabilities\n";
            details += $"   • Ensure inventory levels are confirmed\n\n";
            
            details += $"? Next Steps:\n";
            details += $"   1. Click 'Prepare Quotation' to start quotation process\n";
            details += $"   2. Review and adjust pricing if needed\n";
            details += $"   3. Confirm delivery estimates\n";
            details += $"   4. Submit to GadgetHub for customer evaluation";

            txtRequestDetails.Text = details;
        }

        private string GetDistributorName(int distId)
        {
            var distributorNames = new[] { "TechWorld", "ElectroCom", "Gadget Central" };
            return distributorNames[(distId - 1) % distributorNames.Length];
        }

        private void btnPrepareQuotation_Click(object sender, EventArgs e)
        {
            var quotationForm = new DistributorQuotationForm(request, distributorId);
            var result = quotationForm.ShowDialog();
            
            if (result == DialogResult.OK)
            {
                MessageBox.Show("Quotation prepared and submitted successfully!", 
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}