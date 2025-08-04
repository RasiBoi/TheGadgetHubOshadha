using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GadgetHubfrontend
{
    public partial class QuotationViewForm : Form
    {
        private List<QuotationResponse> quotations;
        private QuotationRequest request;

        public QuotationViewForm(List<QuotationResponse> quotationResponses, QuotationRequest quotationRequest)
        {
            InitializeComponent();
            quotations = quotationResponses;
            request = quotationRequest;
            LoadQuotations();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvQuotations = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblRequestInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuotations)).BeginInit();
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
            this.lblTitle.Text = "Quotation Responses";
            
            // 
            // lblRequestInfo
            // 
            this.lblRequestInfo.AutoSize = true;
            this.lblRequestInfo.Location = new System.Drawing.Point(20, 50);
            this.lblRequestInfo.Name = "lblRequestInfo";
            this.lblRequestInfo.Size = new System.Drawing.Size(300, 13);
            this.lblRequestInfo.TabIndex = 1;
            this.lblRequestInfo.Text = $"Request ID: {request?.RequestID} | Customer Order: {request?.CustomerOrderID}";
            
            // 
            // dgvQuotations
            // 
            this.dgvQuotations.AllowUserToAddRows = false;
            this.dgvQuotations.AllowUserToDeleteRows = false;
            this.dgvQuotations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuotations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQuotations.Location = new System.Drawing.Point(20, 80);
            this.dgvQuotations.MultiSelect = false;
            this.dgvQuotations.Name = "dgvQuotations";
            this.dgvQuotations.ReadOnly = true;
            this.dgvQuotations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuotations.Size = new System.Drawing.Size(760, 300);
            this.dgvQuotations.TabIndex = 2;
            
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(705, 400);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 30);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            
            // 
            // QuotationViewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dgvQuotations);
            this.Controls.Add(this.lblRequestInfo);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "QuotationViewForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View Quotations";
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuotations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvQuotations;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblRequestInfo;

        private void LoadQuotations()
        {
            if (quotations != null && quotations.Count > 0)
            {
                dgvQuotations.DataSource = quotations;
            }
            else
            {
                MessageBox.Show("No quotations available for this request.", "No Quotations", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}