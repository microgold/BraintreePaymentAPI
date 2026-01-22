namespace BraintreePaymentAPI.Configuration
{
    /// <summary>
    /// Configuration settings for Braintree payment gateway
    /// </summary>
    public class BraintreeSettings
    {
        /// <summary>
        /// The environment (Sandbox or Production)
        /// </summary>
        public string Environment { get; set; } = string.Empty;

        /// <summary>
        /// Your Braintree Merchant ID
        /// </summary>
        public string MerchantId { get; set; } = string.Empty;

        /// <summary>
        /// Your Braintree Public Key
        /// </summary>
        public string PublicKey { get; set; } = string.Empty;

        /// <summary>
        /// Your Braintree Private Key (keep this secret!)
        /// </summary>
        public string PrivateKey { get; set; } = string.Empty;
    }
}