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
    public class AdAccountCustomAudienceLimits : APINode
    {
        [JsonProperty("audience_update_quota_in_total")]
        public long? AudienceUpdateQuotaInTotal { get; set; }

        [JsonProperty("audience_update_quota_left")]
        public double? AudienceUpdateQuotaLeft { get; set; }

        [JsonProperty("has_hit_audience_update_limit")]
        public bool? HasHitAudienceUpdateLimit { get; set; }

        [JsonProperty("next_audience_update_available_time")]
        public string? NextAudienceUpdateAvailableTime { get; set; }

        [JsonProperty("rate_limit_reset_time")]
        public string? RateLimitResetTime { get; set; }

        public AdAccountCustomAudienceLimits()
        {
        }

    }
}
