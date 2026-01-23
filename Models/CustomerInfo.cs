using System.ComponentModel.DataAnnotations;

namespace BraintreePaymentAPI.Models
{
    /// <summary>
    /// Customer information for the transaction
    /// </summary>
    public class CustomerInfo
    {
        /// <summary>
        /// Customer's first name
        /// </summary>
        public string? FirstName { get; set; }

        /// <summary>
        /// Customer's last name
        /// </summary>
        public string? LastName { get; set; }

        /// <summary>
        /// Customer's email address
        /// </summary>
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

        /// <summary>
        /// Customer's phone number
        /// </summary>
        public string? Phone { get; set; }
    }
}