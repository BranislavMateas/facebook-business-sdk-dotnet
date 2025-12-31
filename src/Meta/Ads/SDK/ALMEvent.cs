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
    public class ALMEvent : APINode
    {
        [JsonProperty("ad_account_ids")]
        public List<string>? AdAccountIds { get; set; }

        [JsonProperty("campaign_ids")]
        public List<string>? CampaignIds { get; set; }

        [JsonProperty("channel")]
        public string? Channel { get; set; }

        [JsonProperty("event")]
        public string? Event { get; set; }

        [JsonProperty("event_time")]
        public string? EventTime { get; set; }

        [JsonProperty("guidance")]
        public string? Guidance { get; set; }

        [JsonProperty("guidance_detail")]
        public string? GuidanceDetail { get; set; }

        [JsonProperty("guidance_type")]
        public string? GuidanceType { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("parent_advertiser_ids")]
        public List<string>? ParentAdvertiserIds { get; set; }

        [JsonProperty("reseller_business_id")]
        public string? ResellerBusinessId { get; set; }

        [JsonProperty("sub_channel")]
        public string? SubChannel { get; set; }

        [JsonProperty("user_id")]
        public string? UserId { get; set; }

        public ALMEvent()
        {
        }

        public ALMEvent(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
