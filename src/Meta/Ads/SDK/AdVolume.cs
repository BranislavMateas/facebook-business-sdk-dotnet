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
    public class AdVolume : APINode
    {
        [JsonProperty("ad_volume_break_down")]
        public List<Object>? AdVolumeBreakDown { get; set; }

        [JsonProperty("ads_running_or_in_review_count")]
        public long? AdsRunningOrInReviewCount { get; set; }

        [JsonProperty("future_limit_activation_date")]
        public string? FutureLimitActivationDate { get; set; }

        [JsonProperty("future_limit_on_ads_running_or_in_review")]
        public long? FutureLimitOnAdsRunningOrInReview { get; set; }

        [JsonProperty("individual_accounts_ad_volume")]
        public long? IndividualAccountsAdVolume { get; set; }

        [JsonProperty("is_gpa_page")]
        public bool? IsGpaPage { get; set; }

        [JsonProperty("limit_on_ads_running_or_in_review")]
        public long? LimitOnAdsRunningOrInReview { get; set; }

        [JsonProperty("owning_business_ad_volume")]
        public long? OwningBusinessAdVolume { get; set; }

        [JsonProperty("partner_business_ad_volume")]
        public long? PartnerBusinessAdVolume { get; set; }

        [JsonProperty("user_role")]
        public string? UserRole { get; set; }

        public AdVolume()
        {
        }

    }
}
