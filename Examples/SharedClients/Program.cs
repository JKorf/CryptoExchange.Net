using Binance.Net.Clients;
using Backpack.Net.Clients;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using OKX.Net.Clients;

var symbolUsdt = new SharedSymbol(TradingMode.Spot, "ETH", "USDT");
var symbolUsdc = new SharedSymbol(TradingMode.Spot, "ETH", "USDC");
using var binanceRest = new BinanceRestClient();
var binanceSpotRestClient = binanceRest.SpotApi.SharedApi;
using var okxRest = new OKXRestClient();
var okxSpotRestClient = okxRest.UnifiedApi.SharedApi;
using var backpackRest = new BackpackRestClient();
var backpackSpotRestClient = backpackRest.ExchangeApi.SharedApi;

using var binanceSocket = new BinanceSocketClient();
var binanceSpotSocketClient = binanceSocket.SpotApi.SharedApi;
using var okxSocket = new OKXSocketClient();
var okxSpotSocketClient = okxSocket.UnifiedApi.SharedApi;
using var backpackSocket = new BackpackSocketClient();
var backpackSpotSocketClient = backpackSocket.ExchangeApi.SharedApi;

await GetLastTradePriceAsync(binanceSpotRestClient, symbolUsdt);
await GetLastTradePriceAsync(okxSpotRestClient, symbolUsdt);
await GetLastTradePriceAsync(backpackSpotRestClient, symbolUsdc);

Console.WriteLine();
Console.WriteLine("Press enter to start websocket");
Console.ReadLine();

var subscriptions = new List<UpdateSubscription>();
try
{
    await SubscribeTickerUpdatesAsync(binanceSpotSocketClient, symbolUsdt, subscriptions);
    await SubscribeTickerUpdatesAsync(okxSpotSocketClient, symbolUsdt, subscriptions);
    await SubscribeTickerUpdatesAsync(backpackSpotSocketClient, symbolUsdc, subscriptions);

    Console.WriteLine("Press enter to stop websocket updates");
    Console.ReadLine();
}
finally
{
    await Task.WhenAll(subscriptions.Select(subscription => subscription.CloseAsync()));
}

async Task GetLastTradePriceAsync(IGetTickerRest client, SharedSymbol symbol)
{
    var result = await client.GetTickerAsync(new GetTickerRequest(symbol));
    if (!result.Success)
    {
        Console.WriteLine($"Failed to get ticker: {result.Error}");
        return;
    }

    Console.WriteLine($"{client.Exchange} {result.Data.Symbol}: {result.Data.LastPrice}");
}

async Task SubscribeTickerUpdatesAsync(ISubscribeTickerSocket client, SharedSymbol symbol, ICollection<UpdateSubscription> subscriptions)
{
    var result = await client.SubscribeToTickerUpdatesAsync(new SubscribeTickerRequest(symbol), update =>
    {
        Console.WriteLine($"{client.Exchange} {update.Data.Symbol} {update.Data.LastPrice}");
    });

    if (!result.Success)
    {
        Console.WriteLine($"Failed to subscribe ticker: {result.Error}");
        return;
    }

    subscriptions.Add(result.Data);
}
