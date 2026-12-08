using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.Sockets.Default;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace CryptoExchange.Net.UnitTests.ClientTests
{
    [TestFixture]
    public class WebSocketClientReconnectTests
    {
        /// <summary>
        /// Minimal loopback websocket server which never sends data messages
        /// </summary>
        private sealed class LoopbackServer : IDisposable
        {
            private HttpListener? _listener;
            private readonly CancellationTokenSource _cts = new CancellationTokenSource();
            private readonly bool _dropConnections;
            private Task? _loop;

            public Uri Uri { get; }
            public int Accepted;

            public LoopbackServer(bool dropConnections)
            {
                _dropConnections = dropConnections;
                var tcp = new TcpListener(IPAddress.Loopback, 0);
                tcp.Start();
                var port = ((IPEndPoint)tcp.LocalEndpoint).Port;
                tcp.Stop();

                Uri = new Uri($"ws://127.0.0.1:{port}/");
                _listener = new HttpListener();
                _listener.Prefixes.Add($"http://127.0.0.1:{port}/");
                _listener.Start();
                _loop = Task.Run(AcceptLoop);
            }

            private async Task AcceptLoop()
            {
                while (!_cts.IsCancellationRequested)
                {
                    try
                    {
                        var listener = _listener;
                        if (listener == null)
                            return;

                        var context = await listener.GetContextAsync().ConfigureAwait(false);
                        var wsContext = await context.AcceptWebSocketAsync(null).ConfigureAwait(false);
                        Interlocked.Increment(ref Accepted);
                        _ = Task.Run(() => HandleAsync(wsContext.WebSocket));
                    }
                    catch (Exception)
                    {
                        if (_cts.IsCancellationRequested || _listener == null)
                            return;
                    }
                }
            }

            private async Task HandleAsync(WebSocket socket)
            {
                try
                {
                    if (_dropConnections)
                    {
                        await Task.Delay(100).ConfigureAwait(false);
                        using var closeCts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
                        await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "bye", closeCts.Token).ConfigureAwait(false);
                        return;
                    }

                    // Keep the connection open and answer the client's close handshake
                    var buffer = new byte[256];
                    while (socket.State == WebSocketState.Open)
                    {
                        var result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), _cts.Token).ConfigureAwait(false);
                        if (result.MessageType == WebSocketMessageType.Close)
                        {
                            await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "bye", CancellationToken.None).ConfigureAwait(false);
                            return;
                        }
                    }
                }
                catch (Exception)
                {
                }
                finally
                {
                    socket.Dispose();
                }
            }

            /// <summary>
            /// Stop accepting connections. Subsequent connection attempts are refused
            /// </summary>
            public void StopListening()
            {
                var listener = _listener;
                _listener = null;
                try { listener?.Close(); } catch (Exception) { }
            }

            public void Dispose()
            {
                _cts.Cancel();
                StopListening();
                _cts.Dispose();
            }
        }

        private static CryptoExchangeWebSocketClient CreateClient(Uri uri, ReconnectPolicy policy, TimeSpan interval)
        {
            var parameters = new WebSocketParameters(uri, policy) { ReconnectInterval = interval };
            return new CryptoExchangeWebSocketClient(NullLogger.Instance, null!, parameters);
        }

        private static async Task<bool> WaitAsync(Task task, TimeSpan timeout)
        {
            return await Task.WhenAny(task, Task.Delay(timeout)).ConfigureAwait(false) == task;
        }

        private static async Task CloseDuringBackoffAsync(ReconnectPolicy policy, TimeSpan settle)
        {
            using var server = new LoopbackServer(dropConnections: true);
            var client = CreateClient(server.Uri, policy, TimeSpan.FromSeconds(30));
            try
            {
                var reconnecting = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                var closeCount = 0;
                client.OnReconnecting += () => { reconnecting.TrySetResult(true); return Task.CompletedTask; };
                client.OnClose += () => { Interlocked.Increment(ref closeCount); return Task.CompletedTask; };

                var connect = await client.ConnectAsync(default);
                Assert.That(connect.Success, Is.True);

                // Server drops the connection and then refuses new ones so the reconnect attempt fails
                Assert.That(await WaitAsync(reconnecting.Task, TimeSpan.FromSeconds(10)), Is.True, "Client did not start reconnecting");
                server.StopListening();

                // Let the failed attempt happen so the client is waiting out the retry delay
                await Task.Delay(settle);

                var sw = Stopwatch.StartNew();
                var closeTask = client.CloseAsync();
                var completed = await WaitAsync(closeTask, TimeSpan.FromSeconds(3));
                sw.Stop();

                Assert.That(completed, Is.True, $"CloseAsync did not complete within 3 seconds while waiting for reconnect delay");
                await closeTask;
                Assert.That(closeCount, Is.EqualTo(1));
                Assert.That(sw.Elapsed, Is.LessThan(TimeSpan.FromSeconds(3)));
            }
            finally
            {
                client.Dispose();
            }
        }

        [Test, CancelAfter(30000)]
        public async Task CloseAsync_DuringFixedDelayBackoff_CompletesPromptly()
        {
            await CloseDuringBackoffAsync(ReconnectPolicy.FixedDelay, TimeSpan.FromSeconds(1));
        }

        [Test, CancelAfter(30000)]
        public async Task CloseAsync_DuringExponentialBackoff_CompletesPromptly()
        {
            await CloseDuringBackoffAsync(ReconnectPolicy.ExponentialBackoff, TimeSpan.FromMilliseconds(2500)); // Retry delays are 2 s then 4 s, so the close lands inside the 4 s delay
        }

        [Test, CancelAfter(30000)]
        public async Task Reconnect_WithFixedDelay_StillReconnects()
        {
            using var server = new LoopbackServer(dropConnections: true);
            var client = CreateClient(server.Uri, ReconnectPolicy.FixedDelay, TimeSpan.FromMilliseconds(100));
            try
            {
                var reconnected = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                client.OnReconnected += () => { reconnected.TrySetResult(true); return Task.CompletedTask; };

                var connect = await client.ConnectAsync(default);
                Assert.That(connect.Success, Is.True);

                Assert.That(await WaitAsync(reconnected.Task, TimeSpan.FromSeconds(10)), Is.True, "Client did not reconnect");
                await Task.Delay(200);

                var closeTask = client.CloseAsync();
                Assert.That(await WaitAsync(closeTask, TimeSpan.FromSeconds(10)), Is.True, "CloseAsync did not complete");
                await closeTask;
            }
            finally
            {
                client.Dispose();
            }
        }
    }
}
