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
    public class ConversionHealthKPI : APINode
    {
        [JsonProperty("health_indicator")]
        public string? HealthIndicator { get; set; }

        [JsonProperty("impacted_browsers_match_rate")]
        public double? ImpactedBrowsersMatchRate { get; set; }

        [JsonProperty("impacted_browsers_match_rate_mom_trend")]
        public double? ImpactedBrowsersMatchRateMomTrend { get; set; }

        [JsonProperty("impacted_browsers_traffic_share")]
        public double? ImpactedBrowsersTrafficShare { get; set; }

        [JsonProperty("impacted_browsers_traffic_share_mom_trend")]
        public double? ImpactedBrowsersTrafficShareMomTrend { get; set; }

        [JsonProperty("match_rate")]
        public double? MatchRate { get; set; }

        [JsonProperty("match_rate_mom_trend")]
        public double? MatchRateMomTrend { get; set; }

        [JsonProperty("match_rate_vertical_benchmark")]
        public double? MatchRateVerticalBenchmark { get; set; }

        [JsonProperty("match_rate_vs_benchmark_mom_trend")]
        public double? MatchRateVsBenchmarkMomTrend { get; set; }

        public ConversionHealthKPI()
        {
        }

    }
}
