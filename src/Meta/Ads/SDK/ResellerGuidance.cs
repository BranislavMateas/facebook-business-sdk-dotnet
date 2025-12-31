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
    public class ResellerGuidance : APINode
    {
        [JsonProperty("ad_account_first_spend_date")]
        public string? AdAccountFirstSpendDate { get; set; }

        [JsonProperty("ad_account_id")]
        public string? AdAccountId { get; set; }

        [JsonProperty("adopted_guidance_l7d")]
        public List<string>? AdoptedGuidanceL7d { get; set; }

        [JsonProperty("advertiser_name")]
        public string? AdvertiserName { get; set; }

        [JsonProperty("attributed_to_reseller_l7d")]
        public bool? AttributedToResellerL7d { get; set; }

        [JsonProperty("available_guidance")]
        public List<string>? AvailableGuidance { get; set; }

        [JsonProperty("guidance_adoption_rate_l7d")]
        public double? GuidanceAdoptionRateL7d { get; set; }

        [JsonProperty("nurtured_by_reseller_l7d")]
        public bool? NurturedByResellerL7d { get; set; }

        [JsonProperty("planning_agency_name")]
        public string? PlanningAgencyName { get; set; }

        [JsonProperty("recommendation_time")]
        public string? RecommendationTime { get; set; }

        [JsonProperty("reporting_ds")]
        public string? ReportingDs { get; set; }

        [JsonProperty("reseller")]
        public Business? Reseller { get; set; }

        [JsonProperty("revenue_l30d")]
        public double? RevenueL30d { get; set; }

        [JsonProperty("ultimate_advertiser_name")]
        public string? UltimateAdvertiserName { get; set; }

        public ResellerGuidance()
        {
        }

    }
}
