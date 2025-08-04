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
    public class DistributorController
    {
        // Gets all pending quotation requests for a specific distributor
        public List<QuotationRequest> GetPendingQuoteRequests(int distributorId)
        {
            var cmd = new SqlCommand(@"
                SELECT DISTINCT qr.RequestID, qr.CustomerOrderID, qr.RequestDate
                FROM QuotationRequests qr
                JOIN CustomerOrderItems coi ON qr.CustomerOrderID = coi.CustomerOrderID
                WHERE qr.Status = 'Pending' AND coi.ProductID IN (SELECT ProductID FROM DistributorInventory WHERE DistributorID = @DistributorID)
                  AND NOT EXISTS (SELECT 1 FROM QuotationResponses qr_resp 
                                  WHERE qr_resp.RequestID = qr.RequestID AND qr_resp.DistributorID = @DistributorID)");
            cmd.Parameters.AddWithValue("@DistributorID", distributorId);

            DataTable dt = DataAccessLayer.ExecuteQuery(cmd);
            var requests = new List<QuotationRequest>();
            foreach (DataRow row in dt.Rows)
            {
                requests.Add(new QuotationRequest
                {
                    RequestID = (int)row["RequestID"],
                    CustomerOrderID = (int)row["CustomerOrderID"],
                    RequestDate = (DateTime)row["RequestDate"]
                });
            }
            return requests;
        }

        // Submits a quotation for a given request
        public void SubmitQuotation(int requestId, int distributorId)
        {
            var itemsCmd = new SqlCommand(@"
                SELECT coi.ProductID, coi.Quantity 
                FROM CustomerOrderItems coi
                JOIN QuotationRequests qr ON coi.CustomerOrderID = qr.CustomerOrderID
                WHERE qr.RequestID = @RequestID AND coi.ProductID IN (SELECT ProductID FROM DistributorInventory WHERE DistributorID = @DistributorID)");
            itemsCmd.Parameters.AddWithValue("@RequestID", requestId);
            itemsCmd.Parameters.AddWithValue("@DistributorID", distributorId);
            DataTable orderItems = DataAccessLayer.ExecuteQuery(itemsCmd);

            foreach (DataRow itemRow in orderItems.Rows)
            {
                int productId = (int)itemRow["ProductID"];

                var invCmd = new SqlCommand("SELECT UnitPrice, QuantityInStock, EstimatedDeliveryDays FROM DistributorInventory WHERE DistributorID = @DistID AND ProductID = @ProdID");
                invCmd.Parameters.AddWithValue("@DistID", distributorId);
                invCmd.Parameters.AddWithValue("@ProdID", productId);
                DataTable inventoryDt = DataAccessLayer.ExecuteQuery(invCmd);

                if (inventoryDt.Rows.Count > 0)
                {
                    var quote = new QuotationResponse
                    {
                        QuotedPrice = (decimal)inventoryDt.Rows[0]["UnitPrice"],
                        AvailableQuantity = (int)inventoryDt.Rows[0]["QuantityInStock"],
                        DeliveryEstimateDays = (int)inventoryDt.Rows[0]["EstimatedDeliveryDays"]
                    };

                    var insertQuoteCmd = new SqlCommand("INSERT INTO QuotationResponses (RequestID, DistributorID, ProductID, QuotedPrice, AvailableQuantity, DeliveryEstimateDays) VALUES (@ReqID, @DistID, @ProdID, @Price, @Qty, @Days)");
                    insertQuoteCmd.Parameters.AddWithValue("@ReqID", requestId);
                    insertQuoteCmd.Parameters.AddWithValue("@DistID", distributorId);
                    insertQuoteCmd.Parameters.AddWithValue("@ProdID", productId);
                    insertQuoteCmd.Parameters.AddWithValue("@Price", quote.QuotedPrice);
                    insertQuoteCmd.Parameters.AddWithValue("@Qty", quote.AvailableQuantity);
                    insertQuoteCmd.Parameters.AddWithValue("@Days", quote.DeliveryEstimateDays);
                    DataAccessLayer.ExecuteNonQuery(insertQuoteCmd);
                }
            }
        }
    }
}