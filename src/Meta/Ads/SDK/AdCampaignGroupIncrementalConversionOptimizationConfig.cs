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
    public class AdCampaignGroupIncrementalConversionOptimizationConfig : APINode
    {
        [JsonProperty("action_type")]
        public string? ActionType { get; set; }

        [JsonProperty("ad_study_end_time")]
        public string? AdStudyEndTime { get; set; }

        [JsonProperty("ad_study_id")]
        public string? AdStudyId { get; set; }

        [JsonProperty("ad_study_name")]
        public string? AdStudyName { get; set; }

        [JsonProperty("ad_study_start_time")]
        public string? AdStudyStartTime { get; set; }

        [JsonProperty("cell_id")]
        public string? CellId { get; set; }

        [JsonProperty("cell_name")]
        public string? CellName { get; set; }

        [JsonProperty("holdout_size")]
        public double? HoldoutSize { get; set; }

        [JsonProperty("ico_type")]
        public string? IcoType { get; set; }

        [JsonProperty("objectives")]
        public List<Object>? Objectives { get; set; }

        public AdCampaignGroupIncrementalConversionOptimizationConfig()
        {
        }

    }
}
