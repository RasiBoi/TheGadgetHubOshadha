using GadgetHub.Data;
using GadjetHubBackend.Controller;
using GadjetHubBackend.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;

// This namespace should match your backend project's default namespace
namespace GadgetHubBackend
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class GadgetHubService : WebService
    {
        private readonly GadgetHubController _hubController = new GadgetHubController();
        private readonly DistributorController _distributorController = new DistributorController();

        [WebMethod]
        public SystemUser Login(string username, string password)
        {
            try
            {
                var cmd = new SqlCommand("SELECT UserID, Username, UserRole, DistributorID FROM SystemUsers WHERE Username = @user AND PasswordHash = @pass");
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", password);

                DataTable dt = DataAccessLayer.ExecuteQuery(cmd);
                if (dt.Rows.Count > 0)
                {
                    var user = new SystemUser
                    {
                        UserID = (int)dt.Rows[0]["UserID"],
                        Username = dt.Rows[0]["Username"].ToString(),
                        UserRole = dt.Rows[0]["UserRole"].ToString(),
                    };
                    if (dt.Rows[0]["DistributorID"] != DBNull.Value)
                    {
                        user.DistributorID = (int)dt.Rows[0]["DistributorID"];
                    }
                    return user;
                }
                return null;
            }
            catch (Exception ex)
            {
                // Log the error and return null
                System.Diagnostics.Debug.WriteLine($"Login error: {ex.Message}");
                return null;
            }
        }

        [WebMethod]
        public string TestDatabaseConnection()
        {
            try
            {
                var cmd = new SqlCommand("SELECT COUNT(*) FROM SystemUsers");
                var result = DataAccessLayer.ExecuteScalar(cmd);
                return $"Database connection successful. Found {result} users in SystemUsers table.";
            }
            catch (Exception ex)
            {
                return $"Database connection failed: {ex.Message}";
            }
        }

        [WebMethod]
        public List<SystemUser> GetAllUsers()
        {
            try
            {
                var cmd = new SqlCommand("SELECT UserID, Username, UserRole, DistributorID FROM SystemUsers");
                DataTable dt = DataAccessLayer.ExecuteQuery(cmd);
                var users = new List<SystemUser>();
                
                foreach (DataRow row in dt.Rows)
                {
                    var user = new SystemUser
                    {
                        UserID = (int)row["UserID"],
                        Username = row["Username"].ToString(),
                        UserRole = row["UserRole"].ToString(),
                    };
                    if (row["DistributorID"] != DBNull.Value)
                    {
                        user.DistributorID = (int)row["DistributorID"];
                    }
                    users.Add(user);
                }
                return users;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllUsers error: {ex.Message}");
                return new List<SystemUser>();
            }
        }

        [WebMethod]
        public List<Product> GetAllProducts()
        {
            try
            {
                var productCmd = new SqlCommand("SELECT ProductID, ProductName, Description FROM Products");
                DataTable dt = DataAccessLayer.ExecuteQuery(productCmd);
                var productList = new List<Product>();
                foreach (DataRow row in dt.Rows)
                {
                    productList.Add(new Product
                    {
                        ProductID = (int)row["ProductID"],
                        ProductName = row["ProductName"].ToString(),
                        Description = row["Description"].ToString()
                    });
                }
                return productList;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllProducts error: {ex.Message}");
                return new List<Product>();
            }
        }

        [WebMethod]
        public int SubmitCustomerOrder(CustomerOrder order)
        {
            try
            {
                return _hubController.CreateNewOrderAndQuoteRequest(order);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SubmitCustomerOrder error: {ex.Message}");
                return -1;
            }
        }

        [WebMethod]
        public List<QuotationRequest> GadgetHub_GetPendingRequests()
        {
            try
            {
                var cmd = new SqlCommand(@"
                    SELECT qr.RequestID, qr.CustomerOrderID, co.CustomerName, qr.RequestDate, qr.Status 
                    FROM QuotationRequests qr
                    JOIN CustomerOrders co ON qr.CustomerOrderID = co.CustomerOrderID
                    WHERE qr.Status = 'Pending'");

                DataTable dt = DataAccessLayer.ExecuteQuery(cmd);
                var requests = new List<QuotationRequest>();
                foreach (DataRow row in dt.Rows)
                {
                    requests.Add(new QuotationRequest
                    {
                        RequestID = (int)row["RequestID"],
                        CustomerOrderID = (int)row["CustomerOrderID"],
                        CustomerName = row["CustomerName"].ToString(),
                        RequestDate = (DateTime)row["RequestDate"],
                        Status = row["Status"].ToString()
                    });
                }
                return requests;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GadgetHub_GetPendingRequests error: {ex.Message}");
                return new List<QuotationRequest>();
            }
        }

        [WebMethod]
        public List<QuotationResponse> GetFinalQuotationsForRequest(int requestId)
        {
            try
            {
                return _hubController.GetQuotationResponses(requestId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetFinalQuotationsForRequest error: {ex.Message}");
                return new List<QuotationResponse>();
            }
        }

        [WebMethod]
        public string GadgetHub_ConfirmOrder(int customerOrderId, QuotationResponse bestQuote)
        {
            try
            {
                return _hubController.ConfirmOrderWithBestQuote(customerOrderId, bestQuote);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GadgetHub_ConfirmOrder error: {ex.Message}");
                return $"Error confirming order: {ex.Message}";
            }
        }

        [WebMethod]
        public List<QuotationRequest> GetPendingRequestsForDistributor(int distributorId)
        {
            try
            {
                return _distributorController.GetPendingQuoteRequests(distributorId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetPendingRequestsForDistributor error: {ex.Message}");
                return new List<QuotationRequest>();
            }
        }

        [WebMethod]
        public void SubmitDistributorQuotation(int requestId, int distributorId)
        {
            try
            {
                _distributorController.SubmitQuotation(requestId, distributorId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SubmitDistributorQuotation error: {ex.Message}");
                throw new Exception($"Error submitting quotation: {ex.Message}");
            }
        }

        [WebMethod]
        public CustomerOrder Customer_GetOrderStatus(int customerOrderId)
        {
            try
            {
                var cmd = new SqlCommand("SELECT Status, CustomerName FROM CustomerOrders WHERE CustomerOrderID = @ID");
                cmd.Parameters.AddWithValue("@ID", customerOrderId);
                DataTable dt = DataAccessLayer.ExecuteQuery(cmd);
                if (dt.Rows.Count > 0)
                {
                    return new CustomerOrder { Status = dt.Rows[0]["Status"].ToString(), CustomerName = dt.Rows[0]["CustomerName"].ToString() };
                }
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Customer_GetOrderStatus error: {ex.Message}");
                return null;
            }
        }

        [WebMethod]
        public List<string> GetDistributorNames()
        {
            try
            {
                var cmd = new SqlCommand("SELECT DistributorName FROM Distributors ORDER BY DistributorName");
                DataTable dt = DataAccessLayer.ExecuteQuery(cmd);
                var distributors = new List<string>();
                foreach (DataRow row in dt.Rows)
                {
                    distributors.Add(row["DistributorName"].ToString());
                }
                return distributors;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetDistributorNames error: {ex.Message}");
                return new List<string>();
            }
        }

        [WebMethod]
        public string GetDistributorNameById(int distributorId)
        {
            try
            {
                var cmd = new SqlCommand("SELECT DistributorName FROM Distributors WHERE DistributorID = @ID");
                cmd.Parameters.AddWithValue("@ID", distributorId);
                DataTable dt = DataAccessLayer.ExecuteQuery(cmd);
                if (dt.Rows.Count > 0)
                {
                    return dt.Rows[0]["DistributorName"].ToString();
                }
                return "Unknown Distributor";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetDistributorNameById error: {ex.Message}");
                return "Unknown Distributor";
            }
        }
    }
}
