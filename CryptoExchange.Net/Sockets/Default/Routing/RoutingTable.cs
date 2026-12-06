using CryptoExchange.Net.Sockets.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

#if NET8_0_OR_GREATER
using System.Collections.Frozen;
#endif

namespace CryptoExchange.Net.Sockets.Default.Routing
{
    /// <summary>
    /// Routing table
    /// </summary>
    public class RoutingTable
    {
#if NET8_0_OR_GREATER
        private volatile FrozenDictionary<string, TypeRoutingCollection> _typeRoutingCollections = new Dictionary<string, TypeRoutingCollection>().ToFrozenDictionary();
#else
        private volatile Dictionary<string, TypeRoutingCollection> _typeRoutingCollections = new();
#endif

        /// <summary>
        /// Update the routing table
        /// </summary>
        /// <param name="processors"></param>
        public void Update(IEnumerable<IMessageProcessor> processors)
        {
            var newTypeMap = new Dictionary<string, TypeRoutingCollection>();
            foreach (var entry in processors)
            {
                foreach (var route in entry.MessageRouter.Routes)
                {
                    if (!newTypeMap.ContainsKey(route.TypeIdentifier))
                        newTypeMap.Add(route.TypeIdentifier, new TypeRoutingCollection(route.DeserializationType));

                    if (!newTypeMap[route.TypeIdentifier].Handlers.Contains(entry))
                        newTypeMap[route.TypeIdentifier].Handlers.Add(entry);
                }
            }

            foreach (var entry in newTypeMap)
                entry.Value.BuildTopicIndex(entry.Key);

#if NET8_0_OR_GREATER
            _typeRoutingCollections = newTypeMap.ToFrozenDictionary();
#else
            _typeRoutingCollections = newTypeMap;
#endif
        }

        /// <summary>
        /// Get route table entry for a type identifier
        /// </summary>
        public TypeRoutingCollection? GetRouteTableEntry(string typeIdentifier)
        {
            return _typeRoutingCollections.TryGetValue(typeIdentifier, out var entry) ? entry : null;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            string GetFormattedName(Type type)
            {
                if(type.IsGenericType)
                {
                    string genericArguments = type.GetGenericArguments()
                                        .Select(x => x.Name)
                                        .Aggregate((x1, x2) => $"{x1}, {x2}");
                    return $"{type.Name.Substring(0, type.Name.IndexOf("`"))}"
                         + $"<{genericArguments}>";
                }
                return type.Name;
            }

            string GetRouteType(MessageRoute route)
            {
                var routeTypeName = route.GetType().Name;
                return routeTypeName.Contains("QueryRoute") ? "Query" : routeTypeName.Contains("EventRoute") ? "Subscription" : "";
            }

            var sb = new StringBuilder();
            foreach (var entry in _typeRoutingCollections)
            {
                sb.AppendLine($"TypeIdentifier: `{entry.Key}`, DeserializationType: `{GetFormattedName(entry.Value.DeserializationType)}`");
                foreach(var item in entry.Value.Handlers)
                {
                    var typeRoutes = item.MessageRouter.Routes.Where(x => x.TypeIdentifier == entry.Key).ToList();
                    if (typeRoutes.Count == 1)
                    {
                        var route = typeRoutes[0];
                        sb.Append($" - {GetRouteType(route)}");
                        if (route.TopicFilter != null)
                            sb.AppendLine($" with filter `{route.TopicFilter}`");
                        else
                            sb.AppendLine(" without filter");
                    }
                    else
                    {
                        sb.AppendLine(" - ");
                        foreach (var route in typeRoutes)
                        {
                            if (route.TopicFilter == null)
                                sb.AppendLine($"   {GetRouteType(route)} Route without topic filter");
                            else
                                sb.AppendLine($"   {GetRouteType(route)} Route with topic filter `{route.TopicFilter}`");                            
                        }
                    }

                }
            }

            return sb.ToString();
        }
    }

    /// <summary>
    /// Routing table entry
    /// </summary>
    public record TypeRoutingCollection
    {
        private readonly List<int> _alwaysDispatch = new();
        private Dictionary<string, List<int>>? _handlersByTopic;

        /// <summary>
        /// Whether the deserialization type is string
        /// </summary>
        public bool IsStringOutput { get; set; }
        /// <summary>
        /// The deserialization type
        /// </summary>
        public Type DeserializationType { get; set; }
        /// <summary>
        /// Message processors
        /// </summary>
        public List<IMessageProcessor> Handlers { get; set; }

        /// <summary>
        /// ctor
        /// </summary>
        public TypeRoutingCollection(Type deserializationType)
        {
            IsStringOutput = deserializationType == typeof(string);
            DeserializationType = deserializationType;
            Handlers = new List<IMessageProcessor>();
        }

        internal void BuildTopicIndex(string typeIdentifier)
        {
            for (var index = 0; index < Handlers.Count; index++)
            {
                var handler = Handlers[index];
                // Queries and other processors retain their existing dispatch behavior.
                if (handler is not Subscription
                    || handler.MessageRouter.GetBuiltRoutes(typeIdentifier) is not { } routes
                    || routes.HasUnfilteredRoutes)
                {
                    _alwaysDispatch.Add(index);
                    continue;
                }

                foreach (var topic in routes.TopicFilters)
                {
                    _handlersByTopic ??= new Dictionary<string, List<int>>(StringComparer.Ordinal);
                    if (!_handlersByTopic.TryGetValue(topic, out var topicHandlers))
                    {
                        topicHandlers = new List<int>();
                        _handlersByTopic.Add(topic, topicHandlers);
                    }

                    topicHandlers.Add(index);
                }
            }

            if (_handlersByTopic == null || _alwaysDispatch.Count == 0)
                return;

            // Each topic gets a complete dispatch list in registration order.
            foreach (var topicHandlers in _handlersByTopic.Values)
            {
                topicHandlers.AddRange(_alwaysDispatch);
                topicHandlers.Sort();
            }
        }

        internal bool Handle(string typeIdentifier, string? topicFilter, SocketConnection connection, DateTime receiveTime, string? originalData, object data)
        {
            // Dispatch the message to each interested handler
            // Either the alwaysDispatch list or the topic-specific, which includes the alwaysDispatch list

            var handlerIndexes = _alwaysDispatch;
            if (topicFilter != null && _handlersByTopic?.TryGetValue(topicFilter, out var topicHandlers) == true)
                handlerIndexes = topicHandlers;

            var processed = false;
            foreach (var handlerIndex in handlerIndexes)
                processed |= Handlers[handlerIndex].Handle(typeIdentifier, topicFilter, connection, receiveTime, originalData, data);

            return processed;
        }
    }
}
