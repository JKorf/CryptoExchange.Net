using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// Order book depth support
    /// </summary>
    public class SharedDepthSupport
    {
        /// <summary>
        /// The supported fixed depth levels.
        /// </summary>
        public int[]? SupportedDepths { get; }
        /// <summary>
        /// The minimal depth level
        /// </summary>
        public int? MinDepth { get; }
        /// <summary>
        /// The max depth level
        /// </summary>
        public int? MaxDepth { get; }
        /// <summary>
        /// Whether full depth is supported
        /// </summary>
        public bool SupportsFullDepth { get; }

        /// <summary>
        /// ctor
        /// </summary>
        public SharedDepthSupport(int[] supportedDepths, bool supportsFullDepth)
        {
            SupportedDepths = supportedDepths;
            SupportsFullDepth = supportsFullDepth;
        }

        /// <summary>
        /// ctor
        /// </summary>
        public SharedDepthSupport(int minDepth, int maxDepth, bool supportsFullDepth)
        {
            MinDepth = minDepth;
            MaxDepth = maxDepth;
            SupportsFullDepth = supportsFullDepth;
        }

        /// <summary>
        /// Get the supported depth best matching the requested minimal depth. Note that a lower depth may be returned if there is no better alternative, or null for a full depth book
        /// </summary>
        /// <param name="minDepth">Min depth</param>
        public int? GetSupportedDepth(int minDepth)
        {
            if (MinDepth != null && MaxDepth != null)
            {
                if (minDepth >= MinDepth && minDepth <= MaxDepth)
                {
                    return minDepth;
                }

                if (minDepth < MinDepth)
                {
                    return MinDepth;
                }

                return MaxDepth;
            }

            foreach (var level in SupportedDepths!)
            {
                if (minDepth <= level)
                {
                    return level;
                }
            }

            if (SupportsFullDepth)
            {
                return null;
            }

            return SupportedDepths!.Last();
        }

        /// <summary>
        /// Check whether a specific depth is supported
        /// </summary>
        /// <param name="depth">The depth level, or null to check full depth support</param>
        public bool IsSupported(int? depth)
        {
            if (depth == null)
                return SupportsFullDepth;

            if (MinDepth != null && MaxDepth != null)
                return depth >= MinDepth && depth <= MaxDepth;

            return SupportedDepths!.Contains(depth.Value);
        }
    }
}
