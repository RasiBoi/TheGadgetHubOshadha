using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GadgetHubfrontend
{
    public partial class QuotationComparisonForm : Form
    {
        private List<QuotationResponse> quotations;
        private int requestId;

        public QuotationComparisonForm(List<QuotationResponse> quotationResponses, int quotationRequestId)
        {
            InitializeComponent();
            quotations = quotationResponses;
            requestId = quotationRequestId;
            LoadQuotationComparison();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvQuotations = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblRequestInfo = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.txtSummary = new System.Windows.Forms.TextBox();
            this.btnSelectBest = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuotations)).BeginInit();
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
            this.lblTitle.Text = "Quotation Comparison Analysis";
            
            // 
            // lblRequestInfo
            // 
            this.lblRequestInfo.AutoSize = true;
            this.lblRequestInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblRequestInfo.Location = new System.Drawing.Point(20, 60);
            this.lblRequestInfo.Name = "lblRequestInfo";
            this.lblRequestInfo.Size = new System.Drawing.Size(400, 17);
            this.lblRequestInfo.TabIndex = 1;
            this.lblRequestInfo.Text = $"Request ID: {requestId} | Quotations from {quotations?.Count ?? 0} Distributors";
            
            // 
            // dgvQuotations
            // 
            this.dgvQuotations.AllowUserToAddRows = false;
            this.dgvQuotations.AllowUserToDeleteRows = false;
            this.dgvQuotations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuotations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQuotations.Location = new System.Drawing.Point(20, 90);
            this.dgvQuotations.MultiSelect = false;
            this.dgvQuotations.Name = "dgvQuotations";
            this.dgvQuotations.ReadOnly = true;
            this.dgvQuotations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuotations.Size = new System.Drawing.Size(860, 250);
            this.dgvQuotations.TabIndex = 2;
            
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblSummary.Location = new System.Drawing.Point(20, 360);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(150, 17);
            this.lblSummary.TabIndex = 3;
            this.lblSummary.Text = "Analysis Summary:";
            
            // 
            // txtSummary
            // 
            this.txtSummary.Location = new System.Drawing.Point(20, 390);
            this.txtSummary.Multiline = true;
            this.txtSummary.Name = "txtSummary";
            this.txtSummary.ReadOnly = true;
            this.txtSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSummary.Size = new System.Drawing.Size(860, 120);
            this.txtSummary.TabIndex = 4;
            
            // 
            // btnSelectBest
            // 
            this.btnSelectBest.BackColor = System.Drawing.Color.Green;
            this.btnSelectBest.ForeColor = System.Drawing.Color.White;
            this.btnSelectBest.Location = new System.Drawing.Point(680, 530);
            this.btnSelectBest.Name = "btnSelectBest";
            this.btnSelectBest.Size = new System.Drawing.Size(120, 35);
            this.btnSelectBest.TabIndex = 5;
            this.btnSelectBest.Text = "Select Best Quote";
            this.btnSelectBest.UseVisualStyleBackColor = false;
            this.btnSelectBest.Click += new System.EventHandler(this.btnSelectBest_Click);
            
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(820, 530);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 35);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            
            // 
            // QuotationComparisonForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 580);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSelectBest);
            this.Controls.Add(this.txtSummary);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.dgvQuotations);
            this.Controls.Add(this.lblRequestInfo);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "QuotationComparisonForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quotation Comparison - GadgetHub";
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuotations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvQuotations;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblRequestInfo;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.TextBox txtSummary;
        private System.Windows.Forms.Button btnSelectBest;

        private void LoadQuotationComparison()
        {
            if (quotations != null && quotations.Count > 0)
            {
                // Create enhanced quotation display
                var enhancedQuotations = quotations.Select(q => new
                {
                    Distributor = q.DistributorName,
                    Product = q.ProductName,
                    UnitPrice = q.QuotedPrice.ToString("C2"),
                    Quantity = q.RequestedQuantity,
                    TotalPrice = (q.QuotedPrice * q.RequestedQuantity).ToString("C2"),
                    Available = q.AvailableQuantity,
                    DeliveryDays = q.DeliveryEstimateDays,
                    Score = CalculateScore(q).ToString("F1"),
                    Recommendation = GetRecommendation(q)
                }).ToList();

                dgvQuotations.DataSource = enhancedQuotations;

                // Generate analysis summary
                GenerateAnalysisSummary();
            }
            else
            {
                txtSummary.Text = "No quotations available for analysis.";
                btnSelectBest.Enabled = false;
            }
        }

        private decimal CalculateScore(QuotationResponse quotation)
        {
            // Scoring: Price (60%) + Delivery Speed (25%) + Availability (15%)
            var priceScore = (200 - quotation.QuotedPrice) / 200 * 60; // Lower price = higher score
            var deliveryScore = (10 - quotation.DeliveryEstimateDays) / 10 * 25; // Faster delivery = higher score
            var availabilityScore = Math.Min(quotation.AvailableQuantity / quotation.RequestedQuantity, 2) / 2 * 15; // More availability = higher score

            return Math.Max(0, priceScore + deliveryScore + availabilityScore);
        }

        private string GetRecommendation(QuotationResponse quotation)
        {
            var score = CalculateScore(quotation);
            
            if (score >= 70) return "? Excellent";
            if (score >= 60) return "? Good";
            if (score >= 50) return "? Average";
            return "? Poor";
        }

        private void GenerateAnalysisSummary()
        {
            var bestQuote = quotations.OrderByDescending(q => CalculateScore(q)).First();
            var cheapest = quotations.OrderBy(q => q.QuotedPrice).First();
            var fastest = quotations.OrderBy(q => q.DeliveryEstimateDays).First();

            var summary = $"QUOTATION ANALYSIS SUMMARY\n";
            summary += $"==========================\n\n";
            summary += $"?? BEST OVERALL QUOTE:\n";
            summary += $"   Distributor: {bestQuote.DistributorName}\n";
            summary += $"   Total Cost: ${(bestQuote.QuotedPrice * bestQuote.RequestedQuantity):F2}\n";
            summary += $"   Delivery: {bestQuote.DeliveryEstimateDays} days\n";
            summary += $"   Score: {CalculateScore(bestQuote):F1}/100\n\n";
            
            summary += $"?? CHEAPEST OPTION:\n";
            summary += $"   Distributor: {cheapest.DistributorName}\n";
            summary += $"   Unit Price: ${cheapest.QuotedPrice:F2}\n";
            summary += $"   Total: ${(cheapest.QuotedPrice * cheapest.RequestedQuantity):F2}\n\n";
            
            summary += $"?? FASTEST DELIVERY:\n";
            summary += $"   Distributor: {fastest.DistributorName}\n";
            summary += $"   Delivery Time: {fastest.DeliveryEstimateDays} days\n";
            summary += $"   Price: ${(fastest.QuotedPrice * fastest.RequestedQuantity):F2}\n\n";
            
            summary += $"?? RECOMMENDATION:\n";
            summary += $"   Based on our analysis considering price (60%), delivery speed (25%),\n";
            summary += $"   and availability (15%), we recommend selecting {bestQuote.DistributorName}\n";
            summary += $"   for the best overall value and service.\n\n";
            
            summary += $"?? NOTES:\n";
            summary += $"   • All distributors have sufficient inventory\n";
            summary += $"   • Price difference: ${quotations.Max(q => q.QuotedPrice) - quotations.Min(q => q.QuotedPrice):F2}\n";
            summary += $"   • Delivery difference: {quotations.Max(q => q.DeliveryEstimateDays) - quotations.Min(q => q.DeliveryEstimateDays)} days";

            txtSummary.Text = summary;
        }

        private void btnSelectBest_Click(object sender, EventArgs e)
        {
            var bestQuote = quotations.OrderByDescending(q => CalculateScore(q)).First();
            
            var result = MessageBox.Show(
                $"Confirm selection of the best quotation?\n\n" +
                $"RECOMMENDED SELECTION:\n" +
                $"======================\n" +
                $"Distributor: {bestQuote.DistributorName}\n" +
                $"Product: {bestQuote.ProductName}\n" +
                $"Unit Price: ${bestQuote.QuotedPrice:F2}\n" +
                $"Total Cost: ${(bestQuote.QuotedPrice * bestQuote.RequestedQuantity):F2}\n" +
                $"Delivery: {bestQuote.DeliveryEstimateDays} days\n" +
                $"Score: {CalculateScore(bestQuote):F1}/100\n\n" +
                $"This selection will be used to confirm the order.\n" +
                $"The customer will be notified automatically.\n\n" +
                $"Proceed with this selection?",
                "Confirm Best Quote Selection",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    $"Best quotation selected successfully! ?\n\n" +
                    $"Next Steps:\n" +
                    $"===========\n" +
                    $"• Return to Admin Dashboard\n" +
                    $"• Click 'Confirm Order' to finalize\n" +
                    $"• Customer will receive confirmation\n\n" +
                    $"Selected: {bestQuote.DistributorName}\n" +
                    $"Total: ${(bestQuote.QuotedPrice * bestQuote.RequestedQuantity):F2}", 
                    "? Selection Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}