using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// A response model for the Shared APIs
    /// </summary>
    public record SharedModel
    {
        /// <summary>
        /// Additional API specific resposne data which might be required for further processing
        /// </summary>
        public Dictionary<string, object>? AdditionalData { get; set; }
    }
}
