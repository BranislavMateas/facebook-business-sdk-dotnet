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
    public class AdsCustomPivotsPreview : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("account_name")]
        public string? AccountName { get; set; }

        [JsonProperty("ad_id")]
        public string? AdId { get; set; }

        [JsonProperty("ad_name")]
        public string? AdName { get; set; }

        [JsonProperty("adset_id")]
        public string? AdsetId { get; set; }

        [JsonProperty("adset_name")]
        public string? AdsetName { get; set; }

        [JsonProperty("campaign_id")]
        public string? CampaignId { get; set; }

        [JsonProperty("campaign_name")]
        public string? CampaignName { get; set; }

        [JsonProperty("custom_breakdown")]
        public List<string>? CustomBreakdown { get; set; }

        public AdsCustomPivotsPreview()
        {
        }

    }
}
