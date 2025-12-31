/*
 * Copyright (c) Meta Platforms, Inc. and affiliates.
 * All rights reserved.
 *
 * This source code is licensed under the license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Meta.Ads.SDK.Interfaces;
using Meta.Ads.SDK.Utilities;

namespace Meta.Ads.SDK
{
    /// <summary>
    /// This class is auto-generated.
    ///
    /// For any issues or feature requests related to this class, please let us know
    /// on github and we'll fix in our codegen framework. We'll not be able to accept
    /// pull request for this class.
    /// </summary>
    public class CustomConversionStatsResult : APINode
    {
        [JsonProperty("aggregation")]
        public Aggregation? Aggregation { get; set; }

        [JsonProperty("data")]
        public List<Object>? Data { get; set; }

        [JsonProperty("timestamp")]
        public string? Timestamp { get; set; }

        public CustomConversionStatsResult()
        {
        }

        public class Aggregation
        {
            public const string Count = "count";
            public const string DeviceType = "device_type";
            public const string Host = "host";
            public const string PixelFire = "pixel_fire";
            public const string UnmatchedCount = "unmatched_count";
            public const string UnmatchedUsdAmount = "unmatched_usd_amount";
            public const string Url = "url";
            public const string UsdAmount = "usd_amount";
        }

    }
}
