using System.ComponentModel.DataAnnotations;

namespace BraintreePaymentAPI.Models
{
    /// <summary>
    /// Request model for processing a payment
    /// </summary>
    public class PaymentRequest
    {
        /// <summary>
        /// The payment method nonce from the client
        /// </summary>
        [Required(ErrorMessage = "Payment method nonce is required")]
        public string PaymentMethodNonce { get; set; } = string.Empty;

        /// <summary>
        /// The amount to charge (must be greater than 0)
        /// </summary>
        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, 999999.99, ErrorMessage = "Amount must be between 0.01 and 999,999.99")]
        public decimal Amount { get; set; }

        /// <summary>
        /// Optional order ID or reference number
        /// </summary>
        public string? OrderId { get; set; }

        /// <summary>
        /// Optional customer information
        /// </summary>
        public CustomerInfo? Customer { get; set; }
    }
}