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
    public class MIXInsightsResult : APINode
    {
        [JsonProperty("daily_age_gender_breakdown")]
        public List<Dictionary<string, List<Dictionary<string, long>>>>? DailyAgeGenderBreakdown { get; set; }

        [JsonProperty("daily_audio_library_values")]
        public List<Dictionary<string, long>>? DailyAudioLibraryValues { get; set; }

        [JsonProperty("daily_ugc_values")]
        public List<Dictionary<string, long>>? DailyUgcValues { get; set; }

        [JsonProperty("daily_values")]
        public List<Dictionary<string, long>>? DailyValues { get; set; }

        [JsonProperty("metric")]
        public string? Metric { get; set; }

        [JsonProperty("monthly_audio_library_values")]
        public List<Dictionary<string, long>>? MonthlyAudioLibraryValues { get; set; }

        [JsonProperty("monthly_ugc_values")]
        public List<Dictionary<string, long>>? MonthlyUgcValues { get; set; }

        [JsonProperty("monthly_values")]
        public List<Dictionary<string, long>>? MonthlyValues { get; set; }

        [JsonProperty("percent_growth")]
        public double? PercentGrowth { get; set; }

        [JsonProperty("shielded_fields")]
        public List<Dictionary<string, List<Dictionary<string, bool>>>>? ShieldedFields { get; set; }

        [JsonProperty("total_age_gender_breakdown")]
        public List<Dictionary<string, long>>? TotalAgeGenderBreakdown { get; set; }

        [JsonProperty("total_audio_library_value")]
        public long? TotalAudioLibraryValue { get; set; }

        [JsonProperty("total_country_breakdown")]
        public List<Dictionary<string, long>>? TotalCountryBreakdown { get; set; }

        [JsonProperty("total_locale_breakdown")]
        public List<Dictionary<string, long>>? TotalLocaleBreakdown { get; set; }

        [JsonProperty("total_product_breakdown")]
        public List<Dictionary<string, long>>? TotalProductBreakdown { get; set; }

        [JsonProperty("total_ugc_value")]
        public long? TotalUgcValue { get; set; }

        [JsonProperty("total_value")]
        public long? TotalValue { get; set; }

        [JsonProperty("trending_age")]
        public List<Dictionary<string, List<Dictionary<string, double>>>>? TrendingAge { get; set; }

        [JsonProperty("trending_gender")]
        public List<Dictionary<string, List<Dictionary<string, double>>>>? TrendingGender { get; set; }

        [JsonProperty("trending_interest")]
        public List<Dictionary<string, List<Dictionary<string, double>>>>? TrendingInterest { get; set; }

        [JsonProperty("trending_territory")]
        public List<Dictionary<string, List<Dictionary<string, double>>>>? TrendingTerritory { get; set; }

        public MIXInsightsResult()
        {
        }

    }
}
