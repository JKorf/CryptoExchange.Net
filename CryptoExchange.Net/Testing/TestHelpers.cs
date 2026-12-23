using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Testing.Implementations;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CryptoExchange.Net.Testing
{
    /// <summary>
    /// Testing helpers
    /// </summary>
#if NET8_0_OR_GREATER
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Testing infrastructure is not intended for AOT.")]
    [UnconditionalSuppressMessage("Trimming", "IL2070", Justification = "Testing infrastructure is not intended for AOT.")]
    [UnconditionalSuppressMessage("Trimming", "IL2075", Justification = "Testing infrastructure is not intended for AOT.")]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Testing infrastructure is not intended for AOT.")]
#endif
    public class TestHelpers
    {
        /// <summary>
        /// Deep compare the values of two objects
        /// </summary>
        [ExcludeFromCodeCoverage]
        public static bool AreEqual<T>(T? self, T? to, params string[] ignore) where T : class
        {
            if (self != null && to != null)
            {
                var type = self.GetType();
                var ignoreList = new List<string>(ignore);
                foreach (var pi in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    if (ignoreList.Contains(pi.Name))
                        continue;

                    var selfValue = type.GetProperty(pi.Name)!.GetValue(self, null);
                    var toValue = type.GetProperty(pi.Name)!.GetValue(to, null);

                    if (pi.PropertyType.IsClass && !pi.PropertyType.Module.ScopeName.Equals("System.Private.CoreLib.dll"))
                    {
                        // Check of "CommonLanguageRuntimeLibrary" is needed because string is also a class
                        if (AreEqual(selfValue, toValue, ignore))
                            continue;

                        return false;
                    }

                    if (selfValue != toValue && (selfValue == null || !selfValue.Equals(toValue)))
                        return false;
                }

                return true;
            }

            return self == to;
        }

        /// <summary>
        /// Configure a socket client
        /// </summary>
        public static TestSocket ConfigureSocketClient<T>(T client, string address) where T : BaseSocketClient
        {
            var socket = new TestSocket(address);
            foreach (var apiClient in client.ApiClients.OfType<SocketApiClient>())
            {
                apiClient.SocketFactory = new TestWebsocketFactory(socket);
            }
            return socket;
        }

        internal static void ConfigureRestClient<T>(T client, string data, HttpStatusCode code) where T : BaseRestClient
        {
            foreach (var apiClient in client.ApiClients.OfType<RestApiClient>())
            {
                var expectedBytes = Encoding.UTF8.GetBytes(data);
                var responseStream = new MemoryStream();
                responseStream.Write(expectedBytes, 0, expectedBytes.Length);
                responseStream.Seek(0, SeekOrigin.Begin);

                var response = new TestResponse(code, responseStream);
                var request = new TestRequest(response);

                var factory = new TestRequestFactory(request);
                apiClient.RequestFactory = factory;
            }
        }

        /// <summary>
        /// Check a signature matches the expected signature
        /// </summary>
        public static void CheckSignature(
            RestApiClient client,
            AuthenticationProvider authProvider,
            HttpMethod method,
            string path,
            Func<IDictionary<string, object>?, IDictionary<string, object>?, IDictionary<string, string>?, string> getSignature,
            string expectedSignature,
            Parameters? parameters = null,
            DateTime? time = null,
            bool compareCase = true,
            string host = "https://test.test-api.com")
        {
            var uriParams = client.ParameterPositions[method] == HttpMethodParameterPosition.InUri ? parameters : null;
            var bodyParams = client.ParameterPositions[method] == HttpMethodParameterPosition.InBody ? parameters : null;

            var requestDefinition = new RestRequestConfiguration(
                    new RequestDefinition(host, path, method)
                    {
                        Authenticated = true
                    },
                    uriParams,
                    bodyParams,
                    new Dictionary<string, string>(),
                    client.ParameterPositions[method],
                    client.RequestBodyFormat
                    );

            authProvider.TimeProvider = new TestAuthTimeProvider(time ?? new DateTime(2024, 01, 01, 0, 0, 0, DateTimeKind.Utc));
            authProvider.ProcessRequest(
                client,
                requestDefinition
                );

            var signature = getSignature(requestDefinition.QueryParameters, requestDefinition.BodyParameters, requestDefinition.Headers);

            if (!string.Equals(signature, expectedSignature, compareCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase))
                throw new Exception($"Signatures do not match. Expected: {expectedSignature}, Actual: {signature}");
        }

        /// <summary>
        /// Scan the TClient rest client type for missing interface methods
        /// </summary>
        /// <typeparam name="TClient"></typeparam>
        /// <exception cref="Exception"></exception>
        public static void CheckForMissingRestInterfaces<TClient>(string[]? excludeInterfaces = null)
        {
            CheckForMissingInterfaces(typeof(TClient), typeof(Task), excludeInterfaces);
        }

        /// <summary>
        /// Scan the TClient socket client type for missing interface methods
        /// </summary>
        /// <typeparam name="TClient"></typeparam>
        /// <exception cref="Exception"></exception>
        public static void CheckForMissingSocketInterfaces<TClient>(string[]? excludeInterfaces = null)
        {
            CheckForMissingInterfaces(typeof(TClient), typeof(Task<CallResult<UpdateSubscription>>), excludeInterfaces);
        }

        private static void CheckForMissingInterfaces(Type clientType, Type implementationTypes, string[]? excludeInterfaces = null)
        {
            var assembly = Assembly.GetAssembly(clientType);
            var interfaceType = clientType.GetInterface("I" + clientType.Name);
            var clientInterfaces = assembly!.GetTypes()
                .Where(t => t.Name.StartsWith("I" + clientType.Name)
                        && !t.Name.EndsWith("Shared")
                        && !t.Name.EndsWith("SharedApi")
                        && (excludeInterfaces?.Contains(t.Name) != true));

            foreach (var clientInterface in clientInterfaces)
            {
                var implementations = assembly.GetTypes().Where(t => clientInterface.IsAssignableFrom(t) && !t.IsInterface && t != clientInterface);
                foreach (var implementation in implementations)
                {
                    int methods = 0;
                    foreach (var method in implementation.GetMethods()
                                                            .Where(m => m.DeclaringType?.Assembly == assembly)
                                                            .Where(m => implementationTypes.IsAssignableFrom(m.ReturnType)))
                    {
                        var interfaceMethod = 
                            clientInterface.GetMethod(method.Name, method.GetParameters().Select(p => p.ParameterType).ToArray())
                            ?? clientInterface.GetInterfaces().Select(x => x.GetMethod(method.Name, method.GetParameters().Select(p => p.ParameterType).ToArray())).FirstOrDefault()
                            ?? throw new Exception($"Missing interface for method {method.Name} in {implementation.Name} implementing interface {clientInterface.Name}");
                        methods++;
                    }

                    Debug.WriteLine($"{clientInterface.Name} {methods} methods validated");
                }
            }
        }

        /// <summary>
        /// Validates that the shared API implementation has all the capabilities it declares and that it doesn't implement any capabilities it doesn't declare
        /// </summary>
        public static (Type[] missingOptions, Type[] missingInterfaces) ValidateSharedApi<T>(T sharedApi)
            where T : ISharedApi
        {
            var allCapabilities = sharedApi
                .GetType()
                .GetInterfaces()
                .Where(x =>
                    x != typeof(T)
                    && x != typeof(ISharedApiCapability)
                    && x != typeof(ISharedRest)
                    && x != typeof(ISharedSocket)
                    && x != typeof(ISharedSubscription)
                    && typeof(ISharedApiCapability).IsAssignableFrom(x))
                .ToArray();

            var implementedCapabilities = allCapabilities
                .Where(candidate => !allCapabilities.Any(other =>
                    candidate != other &&
                    candidate.IsAssignableFrom(other)))
                .ToArray();

            var declaredCapabilities = sharedApi.Capabilities
                .Select(x => x.CapabilityType)
                .ToArray();

            var missingOptions = implementedCapabilities
                .Where(implemented =>
                    !declaredCapabilities.Any(declared =>
                        declared.IsAssignableFrom(implemented)));

            var missingInterfaces = declaredCapabilities
                .Where(declared =>
                    !implementedCapabilities.Any(implemented =>
                        declared.IsAssignableFrom(implemented)));

            return (missingOptions.ToArray(), missingInterfaces.ToArray());
        }

        /// <summary>
        /// Validates that the shared API implementation doesn't have any unsupported capabilities declared
        /// </summary>
        public static CapabilityOptions[] ValidateUnsupportedCapabilities<T>(T sharedApi)
            where T : ISharedApi
        {
            var implementedCapabilities = sharedApi
                .GetType()
                .GetInterfaces()
                .Where(x =>
                    x != typeof(T)
                    && x != typeof(ISharedApiCapability)
                    && x != typeof(ISharedRest)
                    && x != typeof(ISharedSocket)
                    && x != typeof(ISharedSubscription)
                    && typeof(ISharedApiCapability).IsAssignableFrom(x))
                .ToArray();

            var declaredCapabilities = sharedApi.Capabilities
                .Where(x => !x.Supported)
                .ToArray();

            return declaredCapabilities;
        }
    }
}
