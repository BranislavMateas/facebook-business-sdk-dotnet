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
    public class CustomAudienceSharedAccountCampaignInfo : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("account_name")]
        public string? AccountName { get; set; }

        [JsonProperty("adset_excluding_count")]
        public long? AdsetExcludingCount { get; set; }

        [JsonProperty("adset_including_count")]
        public long? AdsetIncludingCount { get; set; }

        [JsonProperty("campaign_delivery_status")]
        public string? CampaignDeliveryStatus { get; set; }

        [JsonProperty("campaign_objective")]
        public string? CampaignObjective { get; set; }

        [JsonProperty("campaign_pages")]
        public List<Object>? CampaignPages { get; set; }

        [JsonProperty("campaign_schedule")]
        public string? CampaignSchedule { get; set; }

        public CustomAudienceSharedAccountCampaignInfo()
        {
        }

    }
}
