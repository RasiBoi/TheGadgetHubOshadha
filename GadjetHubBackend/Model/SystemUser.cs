using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GadjetHubBackend.Model
{
    public class SystemUser
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string UserRole { get; set; }
        public int? DistributorID { get; set; } // Nullable, as GadgetHub users aren't distributors
    }
}