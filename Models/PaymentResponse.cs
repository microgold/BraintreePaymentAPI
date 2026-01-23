namespace BraintreePaymentAPI.Models
{
    /// <summary>
    /// Response model for payment processing results
    /// </summary>
    public class PaymentResponse
    {
        /// <summary>
        /// Whether the payment was successful
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// The Braintree transaction ID (if successful)
        /// </summary>
        public string? TransactionId { get; set; }

        /// <summary>
        /// The amount that was charged
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Message describing the result
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Transaction status from Braintree
        /// </summary>
        public string? Status { get; set; }

        /// <summary>
        /// Processor response code (for declined transactions)
        /// </summary>
        public string? ProcessorResponseCode { get; set; }

        /// <summary>
        /// Processor response text (for declined transactions)
        /// </summary>
        public string? ProcessorResponseText { get; set; }

        /// <summary>
        /// Validation errors (if any)
        /// </summary>
        public List<string>? Errors { get; set; }

        /// <summary>
        /// Creates a successful payment response
        /// </summary>
        public static PaymentResponse CreateSuccess(string transactionId, decimal amount, string status)
        {
            return new PaymentResponse
            {
                Success = true,
                TransactionId = transactionId,
                Amount = amount,
                Status = status,
                Message = "Payment processed successfully"
            };
        }

        /// <summary>
        /// Creates a failed payment response
        /// </summary>
        public static PaymentResponse CreateFailure(string message, List<string>? errors = null)
        {
            return new PaymentResponse
            {
                Success = false,
                Message = message,
                Errors = errors
            };
        }
    }
}