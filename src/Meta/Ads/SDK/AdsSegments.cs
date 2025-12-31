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
    public class AdsSegments : APINode
    {
        [JsonProperty("daily_audience_size")]
        public long? DailyAudienceSize { get; set; }

        [JsonProperty("daily_impressions")]
        public long? DailyImpressions { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("path")]
        public List<string>? Path { get; set; }

        [JsonProperty("popularity")]
        public double? Popularity { get; set; }

        [JsonProperty("projected_cpm")]
        public long? ProjectedCpm { get; set; }

        [JsonProperty("projected_daily_revenue")]
        public long? ProjectedDailyRevenue { get; set; }

        public AdsSegments()
        {
        }

    }
}
