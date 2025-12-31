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
    public class BusinessCreativeInsights : APINode
    {
        [JsonProperty("actions")]
        public List<AdsActionStats>? Actions { get; set; }

        [JsonProperty("age")]
        public string? Age { get; set; }

        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("date_end")]
        public string? DateEnd { get; set; }

        [JsonProperty("date_start")]
        public string? DateStart { get; set; }

        [JsonProperty("device_platform")]
        public string? DevicePlatform { get; set; }

        [JsonProperty("gender")]
        public string? Gender { get; set; }

        [JsonProperty("impressions")]
        public long? Impressions { get; set; }

        [JsonProperty("inline_link_clicks")]
        public long? InlineLinkClicks { get; set; }

        [JsonProperty("objective")]
        public string? Objective { get; set; }

        [JsonProperty("optimization_goal")]
        public string? OptimizationGoal { get; set; }

        [JsonProperty("platform_position")]
        public string? PlatformPosition { get; set; }

        [JsonProperty("publisher_platform")]
        public string? PublisherPlatform { get; set; }

        [JsonProperty("quality_ranking")]
        public string? QualityRanking { get; set; }

        [JsonProperty("video_play_actions")]
        public List<AdsActionStats>? VideoPlayActions { get; set; }

        [JsonProperty("video_thruplay_watched_actions")]
        public List<AdsActionStats>? VideoThruplayWatchedActions { get; set; }

        public BusinessCreativeInsights()
        {
        }

    }
}
