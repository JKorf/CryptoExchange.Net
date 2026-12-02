using System;
using System.Threading.Tasks;
using System.Threading;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.Objects;

namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// Operation for subscribing to leverage updates
    /// </summary>
    public interface ISubscribeLeverageSocket : ISharedSubscription
    {
        /// <summary>
        /// Leverage subscription options
        /// </summary>
        SubscribeLeverageOptions SubscribeLeverageOptions { get; }

        /// <summary>
        /// Subscribe to leverage updates
        /// </summary>
        /// <param name="request">Request info</param>
        /// <param name="handler">Update handler</param>
        /// <param name="ct">Cancellation token, can be used to stop the updates</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToLeverageUpdatesAsync(SubscribeLeverageRequest request, Action<DataEvent<SharedLeverageUpdate[]>> handler, CancellationToken ct = default);
    }
}
