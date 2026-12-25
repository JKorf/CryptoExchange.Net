namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// Leverage update
    /// </summary>
    public record SharedLeverageUpdate : SharedSymbolModel
    {
        /// <summary>
        /// Leverage value
        /// </summary>
        public decimal Leverage { get; set; }
        /// <summary>
        /// Side for the leverage
        /// </summary>
        public SharedPositionSide? Side { get; set; }
        /// <summary>
        /// Margin mode
        /// </summary>
        public SharedMarginMode? MarginMode { get; set; }

        /// <summary>
        /// ctor
        /// </summary>
        public SharedLeverageUpdate(SharedSymbol? sharedSymbol, string symbol, decimal leverage)
            : base(sharedSymbol, symbol)
        {
            Leverage = leverage;
        }
    }
}
