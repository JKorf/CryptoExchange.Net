using System.Diagnostics;

namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// Trading fee info
    /// </summary>
    [DebuggerDisplay("{MakerFee} / {TakerFee}")]
    public record SharedFee : SharedModel
    {
        /// <summary>
        /// Taker fee percentage
        /// </summary>
        public decimal TakerFee { get; set; }
        /// <summary>
        /// Maker fee percentage
        /// </summary>
        public decimal MakerFee { get; set; }

        /// <summary>
        /// ctor
        /// </summary>
        public SharedFee(decimal makerFee, decimal takerFee)
        {
            MakerFee = makerFee;
            TakerFee = takerFee;
        }
    }
}
