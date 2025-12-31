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
    public class AdCampaignGroupStats : APINode
    {
        [JsonProperty("actions")]
        public Dictionary<string, long>? Actions { get; set; }

        [JsonProperty("campaign_group_id")]
        public string? CampaignGroupId { get; set; }

        [JsonProperty("clicks")]
        public long? Clicks { get; set; }

        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("impressions")]
        public long? Impressions { get; set; }

        [JsonProperty("inline_actions")]
        public Dictionary<string, long>? InlineActions { get; set; }

        [JsonProperty("social_clicks")]
        public long? SocialClicks { get; set; }

        [JsonProperty("social_impressions")]
        public long? SocialImpressions { get; set; }

        [JsonProperty("social_spent")]
        public long? SocialSpent { get; set; }

        [JsonProperty("social_unique_clicks")]
        public long? SocialUniqueClicks { get; set; }

        [JsonProperty("social_unique_impressions")]
        public long? SocialUniqueImpressions { get; set; }

        [JsonProperty("spent")]
        public long? Spent { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        [JsonProperty("unique_clicks")]
        public long? UniqueClicks { get; set; }

        [JsonProperty("unique_impressions")]
        public long? UniqueImpressions { get; set; }

        public AdCampaignGroupStats()
        {
        }

    }
}
