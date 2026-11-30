using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// Operation for subscribing to user futures trigger order updates
    /// </summary>
    public interface ISubscribeFuturesTriggerOrdersSocket : ISharedSubscription
    {
        /// <summary>
        /// Futures trigger orders subscription options
        /// </summary>
        SubscribeFuturesTriggerOrderOptions SubscribeFuturesTriggerOrderOptions { get; }

        /// <summary>
        /// Subscribe to user futures trigger order updates
        /// </summary>
        /// <param name="request">Request info</param>
        /// <param name="handler">Update handler</param>
        /// <param name="ct">Cancellation token, can be used to stop the updates</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToFuturesTriggerOrderUpdatesAsync(SubscribeFuturesTriggerOrderRequest request, Action<DataEvent<SharedFuturesTriggerOrder[]>> handler, CancellationToken ct = default);
    }
}
