using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GadjetHubBackend.Model
{
    public class QuotationResponse
    {
        public int DistributorID { get; set; }
        public string DistributorName { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal QuotedPrice { get; set; }
        public int AvailableQuantity { get; set; }
        public int DeliveryEstimateDays { get; set; }

        // --- NEW PROPERTY ---
        // We need to know how many the customer originally asked for.
        public int RequestedQuantity { get; set; }
    }
}