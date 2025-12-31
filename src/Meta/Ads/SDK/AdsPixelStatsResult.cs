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
    public class AdsPixelStatsResult : APINode
    {
        [JsonProperty("aggregation")]
        public string? Aggregation { get; set; }

        [JsonProperty("data")]
        public List<AdsPixelStats>? Data { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        public AdsPixelStatsResult()
        {
        }

        public class Aggregation
        {
            public const string BrowserType = "browser_type";
            public const string CustomDataField = "custom_data_field";
            public const string DeviceOs = "device_os";
            public const string DeviceType = "device_type";
            public const string Event = "event";
            public const string EventDetectionMethod = "event_detection_method";
            public const string EventProcessingResults = "event_processing_results";
            public const string EventSource = "event_source";
            public const string EventTotalCounts = "event_total_counts";
            public const string EventValueCount = "event_value_count";
            public const string HadPii = "had_pii";
            public const string Host = "host";
            public const string MatchKeys = "match_keys";
            public const string PixelFire = "pixel_fire";
            public const string Url = "url";
            public const string UrlByRule = "url_by_rule";
        }

        public async Task<AdsPixelStatsResult> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<AdsPixelStatsResult> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<AdsPixelStatsResult>();
        }

    }
}
