using Braintree;
using BraintreePaymentAPI.Models;

namespace BraintreePaymentAPI.Services
{
    /// <summary>
    /// Interface for Braintree payment service operations
    /// </summary>
    public interface IBraintreeService
    {
        /// <summary>
        /// Gets the Braintree gateway instance
        /// </summary>
        IBraintreeGateway GetGateway();

        /// <summary>
        /// Generates a client token for client-side SDK initialization
        /// </summary>
        Task<string> GenerateClientTokenAsync();

        /// <summary>
        /// Processes a payment transaction
        /// </summary>
        Task<PaymentResponse> ProcessPaymentAsync(PaymentRequest request);
    }
}