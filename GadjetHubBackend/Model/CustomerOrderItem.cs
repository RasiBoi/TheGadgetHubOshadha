using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GadjetHubBackend.Model
{
    public class CustomerOrderItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } // For display purposes
        public int Quantity { get; set; }
    }
}