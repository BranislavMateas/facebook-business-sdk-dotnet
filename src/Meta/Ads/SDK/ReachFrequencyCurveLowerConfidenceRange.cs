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
    public class ReachFrequencyCurveLowerConfidenceRange : APINode
    {
        [JsonProperty("impression_lower")]
        public List<long>? ImpressionLower { get; set; }

        [JsonProperty("num_points")]
        public long? NumPoints { get; set; }

        [JsonProperty("reach")]
        public List<long>? Reach { get; set; }

        [JsonProperty("reach_lower")]
        public List<long>? ReachLower { get; set; }

        [JsonProperty("uniq_video_views_2s_lower")]
        public List<long>? UniqVideoViews2sLower { get; set; }

        [JsonProperty("video_views_2s_lower")]
        public List<long>? VideoViews2sLower { get; set; }

        public ReachFrequencyCurveLowerConfidenceRange()
        {
        }

    }
}
