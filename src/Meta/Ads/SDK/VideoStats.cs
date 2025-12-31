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
    public class VideoStats : APINode
    {
        [JsonProperty("aggregate")]
        public List<Dictionary<string, Object>>? Aggregate { get; set; }

        [JsonProperty("error")]
        public string? Error { get; set; }

        [JsonProperty("metadata")]
        public List<Dictionary<string, Object>>? Metadata { get; set; }

        [JsonProperty("time_series")]
        public List<Dictionary<string, List<Object>>>? TimeSeries { get; set; }

        [JsonProperty("totals")]
        public List<Dictionary<string, Object>>? Totals { get; set; }

        [JsonProperty("x_axis_breakdown")]
        public List<List<Dictionary<string, Object>>>? XAxisBreakdown { get; set; }

        public VideoStats()
        {
        }

    }
}
