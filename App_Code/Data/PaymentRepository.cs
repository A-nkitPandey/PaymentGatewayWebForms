using System;
using System.Data;
using System.Data.SqlClient;
using PaymentGatewayDemo.Helpers;
using PaymentGatewayDemo.Models;

namespace PaymentGatewayDemo.Data
{
    public class PaymentRepository
    {
        private readonly string _connectionString;

        public PaymentRepository()
        {
            _connectionString = ConfigHelper.GetConnectionString("PaymentDb");
        }

        public PaymentOrderResult CreatePaymentOrder(PaymentRequest request)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("USP_CreatePaymentOrder", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@OrderId", SqlDbType.VarChar, 40).Value = request.OrderId;
                command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = request.FullName;
                command.Parameters.Add("@Email", SqlDbType.VarChar, 150).Value = request.Email;
                command.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = request.Phone;
                command.Parameters.Add("@Address", SqlDbType.NVarChar, 500).Value = string.IsNullOrWhiteSpace(request.Address) ? (object)DBNull.Value : request.Address;
                command.Parameters.Add("@Amount", SqlDbType.Decimal).Value = request.Amount;
                command.Parameters["@Amount"].Precision = 18;
                command.Parameters["@Amount"].Scale = 2;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException("Payment order could not be created.");
                    }

                    return new PaymentOrderResult
                    {
                        OrderId = Convert.ToString(reader["OrderId"]),
                        GatewayName = Convert.ToString(reader["GatewayName"]),
                        Amount = Convert.ToDecimal(reader["Amount"]),
                        PaymentStatus = Convert.ToString(reader["PaymentStatus"])
                    };
                }
            }
        }

        public PaymentTransactionDetail GetPaymentByOrderId(string orderId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("USP_GetPaymentByOrderId", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@OrderId", SqlDbType.VarChar, 40).Value = orderId;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return MapPayment(reader);
                }
            }
        }

        public void UpdatePaymentStatus(string orderId, string paymentStatus, string gatewayReferenceNo, string failureReason)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("USP_UpdatePaymentStatus", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@OrderId", SqlDbType.VarChar, 40).Value = orderId;
                command.Parameters.Add("@PaymentStatus", SqlDbType.VarChar, 20).Value = paymentStatus;
                command.Parameters.Add("@GatewayReferenceNo", SqlDbType.VarChar, 100).Value = string.IsNullOrWhiteSpace(gatewayReferenceNo) ? (object)DBNull.Value : gatewayReferenceNo;
                command.Parameters.Add("@FailureReason", SqlDbType.NVarChar, 500).Value = string.IsNullOrWhiteSpace(failureReason) ? (object)DBNull.Value : failureReason;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void SaveProviderOrderContext(string orderId, ProviderOrderContext context)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("USP_SaveProviderOrderContext", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@OrderId", SqlDbType.VarChar, 40).Value = orderId;
                command.Parameters.Add("@ProviderOrderReference", SqlDbType.VarChar, 100).Value = string.IsNullOrWhiteSpace(context.ProviderOrderReference) ? (object)DBNull.Value : context.ProviderOrderReference;
                command.Parameters.Add("@ProviderSessionToken", SqlDbType.NVarChar, -1).Value = string.IsNullOrWhiteSpace(context.ProviderSessionToken) ? (object)DBNull.Value : context.ProviderSessionToken;
                command.Parameters.Add("@ProviderRawResponse", SqlDbType.NVarChar, -1).Value = string.IsNullOrWhiteSpace(context.ProviderRawResponse) ? (object)DBNull.Value : context.ProviderRawResponse;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static PaymentTransactionDetail MapPayment(IDataRecord record)
        {
            return new PaymentTransactionDetail
            {
                PaymentTransactionId = Convert.ToInt32(record["PaymentTransactionId"]),
                OrderId = Convert.ToString(record["OrderId"]),
                FullName = Convert.ToString(record["FullName"]),
                Email = Convert.ToString(record["Email"]),
                Phone = Convert.ToString(record["Phone"]),
                Address = record["Address"] == DBNull.Value ? string.Empty : Convert.ToString(record["Address"]),
                GatewayName = Convert.ToString(record["GatewayName"]),
                Amount = Convert.ToDecimal(record["Amount"]),
                PaymentStatus = Convert.ToString(record["PaymentStatus"]),
                GatewayReferenceNo = record["GatewayReferenceNo"] == DBNull.Value ? string.Empty : Convert.ToString(record["GatewayReferenceNo"]),
                ProviderOrderReference = record["ProviderOrderReference"] == DBNull.Value ? string.Empty : Convert.ToString(record["ProviderOrderReference"]),
                ProviderSessionToken = record["ProviderSessionToken"] == DBNull.Value ? string.Empty : Convert.ToString(record["ProviderSessionToken"]),
                ProviderRawResponse = record["ProviderRawResponse"] == DBNull.Value ? string.Empty : Convert.ToString(record["ProviderRawResponse"]),
                FailureReason = record["FailureReason"] == DBNull.Value ? string.Empty : Convert.ToString(record["FailureReason"]),
                CreatedOn = Convert.ToDateTime(record["CreatedOn"]),
                UpdatedOn = record["UpdatedOn"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(record["UpdatedOn"])
            };
        }
    }
}
