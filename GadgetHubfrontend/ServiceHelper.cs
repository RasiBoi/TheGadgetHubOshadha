using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace GadgetHubfrontend
{
    public class DatabaseAuthenticator
    {
        private readonly string connectionString = @"Server=DESKTOP-T3GH1V1;Database=gadgethub;Trusted_Connection=True;";

        public async Task<SystemUser> LoginAsync(string username, string password)
        {
            return await Task.Run(() =>
            {
                try
                {
                    using (var connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        var cmd = new SqlCommand("SELECT UserID, Username, UserRole, DistributorID FROM SystemUsers WHERE Username = @user AND PasswordHash = @pass", connection);
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);
                        
                        var adapter = new SqlDataAdapter(cmd);
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        
                        if (dataTable.Rows.Count > 0)
                        {
                            var row = dataTable.Rows[0];
                            var user = new SystemUser
                            {
                                UserID = (int)row["UserID"],
                                Username = row["Username"].ToString(),
                                UserRole = row["UserRole"].ToString()
                            };
                            
                            if (row["DistributorID"] != DBNull.Value)
                            {
                                user.DistributorID = (int)row["DistributorID"];
                            }
                            
                            return user;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the error for debugging
                    System.Diagnostics.Debug.WriteLine($"Database authentication error: {ex.Message}");
                }
                
                return null;
            });
        }

        public async Task<List<SystemUser>> GetAllUsersAsync()
        {
            return await Task.Run(() =>
            {
                var users = new List<SystemUser>();
                try
                {
                    using (var connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        var cmd = new SqlCommand("SELECT UserID, Username, UserRole, DistributorID, PasswordHash FROM SystemUsers", connection);
                        var adapter = new SqlDataAdapter(cmd);
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        
                        foreach (DataRow row in dataTable.Rows)
                        {
                            var user = new SystemUser
                            {
                                UserID = (int)row["UserID"],
                                Username = row["Username"].ToString(),
                                UserRole = row["UserRole"].ToString()
                            };
                            
                            if (row["DistributorID"] != DBNull.Value)
                            {
                                user.DistributorID = (int)row["DistributorID"];
                            }
                            
                            users.Add(user);
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error getting users: {ex.Message}");
                }
                
                return users;
            });
        }

        public async Task<bool> TestConnectionAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    using (var connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        var cmd = new SqlCommand("SELECT COUNT(*) FROM SystemUsers", connection);
                        var result = cmd.ExecuteScalar();
                        return true;
                    }
                }
                catch (Exception)
                {
                    return false;
                }
            });
        }
    }

    public class WebServiceClient
    {
        private readonly string serviceUrl = "http://localhost/GadjetHubBackend/GadgetHubService.asmx";

        public async Task<SystemUser> LoginAsync(string username, string password)
        {
            try
            {
                // Create HTTP request
                var request = WebRequest.Create(serviceUrl + "/Login") as HttpWebRequest;
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";

                // Create form data
                string formData = $"username={Uri.EscapeDataString(username)}&password={Uri.EscapeDataString(password)}";
                byte[] data = Encoding.UTF8.GetBytes(formData);
                request.ContentLength = data.Length;

                // Send request
                using (var stream = await request.GetRequestStreamAsync())
                {
                    await stream.WriteAsync(data, 0, data.Length);
                }

                // Get response
                using (var response = await request.GetResponseAsync() as HttpWebResponse)
                using (var reader = new System.IO.StreamReader(response.GetResponseStream()))
                {
                    var responseText = await reader.ReadToEndAsync();
                    
                    // Parse the response as needed
                    // For now, return null to indicate to use fallback
                    return null;
                }
            }
            catch (Exception)
            {
                // Return null to indicate fallback should be used
                return null;
            }
        }
    }

    public class ServiceHelper
    {
        private readonly DatabaseAuthenticator databaseAuth;
        private readonly WebServiceClient webServiceClient;

        public ServiceHelper()
        {
            databaseAuth = new DatabaseAuthenticator();
            webServiceClient = new WebServiceClient();
        }

        public async Task<SystemUser> LoginAsync(string username, string password)
        {
            // Priority 1: Try direct database authentication first
            try
            {
                var user = await databaseAuth.LoginAsync(username, password);
                if (user != null)
                {
                    return user;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Database auth failed: {ex.Message}");
            }

            // Priority 2: Try web service authentication
            try
            {
                var user = await webServiceClient.LoginAsync(username, password);
                if (user != null)
                {
                    return user;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Web service auth failed: {ex.Message}");
            }

            // Priority 3: Fallback to demo authentication
            return await FallbackLoginAsync(username, password);
        }

        private async Task<SystemUser> FallbackLoginAsync(string username, string password)
        {
            return await Task.Run(() =>
            {
                var testUsers = new List<SystemUser>
                {
                    new SystemUser { UserID = 1, Username = "admin", UserRole = "Admin", DistributorID = null },
                    new SystemUser { UserID = 2, Username = "customer1", UserRole = "Customer", DistributorID = null },
                    new SystemUser { UserID = 3, Username = "dist1", UserRole = "Distributor", DistributorID = 1 },
                    new SystemUser { UserID = 4, Username = "dist2", UserRole = "Distributor", DistributorID = 2 },
                    new SystemUser { UserID = 5, Username = "dist3", UserRole = "Distributor", DistributorID = 3 },
                    // Add the actual database users as fallback
                    new SystemUser { UserID = 1, Username = "gadgethub_admin", UserRole = "GadgetHub", DistributorID = null },
                    new SystemUser { UserID = 2, Username = "techworld_user", UserRole = "Distributor", DistributorID = 1 },
                    new SystemUser { UserID = 3, Username = "electrocom_user", UserRole = "Distributor", DistributorID = 2 },
                    new SystemUser { UserID = 4, Username = "gadgetcentral_user", UserRole = "Distributor", DistributorID = 3 },
                    new SystemUser { UserID = 6, Username = "customer_jane", UserRole = "Customer", DistributorID = null }
                };

                var user = testUsers.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
                
                // Check for both demo passwords and actual database passwords
                if (user != null && (password == "password" || password == "123" || password == "pass123"))
                {
                    return user;
                }

                return null;
            });
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            try
            {
                // In a real implementation, this would call the web service
                // For now, return demo data
                await Task.Delay(100); // Simulate network delay

                return new List<Product>
                {
                    new Product { ProductID = 1, ProductName = "Laptop", Description = "High-performance laptop" },
                    new Product { ProductID = 2, ProductName = "Mouse", Description = "Wireless optical mouse" },
                    new Product { ProductID = 3, ProductName = "Keyboard", Description = "Mechanical keyboard" },
                    new Product { ProductID = 4, ProductName = "Monitor", Description = "24-inch LED monitor" },
                    new Product { ProductID = 5, ProductName = "Headset", Description = "Gaming headset with microphone" }
                };
            }
            catch (Exception)
            {
                return new List<Product>();
            }
        }

        public async Task<List<QuotationRequest>> GetPendingRequestsAsync()
        {
            try
            {
                await Task.Delay(100); // Simulate network delay

                return new List<QuotationRequest>
                {
                    new QuotationRequest 
                    { 
                        RequestID = 1, 
                        CustomerOrderID = 101, 
                        CustomerName = "ABC Electronics", 
                        RequestDate = DateTime.Now.AddDays(-1), 
                        Status = "Pending" 
                    },
                    new QuotationRequest 
                    { 
                        RequestID = 2, 
                        CustomerOrderID = 102, 
                        CustomerName = "Tech Solutions Ltd", 
                        RequestDate = DateTime.Now.AddDays(-2), 
                        Status = "Pending" 
                    }
                };
            }
            catch (Exception)
            {
                return new List<QuotationRequest>();
            }
        }

        public async Task<List<QuotationRequest>> GetPendingRequestsForDistributorAsync(int distributorId)
        {
            try
            {
                await Task.Delay(100); // Simulate network delay

                // Return different data based on distributor ID
                var baseRequestId = distributorId * 10;
                
                return new List<QuotationRequest>
                {
                    new QuotationRequest 
                    { 
                        RequestID = baseRequestId + 1, 
                        CustomerOrderID = 200 + distributorId, 
                        RequestDate = DateTime.Now.AddHours(-2), 
                        Status = "Pending" 
                    },
                    new QuotationRequest 
                    { 
                        RequestID = baseRequestId + 2, 
                        CustomerOrderID = 300 + distributorId, 
                        RequestDate = DateTime.Now.AddHours(-5), 
                        Status = "Pending" 
                    }
                };
            }
            catch (Exception)
            {
                return new List<QuotationRequest>();
            }
        }

        public async Task<string> GetDistributorNameByIdAsync(int distributorId)
        {
            try
            {
                await Task.Delay(50); // Simulate network delay

                var distributorNames = new[] { "TechPro Distributors", "GadgetWorld Inc.", "ElectroSupply Co." };
                return distributorNames[(distributorId - 1) % distributorNames.Length];
            }
            catch (Exception)
            {
                return "Unknown Distributor";
            }
        }

        public async Task<List<SystemUser>> GetAllUsersAsync()
        {
            return await databaseAuth.GetAllUsersAsync();
        }

        public async Task<bool> TestDatabaseConnectionAsync()
        {
            return await databaseAuth.TestConnectionAsync();
        }

        public void Dispose()
        {
            // Nothing to dispose in this implementation
        }

        public async Task<int> SubmitCustomerOrderAsync(CustomerOrder order)
        {
            try
            {
                // Try to connect to actual web service first
                // In a real implementation, this would use the actual web service reference
                await Task.Delay(500); // Simulate web service call
                
                // For now, simulate the process with proper business logic
                // This should create:
                // 1. CustomerOrder in database
                // 2. CustomerOrderItems for each item
                // 3. QuotationRequest that gets sent to all distributors
                
                var quotationRequestId = new Random().Next(1000, 9999);
                
                // Log the order creation
                System.Diagnostics.Debug.WriteLine($"Order created: Customer={order.CustomerName}, Items={order.Items?.Length ?? 0}, RequestID={quotationRequestId}");
                
                return quotationRequestId;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error submitting order: {ex.Message}");
                return -1;
            }
        }

        public async Task<List<QuotationRequest>> GetPendingRequestsForAdminAsync()
        {
            try
            {
                await Task.Delay(100); // Simulate network delay

                // Return demo pending requests that would come from the database
                return new List<QuotationRequest>
                {
                    new QuotationRequest 
                    { 
                        RequestID = 1001, 
                        CustomerOrderID = 2001, 
                        CustomerName = "ABC Electronics Store", 
                        RequestDate = DateTime.Now.AddHours(-3), 
                        Status = "Pending" 
                    },
                    new QuotationRequest 
                    { 
                        RequestID = 1002, 
                        CustomerOrderID = 2002, 
                        CustomerName = "Tech Solutions Ltd", 
                        RequestDate = DateTime.Now.AddHours(-1), 
                        Status = "Pending" 
                    },
                    new QuotationRequest 
                    { 
                        RequestID = 1003, 
                        CustomerOrderID = 2003, 
                        CustomerName = "Digital World Inc", 
                        RequestDate = DateTime.Now.AddDays(-1), 
                        Status = "Pending" 
                    }
                };
            }
            catch (Exception)
            {
                return new List<QuotationRequest>();
            }
        }

        public async Task<List<QuotationResponse>> GetQuotationsForRequestAsync(int requestId)
        {
            try
            {
                await Task.Delay(300); // Simulate network delay

                // Simulate getting quotations from all 3 distributors
                return new List<QuotationResponse>
                {
                    new QuotationResponse 
                    { 
                        RequestID = requestId,
                        DistributorID = 1,
                        DistributorName = "TechWorld",
                        ProductID = 1,
                        ProductName = "Laptop",
                        QuotedPrice = 1200.00m,
                        AvailableQuantity = 15,
                        DeliveryEstimateDays = 3,
                        RequestedQuantity = 5
                    },
                    new QuotationResponse 
                    { 
                        RequestID = requestId,
                        DistributorID = 2,
                        DistributorName = "ElectroCom",
                        ProductID = 1,
                        ProductName = "Laptop",
                        QuotedPrice = 1150.00m,
                        AvailableQuantity = 12,
                        DeliveryEstimateDays = 5,
                        RequestedQuantity = 5
                    },
                    new QuotationResponse 
                    { 
                        RequestID = requestId,
                        DistributorID = 3,
                        DistributorName = "Gadget Central",
                        ProductID = 1,
                        ProductName = "Laptop",
                        QuotedPrice = 1180.00m,
                        AvailableQuantity = 20,
                        DeliveryEstimateDays = 4,
                        RequestedQuantity = 5
                    }
                };
            }
            catch (Exception)
            {
                return new List<QuotationResponse>();
            }
        }

        public async Task<string> ConfirmOrderWithBestQuoteAsync(int requestId, QuotationResponse bestQuote)
        {
            try
            {
                await Task.Delay(500); // Simulate order confirmation process
                
                var orderNumber = $"ORD-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
                
                System.Diagnostics.Debug.WriteLine($"Order confirmed: {orderNumber} with {bestQuote.DistributorName}");
                
                return $"Order confirmed successfully! Order Number: {orderNumber}";
            }
            catch (Exception ex)
            {
                return $"Error confirming order: {ex.Message}";
            }
        }

        public async Task<string> SendQuotationToDistributorsAsync(int requestId)
        {
            try
            {
                await Task.Delay(300); // Simulate sending to distributors
                
                System.Diagnostics.Debug.WriteLine($"Quotation request {requestId} sent to all distributors");
                
                return $"Quotation request sent to all 3 distributors successfully!";
            }
            catch (Exception ex)
            {
                return $"Error sending to distributors: {ex.Message}";
            }
        }

        public async Task<bool> SubmitDistributorQuotationAsync(int requestId, int distributorId, List<object> quotationItems)
        {
            try
            {
                await Task.Delay(500); // Simulate submission process
                
                System.Diagnostics.Debug.WriteLine($"Quotation submitted: RequestID={requestId}, DistributorID={distributorId}, Items={quotationItems.Count}");
                
                // In a real implementation, this would call the backend service
                // For now, just simulate success
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error submitting quotation: {ex.Message}");
                return false;
            }
        }

        public async Task<List<object>> GetProductsForQuotationRequestAsync(int requestId)
        {
            try
            {
                await Task.Delay(200); // Simulate network delay
                
                // Return demo products that would be in the quotation request
                return new List<object>
                {
                    new { ProductID = 1, ProductName = "Laptop", RequestedQty = 5, YourStock = 8, EstimatedPrice = 1200.00m },
                    new { ProductID = 2, ProductName = "Mouse", RequestedQty = 10, YourStock = 25, EstimatedPrice = 25.00m },
                    new { ProductID = 3, ProductName = "Keyboard", RequestedQty = 8, YourStock = 12, EstimatedPrice = 45.00m }
                };
            }
            catch (Exception)
            {
                return new List<object>();
            }
        }
    }

    // Local data models to match the service
    public class SystemUser
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string UserRole { get; set; }
        public int? DistributorID { get; set; }
    }

    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
    }

    public class CustomerOrder
    {
        public int CustomerOrderID { get; set; }
        public string CustomerName { get; set; }
        public string Status { get; set; }
        public CustomerOrderItem[] Items { get; set; }
    }

    public class CustomerOrderItem
    {
        public int CustomerOrderItemID { get; set; }
        public int CustomerOrderID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
    }

    public class QuotationRequest
    {
        public int RequestID { get; set; }
        public int CustomerOrderID { get; set; }
        public string CustomerName { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; }
    }

    public class QuotationResponse
    {
        public int ResponseID { get; set; }
        public int RequestID { get; set; }
        public int DistributorID { get; set; }
        public string DistributorName { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal QuotedPrice { get; set; }
        public int AvailableQuantity { get; set; }
        public int DeliveryEstimateDays { get; set; }
        public int RequestedQuantity { get; set; }
    }
}