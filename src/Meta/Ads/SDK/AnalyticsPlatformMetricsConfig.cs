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
    public class AnalyticsPlatformMetricsConfig : APINode
    {
        [JsonProperty("has_a2u")]
        public bool? HasA2u { get; set; }

        [JsonProperty("has_api_calls")]
        public bool? HasApiCalls { get; set; }

        [JsonProperty("has_app_invites")]
        public bool? HasAppInvites { get; set; }

        [JsonProperty("has_fb_login")]
        public bool? HasFbLogin { get; set; }

        [JsonProperty("has_game_requests")]
        public bool? HasGameRequests { get; set; }

        [JsonProperty("has_payments")]
        public bool? HasPayments { get; set; }

        [JsonProperty("has_referrals")]
        public bool? HasReferrals { get; set; }

        [JsonProperty("has_stories")]
        public bool? HasStories { get; set; }

        [JsonProperty("has_structured_requests")]
        public bool? HasStructuredRequests { get; set; }

        public AnalyticsPlatformMetricsConfig()
        {
        }

    }
}
