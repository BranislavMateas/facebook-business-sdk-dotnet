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
    public class AdAccountPromotionProgressBar : APINode
    {
        [JsonProperty("adaccount_permission")]
        public bool? AdaccountPermission { get; set; }

        [JsonProperty("coupon_currency")]
        public string? CouponCurrency { get; set; }

        [JsonProperty("coupon_value")]
        public long? CouponValue { get; set; }

        [JsonProperty("expiration_time")]
        public string? ExpirationTime { get; set; }

        [JsonProperty("progress_completed")]
        public bool? ProgressCompleted { get; set; }

        [JsonProperty("promotion_type")]
        public string? PromotionType { get; set; }

        [JsonProperty("spend_requirement_in_cent")]
        public long? SpendRequirementInCent { get; set; }

        [JsonProperty("spend_since_enrollment")]
        public long? SpendSinceEnrollment { get; set; }

        public AdAccountPromotionProgressBar()
        {
        }

    }
}
