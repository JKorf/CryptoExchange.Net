using CryptoExchange.Net.Objects;
using System;
#if NET8_0_OR_GREATER
using System.Collections.Frozen;
#endif
using System.Collections.Generic;

namespace CryptoExchange.Net.Sockets.Default.Routing
{
    internal abstract class RouteCollection
    {
        protected List<MessageRoute> _routesWithoutTopicFilter;
        protected Dictionary<string, List<MessageRoute>> _routesWithTopicFilter;
#if NET8_0_OR_GREATER
        protected FrozenDictionary<string, List<MessageRoute>>? _routesWithTopicFilterFrozen;
#endif

        public Type DeserializationType { get; }
        internal bool HasUnfilteredRoutes => _routesWithoutTopicFilter.Count > 0;
        internal Dictionary<string, List<MessageRoute>>.KeyCollection TopicFilters => _routesWithTopicFilter.Keys;

        public RouteCollection(Type routeType)
        {
            _routesWithoutTopicFilter = new List<MessageRoute>();
            _routesWithTopicFilter = new Dictionary<string, List<MessageRoute>>();

            DeserializationType = routeType;
        }

        public virtual void AddRoute(string? topicFilter, MessageRoute route)
        {
            if (string.IsNullOrEmpty(topicFilter))
            {
                _routesWithoutTopicFilter.Add(route);
            }
            else
            {
                if (!_routesWithTopicFilter.TryGetValue(topicFilter!, out var list))
                {
                    list = new List<MessageRoute>();
                    _routesWithTopicFilter.Add(topicFilter!, list);
                }

                list.Add(route);
            }
        }

        public void Build()
        {
#if NET8_0_OR_GREATER
            _routesWithTopicFilterFrozen = _routesWithTopicFilter.ToFrozenDictionary();
#endif
        }

        protected List<MessageRoute>? GetRoutesWithMatchingTopicFilter(string topicFilter)
        {
#if NET8_0_OR_GREATER
            _routesWithTopicFilterFrozen!.TryGetValue(topicFilter, out var matchingTopicRoutes);
#else
            _routesWithTopicFilter.TryGetValue(topicFilter, out var matchingTopicRoutes);
#endif
            return matchingTopicRoutes;
        }

        public string[] GetRouteIdentifiers()
        {
            var result = new List<string>();
            foreach (var item in _routesWithoutTopicFilter)
                result.Add(item.TypeIdentifier);
            foreach (var routes in _routesWithTopicFilter)
            {
                foreach(var route in routes.Value)
                    result.Add(route.TypeIdentifier + routes.Key);
            }

            return result.ToArray();
        }

        public bool CanHandle(string? topicFilter)
        {
            if (_routesWithoutTopicFilter.Count > 0)
                return true;

            return topicFilter != null
                && GetRoutesWithMatchingTopicFilter(topicFilter) != null;
        }

        public abstract bool Handle(string? topicFilter, SocketConnection connection, DateTime receiveTime, string? originalData, object data, out CallResult? result);
    }
}
