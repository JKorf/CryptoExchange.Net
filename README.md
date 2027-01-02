# ![.CryptoExchange.Net](https://raw.githubusercontent.com/JKorf/CryptoExchange.Net/master/CryptoExchange.Net/Icon/icon.png) CryptoExchange.Net  

[![.NET](https://img.shields.io/github/actions/workflow/status/JKorf/CryptoExchange.Net/dotnet.yml?style=for-the-badge)](https://github.com/JKorf/CryptoExchange.Net/actions/workflows/dotnet.yml) [![Nuget downloads](https://img.shields.io/nuget/dt/CryptoExchange.Net.svg?style=for-the-badge)](https://www.nuget.org/packages/CryptoExchange.Net) ![License](https://img.shields.io/github/license/JKorf/CryptoExchange.Net?style=for-the-badge)
![Since](https://img.shields.io/badge/since-2018-brightgreen?style=for-the-badge)

CryptoExchange.Net is a base library which is used to implement different cryptocurrency (exchange) API's. It provides a standardized way of implementing different API's, which results in a very similar experience for users of the API implementations. 
Note that the CryptoExchange.Net package itself can not be used directly for accessing API's. Either install a client library from the list below or use [CryptoClients.Net](https://github.com/jkorf/CryptoClients.Net) which includes access to all exchange API's.

For more information on what CryptoExchange.Net and it's client libraries offers see the [Documentation](https://cryptoexchange.jkorf.dev/).

> **Opening an exchange account?** [Find your exchange's referral link](#exchange-referrals) to support development. Eligible accounts may receive a trading fee discount or rebate.

### For AI Coding Assistants

- [Consumer skill](.claude/skills/cryptoexchange-net/SKILL.md): Shared API contracts and exchange-agnostic usage.
- [Repository development](AGENTS.md): source layout, implementation conventions, and validation.
- [AI documentation index](llms.txt).
- [Compilable examples](Examples/README.md).

<a name="exchange-referrals"></a>

### CryptoExchange.Net Ecosystem
The project may earn a commission when you sign up through a referral link. Check the exchange's terms for eligibility and current benefits.

||API|Type|Repository|Nuget|Referral link|Referral benefit|
|--|--|--|--|--|--|--|
|![Aster](https://raw.githubusercontent.com/JKorf/Aster.Net/refs/heads/main/Aster.Net/Icon/icon.png)|Aster|DEX|[JKorf/Aster.Net](https://github.com/JKorf/Aster.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Aster.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Aster.Net)|[FD2E11](https://www.asterdex.com/en/referral/FD2E11)|4%|
|![Binance](https://raw.githubusercontent.com/JKorf/Binance.Net/refs/heads/master/Binance.Net/Icon/icon.png)|Binance|CEX|[JKorf/Binance.Net](https://github.com/JKorf/Binance.Net)|[![Nuget version](https://img.shields.io/nuget/v/Binance.net.svg?style=flat-square)](https://www.nuget.org/packages/Binance.Net)|[Sign up](https://accounts.binance.com/register?ref=X5K3F2ZG)|20%|
|![BingX](https://raw.githubusercontent.com/JKorf/BingX.Net/refs/heads/main/BingX.Net/Icon/BingX.png)|BingX|CEX|[JKorf/BingX.Net](https://github.com/JKorf/BingX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.BingX.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.BingX.Net)|[Sign up](https://bingx.com/invite/FFHRJKWG/)|20%|
|![Bitfinex](https://raw.githubusercontent.com/JKorf/Bitfinex.Net/refs/heads/master/Bitfinex.Net/Icon/icon.png)|Bitfinex|CEX|[JKorf/Bitfinex.Net](https://github.com/JKorf/Bitfinex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitfinex.net.svg?style=flat-square)](https://www.nuget.org/packages/Bitfinex.Net)|-|-|
|![Bitget](https://raw.githubusercontent.com/JKorf/Bitget.Net/refs/heads/main/Bitget.Net/Icon/icon.png)|Bitget|CEX|[JKorf/Bitget.Net](https://github.com/JKorf/Bitget.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.Bitget.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.Bitget.Net)|[Sign up](https://partner.bitget.com/bg/1qlf6pj1)|20%|
|![BitMart](https://raw.githubusercontent.com/JKorf/BitMart.Net/refs/heads/main/BitMart.Net/Icon/icon.png)|BitMart|CEX|[JKorf/BitMart.Net](https://github.com/JKorf/BitMart.Net)|[![Nuget version](https://img.shields.io/nuget/v/BitMart.net.svg?style=flat-square)](https://www.nuget.org/packages/BitMart.Net)|[Link](https://www.bitmart.com/invite/JKorfAPI/en-US)|30%|
|![Bitstamp](https://raw.githubusercontent.com/JKorf/Bitstamp.Net/refs/heads/main/Bitstamp.Net/Icon/icon.png)|Bitstamp|CEX|[JKorf/Bitstamp.Net](https://github.com/JKorf/Bitstamp.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitstamp.net.svg?style=flat-square)](https://www.nuget.org/packages/Bitstamp.Net)|-|-|
|![Bitunix](https://raw.githubusercontent.com/JKorf/Bitunix.Net/refs/heads/main/Bitunix.Net/Icon/icon.png)|Bitunix|CEX|[JKorf/Bitunix.Net](https://github.com/JKorf/Bitunix.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitunix.net.svg?style=flat-square)](https://www.nuget.org/packages/Bitunix.Net)|-|-|
|![Bitvavo](https://raw.githubusercontent.com/JKorf/Bitvavo.Net/main/Bitvavo.Net/Icon/icon.png)|Bitvavo|CEX|[JKorf/Bitvavo.Net](https://github.com/JKorf/Bitvavo.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Bitvavo.Net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Bitvavo.Net)|-|-|
|![BloFin](https://raw.githubusercontent.com/JKorf/BloFin.Net/refs/heads/main/BloFin.Net/Icon/icon.png)|BloFin|CEX|[JKorf/BloFin.Net](https://github.com/JKorf/BloFin.Net)|[![Nuget version](https://img.shields.io/nuget/v/BloFin.net.svg?style=flat-square)](https://www.nuget.org/packages/BloFin.Net)|-|-|
|![Bybit](https://raw.githubusercontent.com/JKorf/Bybit.Net/refs/heads/main/ByBit.Net/Icon/icon.png)|Bybit|CEX|[JKorf/Bybit.Net](https://github.com/JKorf/Bybit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bybit.net.svg?style=flat-square)](https://www.nuget.org/packages/Bybit.Net)|[Sign up](https://partner.bybit.com/b/jkorf)|-|
|![Coinbase](https://raw.githubusercontent.com/JKorf/Coinbase.Net/refs/heads/main/Coinbase.Net/Icon/icon.png)|Coinbase|CEX|[JKorf/Coinbase.Net](https://github.com/JKorf/Coinbase.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Coinbase.Net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Coinbase.Net)|[Sign up](https://advanced.coinbase.com/join/T6H54H8)|-|
|![CoinEx](https://raw.githubusercontent.com/JKorf/CoinEx.Net/refs/heads/master/CoinEx.Net/Icon/icon.png)|CoinEx|CEX|[JKorf/CoinEx.Net](https://github.com/JKorf/CoinEx.Net)|[![Nuget version](https://img.shields.io/nuget/v/CoinEx.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinEx.Net)|[Link](https://www.coinex.com/register?rc=rbtnp)|20%|
|![CoinW](https://raw.githubusercontent.com/JKorf/CoinW.Net/refs/heads/main/CoinW.Net/Icon/icon.png)|CoinW|CEX|[JKorf/CoinW.Net](https://github.com/JKorf/CoinW.Net)|[![Nuget version](https://img.shields.io/nuget/v/CoinW.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinW.Net)|[3912706](https://www.coinw.com/en_US/register?r=3912706)|-|
|![CoinGecko](https://raw.githubusercontent.com/JKorf/CoinGecko.Net/refs/heads/main/CoinGecko.Net/Icon/icon.png)|CoinGecko|-|[JKorf/CoinGecko.Net](https://github.com/JKorf/CoinGecko.Net)|[![Nuget version](https://img.shields.io/nuget/v/CoinGecko.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinGecko.Net)|-|-|
|![Crypto.com](https://raw.githubusercontent.com/JKorf/CryptoCom.Net/refs/heads/main/CryptoCom.Net/Icon/icon.png)|Crypto.com|CEX|[JKorf/CryptoCom.Net](https://github.com/JKorf/CryptoCom.Net)|[![Nuget version](https://img.shields.io/nuget/v/CryptoCom.net.svg?style=flat-square)](https://www.nuget.org/packages/CryptoCom.Net)|[Sign up](https://crypto.com/exch/26ge92xbkn)|-|
|![DeepCoin](https://raw.githubusercontent.com/JKorf/DeepCoin.Net/refs/heads/main/DeepCoin.Net/Icon/icon.png)|DeepCoin|CEX|[JKorf/DeepCoin.Net](https://github.com/JKorf/DeepCoin.Net)|[![Nuget version](https://img.shields.io/nuget/v/DeepCoin.net.svg?style=flat-square)](https://www.nuget.org/packages/DeepCoin.Net)|[Sign up](https://s.deepcoin.com/jddhfca)|-|
|![Gate.io](https://raw.githubusercontent.com/JKorf/GateIo.Net/refs/heads/main/GateIo.Net/Icon/icon.png)|Gate.io|CEX|[JKorf/GateIo.Net](https://github.com/JKorf/GateIo.Net)|[![Nuget version](https://img.shields.io/nuget/v/GateIo.net.svg?style=flat-square)](https://www.nuget.org/packages/GateIo.Net)|[Sign up](https://www.gate.io/share/JKorf)|20%|
|![HTX](https://raw.githubusercontent.com/JKorf/HTX.Net/refs/heads/master/HTX.Net/Icon/icon.png)|HTX|CEX|[JKorf/HTX.Net](https://github.com/JKorf/HTX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.HTX.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.HTX.Net)|[fxp9](https://www.htx.com/invite/en-us/1f?invite_code=fxp9)|-|
|![HyperLiquid](https://raw.githubusercontent.com/JKorf/HyperLiquid.Net/refs/heads/main/HyperLiquid.Net/Icon/icon.png)|HyperLiquid|DEX|[JKorf/HyperLiquid.Net](https://github.com/JKorf/HyperLiquid.Net)|[![Nuget version](https://img.shields.io/nuget/v/HyperLiquid.Net.svg?style=flat-square)](https://www.nuget.org/packages/HyperLiquid.Net)|[JKORF](https://app.hyperliquid.xyz/join/JKORF)|[4% on the first $25M in volume](https://hyperliquid.gitbook.io/hyperliquid-docs/referrals)|
|![Kraken](https://raw.githubusercontent.com/JKorf/Kraken.Net/refs/heads/master/Kraken.Net/Icon/icon.png)|Kraken|CEX|[JKorf/Kraken.Net](https://github.com/JKorf/Kraken.Net)|[![Nuget version](https://img.shields.io/nuget/v/KrakenExchange.net.svg?style=flat-square)](https://www.nuget.org/packages/KrakenExchange.Net)|-|-|
|![Kucoin](https://raw.githubusercontent.com/JKorf/Kucoin.Net/refs/heads/master/Kucoin.Net/Icon/icon.png)|Kucoin|CEX|[JKorf/Kucoin.Net](https://github.com/JKorf/Kucoin.Net)|[![Nuget version](https://img.shields.io/nuget/v/Kucoin.net.svg?style=flat-square)](https://www.nuget.org/packages/Kucoin.Net)|[Sign up](https://www.kucoin.com/r/rf/QBS4FPED)|-|
|![LBank](https://raw.githubusercontent.com/JKorf/LBank.Net/refs/heads/main/LBank.Net/Icon/icon.png)|LBank|CEX|[JKorf/LBank.Net](https://github.com/JKorf/LBank.Net)|[![Nuget version](https://img.shields.io/nuget/v/LBank.net.svg?style=flat-square)](https://www.nuget.org/packages/LBank.Net)|[Sign up](https://www.lbank.com/ref/60SLT)|-|
|![Lighter](https://raw.githubusercontent.com/JKorf/Lighter.Net/refs/heads/main/Lighter.Net/Icon/icon.png)|Lighter|DEX|[JKorf/Lighter.Net](https://github.com/JKorf/Lighter.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Lighter.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Lighter.Net)|[722486VF](https://app.lighter.xyz/?referral=722486VF)|[10% rebate on eligible fees, excluding trades with integrator fees](https://docs.lighter.xyz/programs/referral-program)|
|![Mexc](https://raw.githubusercontent.com/JKorf/Mexc.Net/refs/heads/main/Mexc.Net/Icon/icon.png)|Mexc|CEX|[JKorf/Mexc.Net](https://github.com/JKorf/Mexc.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.Mexc.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.Mexc.Net)|-|-|
|![OKX](https://raw.githubusercontent.com/JKorf/OKX.Net/refs/heads/main/OKX.Net/Icon/icon.png)|OKX|CEX|[JKorf/OKX.Net](https://github.com/JKorf/OKX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.OKX.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.OKX.Net)|[14592495](https://www.okx.com/join/14592495)|20%|
|![Pionex](https://raw.githubusercontent.com/JKorf/Pionex.Net/refs/heads/main/Pionex.Net/Icon/icon.png)|Pionex|CEX|[JKorf/Pionex.Net](https://github.com/JKorf/Pionex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Pionex.net.svg?style=flat-square)](https://www.nuget.org/packages/Pionex.Net)|-|-|
|![Polymarket](https://raw.githubusercontent.com/JKorf/Polymarket.Net/main/Polymarket.Net/Icon/icon.png)|Polymarket|DEX|[JKorf/Polymarket.Net](https://github.com/JKorf/Polymarket.Net)|[![Nuget version](https://img.shields.io/nuget/v/Polymarket.net.svg?style=flat-square)](https://www.nuget.org/packages/Polymarket.Net)|-|-|
|![Tapbit](https://raw.githubusercontent.com/JKorf/Tapbit.Net/refs/heads/main/Tapbit.Net/Icon/icon.png)|Tapbit|CEX|[JKorf/Tapbit.Net](https://github.com/JKorf/Tapbit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Tapbit.net.svg?style=flat-square)](https://www.nuget.org/packages/Tapbit.Net)|[Sign up](https://www.tapbit.com/en/invite/SPBGMSK)|-|
|![Toobit](https://raw.githubusercontent.com/JKorf/Toobit.Net/refs/heads/main/Toobit.Net/Icon/icon.png)|Toobit|CEX|[JKorf/Toobit.Net](https://github.com/JKorf/Toobit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Toobit.net.svg?style=flat-square)](https://www.nuget.org/packages/Toobit.Net)|[Sign up](https://www.toobit.com/en-US/register?invite_code=zsV19h)|-|
|![Upbit](https://raw.githubusercontent.com/JKorf/Upbit.Net/refs/heads/main/Upbit.Net/Icon/icon.png)|Upbit|CEX|[JKorf/Upbit.Net](https://github.com/JKorf/Upbit.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Upbit.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Upbit.Net)|-|-|
|![Weex](https://raw.githubusercontent.com/JKorf/Weex.Net/refs/heads/main/Weex.Net/Icon/icon.png)|Weex|CEX|[JKorf/Weex.Net](https://github.com/JKorf/Weex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Weex.net.svg?style=flat-square)](https://www.nuget.org/packages/Weex.Net)|-|-|
|![WhiteBit](https://raw.githubusercontent.com/JKorf/WhiteBit.Net/refs/heads/main/WhiteBit.Net/Icon/icon.png)|WhiteBit|CEX|[JKorf/WhiteBit.Net](https://github.com/JKorf/WhiteBit.Net)|[![Nuget version](https://img.shields.io/nuget/v/WhiteBit.net.svg?style=flat-square)](https://www.nuget.org/packages/WhiteBit.Net)|[Sign up](https://whitebit.com/referral/a8e59b59-186c-4662-824c-3095248e0edf)|-|
|![XT](https://raw.githubusercontent.com/JKorf/XT.Net/refs/heads/main/XT.Net/Icon/icon.png)|XT|CEX|[JKorf/XT.Net](https://github.com/JKorf/XT.Net)|[![Nuget version](https://img.shields.io/nuget/v/XT.net.svg?style=flat-square)](https://www.nuget.org/packages/XT.Net)|[GXG39C](https://www.xt.com/en/accounts/register?ref=GXG39C)|25%|

Any of these can be installed independently or install [CryptoClients.Net](https://github.com/jkorf/CryptoClients.Net) which includes all exchange API's.

### Full demo application
A full demo application is available using the [CryptoClients.Net](https://github.com/jkorf/CryptoClients.Net) library:  
https://github.com/JKorf/CryptoManager.Net

## Discord
[![Nuget version](https://img.shields.io/discord/847020490588422145?style=for-the-badge)](https://discord.gg/MSpeEtSY8t)  
A Discord server is available [here](https://discord.gg/MSpeEtSY8t). Feel free to join for discussion and/or questions around the CryptoExchange.Net and implementation libraries.

## Support the project
Any support is greatly appreciated.

### Donate
Make a one time donation in a crypto currency of your choice. If you prefer to donate in a different currency or network send me a message.
   
**USDT (TRX)**  TKigKeJPXZYyMVDgMyXxMf17MWYia92Rjd 

### Sponsor
Alternatively, sponsor me on Github using [Github Sponsors](https://github.com/sponsors/JKorf). 

## Update notes from version 11.x to 12.x for client implementations
* Result types:
  * (Web)CallResult types are replaced by HttpResult, WebSocketResult and QueryResult
  * Use (Http/WebSocket/Query)Result.Ok(..) and .Fail(..) for creation
  * Result objects no longer override implicit conversion to bool, use Success property instead
  * CallResult.SuccessResult has been replaced with CallResult.Ok()

* Parameters & serialization:
  * ParameterCollection type is replaced by Parameters, most AddXX() methods can be replaced by Add()
  * Parameter serialization behavior can be controlled in the Add method as third parameter, or in the ParameterSerializationSettings
  * ArraySerialization has been move into the new Parameters object
  * RestRequestConfiguration in AuthenticationProvider.ProcessRequest now contains the full RequestDefinition instead of copied fields. This changes for example `request.Authenticated` to `request.RequestDefinition.Authenticated`

WebSocket routing:
  * MessageRouting has been split into event and query routing; use CreateForEvent for subscriptions and CreateForQuery for queries.
  * Queries returning a mapped type can specify a second type parameter in CreateForQuery for the result type
  * MessageRouter.CreateWithoutHandler has been replaced with CreateVoid

Shared APIs:
  * Option defintions now always require the exchange name as first parameter
  * Every request/subscription now has a dedicated options type
  * ExchangeSymbolCache now requires EnvironmentName as parameter for operations
  * Validation has been unified via `SharedClient.[Request]Options.ValidateRequest(request, this);`
  * Validation now includes auth check and klines support internally, no need for explicit checks
  * AsExchangeResult/ExchangeWebResult has been removed, use normal HttpResults instead
  * ExchangeResult has been replaced by ExchangeCallResult
  * TradingMode has been removed from the response model, only maintained on models where it makes sense
  * IListenKey support has been removed, listen keys should be managed internally with TokenManager

Various:
  * ApiClients now require an exchange name in the constructor
  * ApiClients now required ILoggerFactory parameter instead of ILogger instance
  * RestApiClient SendAsync without type parameter removed, use SendAsync<Unit> instead
  * Address parameter removed from SendAsync RestApiClient, should be specified on the request definition instead
  * SymbolOrderBook DoResyncAsync now returns CallResult instead of CallResult<bool> which was redundant
  * PlatformInfo now required support environment names in the constructor

## Release notes
* Version 13.11.0 - 02 Jan 2027
    Added CancellationToken overload to UpdateSubscription.CloseAsync
    Updated Shared API Limit parameter validation
    Updated Shared API SharedPosition.PositionSide and SharedPositionHistory properties to nullable as it's not always available
    Fixed futures user trade tracker skipping trades of a symbol whose poll failed
    Fixed user data trackers missing data after a failed resubscribe
    Fixed user data trackers not retrying a failed poll while connected
    Fixed Retry-After date being parsed as local time
    Fixed rate limit gate releasing its semaphore twice when a waiting request is cancelled
    Fixed immediate retries caused by expired Retry-After timestamps
    Fixed Shared API GetFundingInfoOptions incorrectly marked as paginated request

* Version 13.10.1 - 25 Dec 2026
    * Added mergeStep parameter to GetLevels method on (I)ClientOrderBook
    * Updated some AOT warning handling
    * Fixed potential deserialization error on ObjectOrArrayConverter with empty array response
    * Fixed test comparer ignoring ignoreProperties for missing properties check

* Version 13.10.0 - 21 Dec 2026
    * Added cacheDefinition parameter to RequestDefinitionCache.GetOrCreate to prevent request definition caching for dynamic requests
    * Added some extension methods
    * Updated RequestDefinitionCache to cache max 256 requests per instance

* Version 13.9.0 - 17 Dec 2026
    * Added AllowEmptyResponse in RequestDefinition to allow either a json or empty response
    * Added Rest time offset check before semaphore to skip locking
    * Updated Shared API parameters/description initialization to reduce memory overhead

* Version 13.8.0 - 15 Dec 2026
    * Added IAsyncDisposable to TokenLease to ease usage for queries
    * Added DateTimeSerialization.Rfc3339SecondString for Rfc3339 in seconds precision
    * Added TryGetClientReference to LibraryHelpers

* Version 13.7.0 - 11 Dec 2026
    * Added LogSensitiveData client option to mask (potentially) sensitive log values
    * Updated some log calls
    * Updated .net package dependency versions from 11.0.0 to 11.0.1 (10.0.1 to 10.0.16 for .net 8/9) to fix CVE 
    * Moved IAsyncDisposable from ClientOrderBook to IClientOrderBook so it can be called on the interface
    * Fixed CloseAsync call on websocket connection waiting on reconnect delay

* Version 13.6.0 - 07 Dec 2026
    Added GetSupportedDepth, DepthSupport to GetOrderBookOptions, SubscribeOrderBookOptions and SubscribeIncrementalOrderBookOptions
    Added IGetOrderBookSocket Shared interface
    Added SharedModel as base model for Shared API response models
      Adds AdditionalData to each model allowing for API specific additional data
    Updated ClientOrderBook and ClientOrderBookFactory
    Updated WebSocket receive logic, improving multipart message performance
    Updated WebSocket routing to improve performance for connections with multiple topic filtered subscriptions
    Removed some WebSocket logging overhead for warnings when logging not enabled

* Version 13.5.0 - 01 Dec 2026
    * Added exceedBehaviour parameter to RateLimitAdmission for overriding what happens when limit is triggered
    * Added Exchange and IsSupported to (I)ClientOrderBookFactory
    * Added SupportsFull to Shared book options
    * Enabled ClientOrderBook status logs
    * Fixed order and user trade trackers mixing up items with the same id on different symbols
    * Fixed bug in ForceIfFound websocket message handling

* Version 13.4.0 - 27 Nov 2026
    * Updated subscription overlap detection, fixing some issues
      * Subscriptions which are covered by an earlier subscription use the same data
      * Partially overlapping subscriptions will use different connections
    * Added RoutesAreCompatible and RouteIsCompatible to SocketApiClient
    * Added permessage deflate support for WebSocket connections
    * Added Reset and IsSet methods to AsyncResetEvent
    * Some small performance improvements for SymbolOrderBook
    * Added new ClientOrderBook implementation using Shared APIs
    * Added new ClientOrderBookFactory for creating ClientOrderBook instances
    * Removed AllowTopicsOnTheSameConnection SocketApiClient setting

* Version 13.3.2 - 23 Nov 2026
    * Updated Shared integration test logic
    * Fixed xml documentation for different runtimes

* Version 13.3.1 - 20 Nov 2026
    * Added SharedApiRestIntegrationTest and SharedApiSocketIntegrationTest testing base classes

* Version 13.3.0 - 17 Nov 2026
    * Added cancellation of subsequent subscribe requests if the first one fails in UserDataTracker
    * Updated KlineTracker and TradeTracker to work with Shared APIs V2
    * Fixed browser support
    * Fixed some issues in trackers
    * Fixed some decimal/double precision issues for dotnet 11 in helpers

* Version 13.2.3 - 03 Nov 2026
    * Added additional constructor for NoApiCredentialsError
    * Updated test error messages
    * Fixed some timing issues in WebSocket closing

* Version 13.2.2 - 22 Oct 2026
    * Fixed UserDataTracker config not getting set correctly
    * Added UserDataTracker warning for missing tracked symbols if open orders request requires it

* Version 13.2.1 - 19 Oct 2026
    * Fixed subscription without any predefined routes failing to subscribe
    * Fixed test validation failing with empty body string

* Version 13.2.0 - 13 Oct 2026
    * Added Shared API ISubscribeFundingInfoSocket
    * Added DelayAfterConnect to SocketApiOptions
    * Added processor parameter for some methods in SocketApiClient to allow specific overriding behavior
    * Updated WebSocket duplicate subscription handling
    * Updated Shared APIs ISubscribeIncrementalOrderBook
    * Fixed incorrect status keeping of WebSocket subscriptions which don't expect a response
    * Fixed DelayAfterConnect not being respected on reconnection

* Version 13.1.0 - 28 Sep 2026
    * Added UnsubscribeAllAsync method to Shared APIs ISharedSubscription and ISharedApiClientBase
    * Added WaitAllAsync extension method for waiting on an IAsyncEnumerable to finish
    * Added SubscribeAllAsync extension methods for Shared API resolved capabilities

* Version 13.0.0 - 23 Sep 2026
    * Shared APIs
      * Added Shared API V2 with fine-grained capability interfaces for individual REST requests, WebSocket requests and subscriptions
      * Added transport-agnostic capability interfaces with REST- and WebSocket-specific variants where applicable
      * Added dynamic capability resolution support with optional transport preference option
      * Added `RequestParameterRules` and `ExchangeParameterRules` properties on Shared API options making request parameter rules and support clearer
      * Added new Shared API capabilities for ledger history, funding information and history, leverage tiers, transfers, mark prices and index prices
      * Added new capabilities for placing and editing multiple spot and futures orders
      * Added new capabilities for cancelling all open orders and all open symbol orders
      * Added new incremental order book, mark price and index price subscriptions
      * Added ReduceOnly parameter to PlaceFuturesTriggerOrderRequest
      * Added new `SharedTicker` as the common V2 ticker model for spot and futures markets
        * For additional futures ticker info like mark/index price and funding info separate interfaces are available in V2
      * Added `SharedSpotOrderUpdate` and `SharedFuturesOrderUpdate` models for WebSocket order updates
      * Added `IExchangeCallResult` and `IExchangeCallResult<T>` for transport-agnostic Shared API results
      * Retained the V1 aggregate Shared API interfaces for backwards compatibility 
      * Renamed GetAssetsOptions to GetAllAssetsOptions
      * Renamed GetWithdrawalsOptions to GetWithdrawalHistoryOptions
      * Renamed GetDepositsOptions to GetDepositHistoryOptions
      * GetFuturesTickerOptions and GetSpotTickerOptions have been replaced by GetTickerOptions
      * Deprecated Subscribe request constructors using `params` for `SharedSymbol` parameter
    * Rate limiting
      * Added `RateLimitAdmission` for restricting requests to a configurable maximum rate limit utilization
      * Added the `RateLimitAdmission` client option callback for assigning admission rules based on request definition and weight
      * Added `WithRateLimitAdmissionAsync` for applying a rate limit admission rule to a specific REST, WebSocket or Shared API operation
      * Added configurable safety margins to fixed, sliding and fixed-after-first rate limit windows
      * Fixed decay rate limiter calculations and handling of partial decay progress
      * Fixed fixed and sliding window boundary calculations
    * Added automatic in-flight request coalescing for identical public REST GET requests
      * Sending identical public GET requests on the same client will only send a single request to the server and use the same response
      * Coalescing is enabled by default and can be disabled with the `RequestCoalescingEnabled` client option
    * Added `DataTime`, `DataTimeLocal` and `SequenceNumber` propagation when converting `DataEvent<T>` instances
    * Fixed form data URL encoding on .NET Framework when parameter values contain special characters
    * Fixed array converter not correctly handling decimal parsing for certain notations

* Version 12.5.1 - 01 Sep 2026
    * Fixed KlineTracker reporting incorrect High/Low price on GetStats result
    * Fixed caching issue for auth requests
    * Fixed failed ISymbolOrderBook start potentially leaving a pending background task
    * Fixed subscription query completion potentially reporting success too early for topic-filtered routes

* Version 12.5.0 - 21 Aug 2026
    * Shared APIs
      * Added ISpotOrderManagementSocketClient for placing/canceling Spot orders via Shared websocket implementation
      * Added IFuturesOrderManagementSocketClient for placing/canceling Futures orders via Shared websocket implementation
      * Added UpperFundingCap, LowerFundingCap to SharedFuturesSymbol model
      * Added UpperPriceLimitPerecentage, LowerPriceLimitPercentage, MakerFeePercentage and TakerFeePercentage to SharedSpotSymbol model
      * Added WithCalculatedQuantities(price, contractSize) to SharedQuantity to retrieve a copy with derived quantities
      * Added Description property to Shared EndpointOptions classes
      * Added additional check for symbol type to Shared Spot endpoints
      * Added QuantityType property to SharedOrderBook
      * Added auto calculated quote quantity where for SharedOrderQuantity where it makes sense
      * Updated SharedId value to be nullable
      * Updated quantity/volumes to SharedOrderQuantity model for SharedBookTicker, SharedOpenInterest, SharedPosition, SharedPositionHistory and SharedUserTrade
      * Updated Shared client info string representation
    * Added IQueryResult interface to QueryResult, moved OriginalData to the base class
    * Added UsePublicConnectionForAuth property to SocketApiClient
    * Added support for order polling where Shared order implementation doesn't support time filtering to UserDataTracker implementations
    * Added ManualUpdateSubscription and UpdateSubscription additional constructor to allow producing websocket events without actual connection
    * Updated logging unhandled websocket message
    * Split UserClientProvider into base class with RestClient and derived class also containing SocketClient
    * Removed unnecessary log from token manager
    * Fixed incorrect check test output

* Version 12.4.0 - 28 Jul 2026
    * Added AveragePrice property to SharedQuantity model
    * Added DebuggerDisplay attributes to Result objects
    * Updated SharedFuturesTicker, SharedSpotTicker, SharedTrade and SharedKline to use SharedOrderQuantity for volumes/quantities
    * Updated REST json deserialization error for empty response

* Version 12.3.0 - 23 Jul 2026
    * Added calculation of AveragePrice on Shared order models if data is available and AveragePrice is not set
    * Extracted ConnectionCanBeUsedFor method in SocketApiClient for easier custom logic implementation
    * Updated some Shared APIs error messages
    * Remove duplicate warnings from testing output

* Version 12.2.0 - 20 Jul 2026
    * Added SpotSymbolCatalog to Shared ISpotSymbolRestClient interface
    * Added FuturesSymbolCatalog to Shared IFuturesSymbolRestClient interface
    * Added BaseAssetType, BaseAssetSubType, QuoteAssetType and QuoteAssetSubType to GetSymbolsRequest model
    * Added DisplayName to SharedSpotSymbol and SharedFuturesSymbol models
    * Added BaseAssetType, BaseAssetSubType, QuoteAssetType and QuoteAssetSubType to SharedSpotSymbol and SharedFuturesSymbol models
    * Added IsStableCoin, IsCommodity and IsEquity helper methods to LibraryHelpers
    * Added DebuggerDisplay attributes to Shared models
    * Fixed socket connection combine calculations

* Version 12.1.1 - 11 Jul 2026
    * Added timestamp deserialization support for yyyy-MM-dd HH:mm:ss.ffffff+00:00:00

* Version 12.1.0 - 09 Jul 2026
    * Added ExchangeParameters parameter to KlineTracker, TradeTracker and ITrackerFactory methods
    * Updated some testing logic
    * Fixed nullability operator on Parameters.AddCommaSeperated

* Version 12.0.2 - 01 Jul 2026
    * Updated test validation to output a list of issues instead of throwing on the first

* Version 12.0.1 - 29 Jun 2026
    * Fixed bug in bool converter

* Version 12.0.0 - 29 Jun 2026
    * Result types:
      * (Web)CallResult types are replaced by HttpResult, WebSocketResult and QueryResult with the same logic
      * Updated result types to record type
      * Result creation can be done with (Http/WebSocket/Query)Result.Ok(..) and .Fail(..)
      * Removed implicit result type conversion to bool, `if (result)` no longer works, instead use `if (result.Success)`
      * Replaced CallResult.SuccessResult with CallResult.Ok()
      * Fixed result object nullability hinting, for example Data might be null if Success isn't checked for true
    * Parameters & serialization:
      * Added support for `enabled` and `disabled` strings to bool converter
      * Removed ParameterCollection type, has been replaced by Parameters type
      * Removed ArraySerialization, OrderParameters and ParameterOrderComparer properties from RestApiClient, moved to ParameterSerializationsSettings
      * Updated RestRequestConfiguration in AuthenticationProvider.ProcessRequest to contain the full RequestDefinition instead of copied fields	
    * Clients:
      * Updated Api client constructor logging parameter from ILogger to ILoggerFactory? 
      * Added Api client constructor exchange name parameter
      * Added ToString overrides on base API types
      * Added Exchange property on BaseApiClient
      * Added ApiCredentials property on IRestApiClient and ISocketApiClient interfaces
      * Updated ILogger source from client name to topic specific client name
      * Removed logging from client creation
      * Fixed BaseRestClient SetApiCredentials not marked as virtual
    * Rest:
      * Added BaseAddress to RequestDefinition object
      * Updated RestApiClient AuthenticationProvider logic from private to protected and virtual
      * Removed RestApiClient.SendAsync baseAddress parameter removed
      * Removed RestApiClient.SendAsync without type parameter
    * WebSocket:
      * Updated MessageRouting definition into CreateForEvent for subscriptions and CreateForQuery for queries
      * Improved Query type safety with CeateForQuery which allows second parameter for specifying the result type
      * Renamed MessageRouter.CreateWithoutHandler to CreateVoid
      * Updated SocketApiClient.GetSocketConnection to check connection uri instead of Tag for finding compatible connections
      * Removed unused UnhandledMessageExpected property SocketApiClient
      * Fixed issue in SocketApiClient.GetSocketConnection causing requests to always wait the full max 10 seconds when there was a reconnecting socket
    	
    * Shared APIs:
      * Updated Option definitions to always require the exchange name as first parameter
      * Added missing dedicated option types
      * Added Discover method on ISharedClient interface, returning info on supported capabilities and operations
      * Added SharedRequest GetParamValue helper method accepting multiple parameter names
      * Added ResetStaticExchangeParameters method on ExchangeParameters
      * Added Status property to SharedWithdrawal model
      * Added TradingModes property to SharedBalance model
      * Updated ExchangeSymbolCache to support multiple environments and additional key separation
      * Updated Shared ExchangeParameters parameter names to be case insensitive
      * Updated code comments
      * Replaced ExchangeResult with ExchangeCallResult type
      * Removed AsExchangeResult/ExchangeWebResult
      * Removed TradingMode from the response model, only maintained on models where it makes sense
      * Removed IListenKey support, listen keys now rely on internal management with TokenManager
    * Rate limiting:
      * Fixed websocket connection attempts counting towards rate limit even when server could not be reached
      * Removed host from rate limit methods, now part of the already provided RequestDefinition
      * Added amount parameter to RateLimit Reset method to allow partially resetting the limit
    * Added TokenManager implementation for automatic listenkey/token management
    * Added UserClientProvider base class
    * Added async streaming on UserDataTracker items with StreamUpdatesAsync
    * Added cancellation token support to UserDataTracker starting
    * Added Unit type for non-result types
    * Added ServerError constructor taking ErrorType and message to make it easier to create
    * Added SupportedEnvironments property to PlatformInfo
    * Updated SymbolOrderBook DoResyncAsync to return CallResult instead of CallResult<bool> which was redundant
    * Various small performance improvements
