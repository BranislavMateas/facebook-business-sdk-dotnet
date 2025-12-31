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
    public class AdCampaignStats : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("actions")]
        public Object? Actions { get; set; }

        [JsonProperty("adgroup_id")]
        public string? AdgroupId { get; set; }

        [JsonProperty("campaign_id")]
        public string? CampaignId { get; set; }

        [JsonProperty("campaign_ids")]
        public List<string>? CampaignIds { get; set; }

        [JsonProperty("clicks")]
        public long? Clicks { get; set; }

        [JsonProperty("end_time")]
        public Object? EndTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("impressions")]
        public string? Impressions { get; set; }

        [JsonProperty("inline_actions")]
        public Dictionary<string, object>? InlineActions { get; set; }

        [JsonProperty("io_number")]
        public long? IoNumber { get; set; }

        [JsonProperty("is_completed")]
        public bool? IsCompleted { get; set; }

        [JsonProperty("line_number")]
        public long? LineNumber { get; set; }

        [JsonProperty("newsfeed_position")]
        public Object? NewsfeedPosition { get; set; }

        [JsonProperty("social_clicks")]
        public long? SocialClicks { get; set; }

        [JsonProperty("social_impressions")]
        public string? SocialImpressions { get; set; }

        [JsonProperty("social_spent")]
        public long? SocialSpent { get; set; }

        [JsonProperty("social_unique_clicks")]
        public long? SocialUniqueClicks { get; set; }

        [JsonProperty("social_unique_impressions")]
        public string? SocialUniqueImpressions { get; set; }

        [JsonProperty("spent")]
        public long? Spent { get; set; }

        [JsonProperty("start_time")]
        public Object? StartTime { get; set; }

        [JsonProperty("topline_id")]
        public string? ToplineId { get; set; }

        [JsonProperty("unique_clicks")]
        public long? UniqueClicks { get; set; }

        [JsonProperty("unique_impressions")]
        public string? UniqueImpressions { get; set; }

        public AdCampaignStats()
        {
        }

    }
}
