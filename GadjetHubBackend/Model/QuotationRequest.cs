using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GadjetHubBackend.Model
{
    public class QuotationRequest
    {
        public int RequestID { get; set; }
        public int CustomerOrderID { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; }
        public List<CustomerOrderItem> Items { get; set; } // The items being quoted
        public string CustomerName { get; set; }
    }
}