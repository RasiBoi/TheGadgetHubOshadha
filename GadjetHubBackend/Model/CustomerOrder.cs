using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GadjetHubBackend.Model
{
    public class CustomerOrder
    {
        public int CustomerOrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public string Status { get; set; }
        public List<CustomerOrderItem> Items { get; set; }
    }
}