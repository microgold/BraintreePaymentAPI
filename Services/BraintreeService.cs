using Braintree;
using BraintreePaymentAPI.Configuration;
using Microsoft.Extensions.Options;

namespace BraintreePaymentAPI.Services
{
    /// <summary>
    /// Service for handling Braintree payment operations
    /// </summary>
    public class BraintreeService : IBraintreeService
    {
        private readonly BraintreeSettings _settings;
        private readonly IBraintreeGateway _gateway;

        public BraintreeService(IOptions<BraintreeSettings> settings)
        {
            _settings = settings.Value;
            _gateway = CreateGateway();
        }

        /// <summary>
        /// Creates and configures the Braintree gateway
        /// </summary>
        private IBraintreeGateway CreateGateway()
        {
            var environment = _settings.Environment.ToLower() == "production"
                ? Braintree.Environment.PRODUCTION
                : Braintree.Environment.SANDBOX;

            return new BraintreeGateway
            {
                Environment = environment,
                MerchantId = _settings.MerchantId,
                PublicKey = _settings.PublicKey,
                PrivateKey = _settings.PrivateKey
            };
        }

        /// <summary>
        /// Gets the configured Braintree gateway instance
        /// </summary>
        public IBraintreeGateway GetGateway()
        {
            return _gateway;
        }

        /// <summary>
        /// Generates a client token for initializing the client-side SDK
        /// </summary>
        public async Task<string> GenerateClientTokenAsync()
        {
            // Client token generation is synchronous in the SDK,
            // but we're using Task to maintain async pattern
            return await Task.FromResult(_gateway.ClientToken.Generate());
        }
    }
}