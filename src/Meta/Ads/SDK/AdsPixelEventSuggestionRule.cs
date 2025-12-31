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
    public class AdsPixelEventSuggestionRule : APINode
    {
        [JsonProperty("7d_volume")]
        public long? 7dVolume { get; set; }

        [JsonProperty("dismissed")]
        public bool? Dismissed { get; set; }

        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("event_type")]
        public string? EventType { get; set; }

        [JsonProperty("rank")]
        public long? Rank { get; set; }

        [JsonProperty("rule")]
        public string? Rule { get; set; }

        [JsonProperty("sample_urls")]
        public List<string>? SampleUrls { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        public AdsPixelEventSuggestionRule()
        {
        }

    }
}
