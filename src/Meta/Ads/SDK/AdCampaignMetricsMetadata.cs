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
    public class AdCampaignMetricsMetadata : APINode
    {
        [JsonProperty("boosted_component_optimization")]
        public List<string>? BoostedComponentOptimization { get; set; }

        [JsonProperty("creation_flow_tips")]
        public List<string>? CreationFlowTips { get; set; }

        [JsonProperty("default_opted_in_placements")]
        public List<Object>? DefaultOptedInPlacements { get; set; }

        [JsonProperty("delivery_growth_optimizations")]
        public List<Object>? DeliveryGrowthOptimizations { get; set; }

        [JsonProperty("duplication_flow_tips")]
        public List<string>? DuplicationFlowTips { get; set; }

        [JsonProperty("edit_flow_tips")]
        public List<string>? EditFlowTips { get; set; }

        public AdCampaignMetricsMetadata()
        {
        }

    }
}
