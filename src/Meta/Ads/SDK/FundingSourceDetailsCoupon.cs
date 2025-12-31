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
    public class FundingSourceDetailsCoupon : APINode
    {
        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("campaign_ids")]
        public List<long>? CampaignIds { get; set; }

        [JsonProperty("child_ad_account_id")]
        public string? ChildAdAccountId { get; set; }

        [JsonProperty("child_bm_id")]
        public string? ChildBmId { get; set; }

        [JsonProperty("coupon_id")]
        public string? CouponId { get; set; }

        [JsonProperty("coupon_tiering")]
        public FundingSourceDetailsCouponTiering? CouponTiering { get; set; }

        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("display_amount")]
        public string? DisplayAmount { get; set; }

        [JsonProperty("expiration")]
        public string? Expiration { get; set; }

        [JsonProperty("original_amount")]
        public long? OriginalAmount { get; set; }

        [JsonProperty("original_display_amount")]
        public string? OriginalDisplayAmount { get; set; }

        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        [JsonProperty("vendor_id")]
        public string? VendorId { get; set; }

        public FundingSourceDetailsCoupon()
        {
        }

    }
}
