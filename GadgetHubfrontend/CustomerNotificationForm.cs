using System;
using System.Drawing;
using System.Windows.Forms;

namespace GadgetHubfrontend
{
    public partial class CustomerNotificationForm : Form
    {
        private string orderNumber;
        private string distributorName;
        private decimal totalAmount;
        private int deliveryDays;

        public CustomerNotificationForm(string orderNum, string distributor, decimal total, int delivery)
        {
            InitializeComponent();
            orderNumber = orderNum;
            distributorName = distributor;
            totalAmount = total;
            deliveryDays = delivery;
            LoadNotificationDetails();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtNotificationMessage = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblIcon = new System.Windows.Forms.Label();
            this.SuspendLayout();
            
            // 
            // lblIcon
            // 
            this.lblIcon.AutoSize = true;
            this.lblIcon.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.lblIcon.ForeColor = System.Drawing.Color.Green;
            this.lblIcon.Location = new System.Drawing.Point(20, 20);
            this.lblIcon.Name = "lblIcon";
            this.lblIcon.Size = new System.Drawing.Size(50, 37);
            this.lblIcon.TabIndex = 0;
            this.lblIcon.Text = "?";
            
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Green;
            this.lblTitle.Location = new System.Drawing.Point(80, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 26);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Order Confirmation Received!";
            
            // 
            // txtNotificationMessage
            // 
            this.txtNotificationMessage.BackColor = System.Drawing.Color.LightGreen;
            this.txtNotificationMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtNotificationMessage.Location = new System.Drawing.Point(20, 80);
            this.txtNotificationMessage.Multiline = true;
            this.txtNotificationMessage.Name = "txtNotificationMessage";
            this.txtNotificationMessage.ReadOnly = true;
            this.txtNotificationMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotificationMessage.Size = new System.Drawing.Size(560, 350);
            this.txtNotificationMessage.TabIndex = 2;
            
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(505, 450);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 30);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            
            // 
            // CustomerNotificationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(600, 500);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtNotificationMessage);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblIcon);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerNotificationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GadgetHub - Order Confirmation";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtNotificationMessage;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblIcon;

        private void LoadNotificationDetails()
        {
            var estimatedDelivery = DateTime.Now.AddDays(deliveryDays);
            var trackingNumber = $"GH{DateTime.Now:yyyyMMdd}{new Random().Next(1000, 9999)}";

            var message = $"Dear Valued Customer,\n\n";
            message += $"?? GREAT NEWS! Your order has been confirmed and is being processed!\n\n";
            message += $"ORDER CONFIRMATION DETAILS\n";
            message += $"==========================\n\n";
            message += $"?? Order Information:\n";
            message += $"   Order Number: {orderNumber}\n";
            message += $"   Confirmation Date: {DateTime.Now:yyyy-MM-dd HH:mm}\n";
            message += $"   Status: CONFIRMED ?\n\n";
            message += $"?? Distributor Information:\n";
            message += $"   Selected Distributor: {distributorName}\n";
            message += $"   Why Selected: Best combination of price, delivery time, and availability\n\n";
            message += $"?? Financial Details:\n";
            message += $"   Total Order Amount: ${totalAmount:F2}\n";
            message += $"   Payment Status: Pending (will be processed upon delivery)\n\n";
            message += $"?? Delivery Information:\n";
            message += $"   Estimated Delivery: {estimatedDelivery:yyyy-MM-dd} ({deliveryDays} business days)\n";
            message += $"   Tracking Number: {trackingNumber}\n";
            message += $"   Delivery Method: Standard shipping with tracking\n\n";
            message += $"?? What Happens Next:\n";
            message += $"   1. Your order is being prepared by {distributorName}\n";
            message += $"   2. You will receive shipping notification within 24 hours\n";
            message += $"   3. Track your order using the tracking number above\n";
            message += $"   4. Delivery will be made to your specified address\n\n";
            message += $"?? Order Tracking:\n";
            message += $"   • Login to your customer dashboard anytime\n";
            message += $"   • Use Order Number: {orderNumber}\n";
            message += $"   • Real-time status updates available\n";
            message += $"   • SMS/Email notifications will follow\n\n";
            message += $"??? Our Guarantee:\n";
            message += $"   ? Quality products from verified distributors\n";
            message += $"   ? Competitive pricing through our quotation system\n";
            message += $"   ? Reliable delivery with full tracking\n";
            message += $"   ? Customer support throughout the process\n\n";
            message += $"?? Need Help?\n";
            message += $"   Customer Service: 1-800-GADGET-HUB\n";
            message += $"   Email: support@gadgethub.com\n";
            message += $"   Hours: Monday-Friday 8AM-6PM\n\n";
            message += $"Thank you for choosing GadgetHub!\n";
            message += $"We appreciate your business and trust.\n\n";
            message += $"Best regards,\n";
            message += $"The GadgetHub Team\n";
            message += $"\"Connecting you to the best technology deals!\"";

            txtNotificationMessage.Text = message;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}