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
    public class ReachFrequencySpec : APINode
    {
        [JsonProperty("countries")]
        public List<string>? Countries { get; set; }

        [JsonProperty("default_creation_data")]
        public Object? DefaultCreationData { get; set; }

        [JsonProperty("global_io_max_campaign_duration")]
        public long? GlobalIoMaxCampaignDuration { get; set; }

        [JsonProperty("max_campaign_duration")]
        public Object? MaxCampaignDuration { get; set; }

        [JsonProperty("max_days_to_finish")]
        public Object? MaxDaysToFinish { get; set; }

        [JsonProperty("max_pause_without_prediction_rerun")]
        public Object? MaxPauseWithoutPredictionRerun { get; set; }

        [JsonProperty("min_campaign_duration")]
        public Object? MinCampaignDuration { get; set; }

        [JsonProperty("min_reach_limits")]
        public Object? MinReachLimits { get; set; }

        public ReachFrequencySpec()
        {
        }

    }
}
