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
    public class AdCampaignLearningStageInfo : APINode
    {
        [JsonProperty("attribution_windows")]
        public List<string>? AttributionWindows { get; set; }

        [JsonProperty("conversions")]
        public long? Conversions { get; set; }

        [JsonProperty("dynamic_lp_conversions_threshold")]
        public long? DynamicLpConversionsThreshold { get; set; }

        [JsonProperty("dynamic_lp_days_threshold")]
        public long? DynamicLpDaysThreshold { get; set; }

        [JsonProperty("dynamic_lp_status")]
        public string? DynamicLpStatus { get; set; }

        [JsonProperty("last_sig_edit_ts")]
        public long? LastSigEditTs { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        public AdCampaignLearningStageInfo()
        {
        }

    }
}
