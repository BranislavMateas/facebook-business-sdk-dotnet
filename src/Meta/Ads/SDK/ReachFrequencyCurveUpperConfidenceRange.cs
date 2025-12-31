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
    public class ReachFrequencyCurveUpperConfidenceRange : APINode
    {
        [JsonProperty("impression_upper")]
        public List<long>? ImpressionUpper { get; set; }

        [JsonProperty("num_points")]
        public long? NumPoints { get; set; }

        [JsonProperty("reach")]
        public List<long>? Reach { get; set; }

        [JsonProperty("reach_upper")]
        public List<long>? ReachUpper { get; set; }

        [JsonProperty("uniq_video_views_2s_upper")]
        public List<long>? UniqVideoViews2sUpper { get; set; }

        [JsonProperty("video_views_2s_upper")]
        public List<long>? VideoViews2sUpper { get; set; }

        public ReachFrequencyCurveUpperConfidenceRange()
        {
        }

    }
}
