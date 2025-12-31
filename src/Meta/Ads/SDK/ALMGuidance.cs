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
    public class ALMGuidance : APINode
    {
        [JsonProperty("ad_account_id")]
        public string? AdAccountId { get; set; }

        [JsonProperty("guidances")]
        public List<Object>? Guidances { get; set; }

        [JsonProperty("opportunity_score")]
        public double? OpportunityScore { get; set; }

        [JsonProperty("parent_advertiser_id")]
        public string? ParentAdvertiserId { get; set; }

        [JsonProperty("parent_advertiser_name")]
        public string? ParentAdvertiserName { get; set; }

        public ALMGuidance()
        {
        }

    }
}
