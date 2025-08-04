using GadgetHub.Data;
using GadjetHubBackend.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GadjetHubBackend.Controller
{
    public class GadgetHubController
    {
        // Creates a new customer order and the associated quotation request
        public int CreateNewOrderAndQuoteRequest(CustomerOrder order)
        {
            var orderCmd = new SqlCommand("INSERT INTO CustomerOrders (CustomerName) OUTPUT INSERTED.CustomerOrderID VALUES (@CustomerName);");
            orderCmd.Parameters.AddWithValue("@CustomerName", order.CustomerName);
            int customerOrderId = (int)DataAccessLayer.ExecuteScalar(orderCmd);

            foreach (var item in order.Items)
            {
                var itemCmd = new SqlCommand("INSERT INTO CustomerOrderItems (CustomerOrderID, ProductID, Quantity) VALUES (@OrderID, @ProductID, @Quantity);");
                itemCmd.Parameters.AddWithValue("@OrderID", customerOrderId);
                itemCmd.Parameters.AddWithValue("@ProductID", item.ProductID);
                itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                DataAccessLayer.ExecuteNonQuery(itemCmd);
            }

            var quoteRequestCmd = new SqlCommand("INSERT INTO QuotationRequests (CustomerOrderID) OUTPUT INSERTED.RequestID VALUES (@OrderID);");
            quoteRequestCmd.Parameters.AddWithValue("@OrderID", customerOrderId);
            int quotationRequestId = (int)DataAccessLayer.ExecuteScalar(quoteRequestCmd);
            return quotationRequestId;
        }

        // Gets all responses for a specific quotation request
        public List<QuotationResponse> GetQuotationResponses(int requestId)
        {
            var cmd = new SqlCommand(@"
                SELECT d.DistributorName, p.ProductName, qr.*, coi.Quantity AS RequestedQuantity 
                FROM QuotationResponses qr
                JOIN Distributors d ON qr.DistributorID = d.DistributorID
                JOIN Products p ON qr.ProductID = p.ProductID
                JOIN QuotationRequests req ON qr.RequestID = req.RequestID
                JOIN CustomerOrderItems coi ON req.CustomerOrderID = coi.CustomerOrderID AND qr.ProductID = coi.ProductID
                WHERE qr.RequestID = @RequestID");
            cmd.Parameters.AddWithValue("@RequestID", requestId);

            DataTable dt = DataAccessLayer.ExecuteQuery(cmd);
            var responses = new List<QuotationResponse>();
            foreach (DataRow row in dt.Rows)
            {
                responses.Add(new QuotationResponse
                {
                    DistributorID = (int)row["DistributorID"],
                    DistributorName = row["DistributorName"].ToString(),
                    ProductID = (int)row["ProductID"],
                    ProductName = row["ProductName"].ToString(),
                    QuotedPrice = (decimal)row["QuotedPrice"],
                    AvailableQuantity = (int)row["AvailableQuantity"],
                    DeliveryEstimateDays = (int)row["DeliveryEstimateDays"],
                    RequestedQuantity = (int)row["RequestedQuantity"]
                });
            }
            return responses;
        }

        // Places the final purchase order with the chosen distributor.
        public string ConfirmOrderWithBestQuote(int customerOrderId, QuotationResponse bestQuote)
        {
            var cmd = new SqlCommand("dbo.sp_ConfirmPurchaseOrder");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CustomerOrderID", customerOrderId);
            cmd.Parameters.AddWithValue("@DistributorID", bestQuote.DistributorID);
            cmd.Parameters.AddWithValue("@ProductID", bestQuote.ProductID);
            cmd.Parameters.AddWithValue("@Quantity", bestQuote.RequestedQuantity);
            cmd.Parameters.AddWithValue("@PricePerUnit", bestQuote.QuotedPrice);

            object result = DataAccessLayer.ExecuteScalar(cmd);
            return result.ToString();
        }
    }
}