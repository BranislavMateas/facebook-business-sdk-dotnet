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
    public class ReachFrequencyEstimatesCurve : APINode
    {
        [JsonProperty("budget")]
        public List<long>? Budget { get; set; }

        [JsonProperty("conversion")]
        public List<long>? Conversion { get; set; }

        [JsonProperty("impression")]
        public List<long>? Impression { get; set; }

        [JsonProperty("interpolated_reach")]
        public double? InterpolatedReach { get; set; }

        [JsonProperty("num_points")]
        public long? NumPoints { get; set; }

        [JsonProperty("raw_impression")]
        public List<long>? RawImpression { get; set; }

        [JsonProperty("raw_reach")]
        public List<long>? RawReach { get; set; }

        [JsonProperty("reach")]
        public List<long>? Reach { get; set; }

        public ReachFrequencyEstimatesCurve()
        {
        }

    }
}
