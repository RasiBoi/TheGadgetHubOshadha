using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GadjetHubBackend.Model
{
    public class PurchaseOrder
    {
        public int PurchaseOrderID { get; set; }
        public int DistributorID { get; set; }
        public string DistributorName { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public string DistributorConfirmationID { get; set; }
        public List<PurchaseOrderItem> Items { get; set; }
    }
}