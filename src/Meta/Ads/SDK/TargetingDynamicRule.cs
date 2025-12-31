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
    public class TargetingDynamicRule : APINode
    {
        [JsonProperty("action.type")]
        public string? ActionType { get; set; }

        [JsonProperty("ad_group_id")]
        public string? AdGroupId { get; set; }

        [JsonProperty("campaign_group_id")]
        public string? CampaignGroupId { get; set; }

        [JsonProperty("campaign_id")]
        public string? CampaignId { get; set; }

        [JsonProperty("impression_count")]
        public string? ImpressionCount { get; set; }

        [JsonProperty("page_id")]
        public string? PageId { get; set; }

        [JsonProperty("post")]
        public string? Post { get; set; }

        [JsonProperty("retention_seconds")]
        public string? RetentionSeconds { get; set; }

        public TargetingDynamicRule()
        {
        }

    }
}
