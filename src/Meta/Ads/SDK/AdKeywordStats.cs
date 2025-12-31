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
    public class AdKeywordStats : APINode
    {
        [JsonProperty("actions")]
        public List<AdsActionStats>? Actions { get; set; }

        [JsonProperty("clicks")]
        public long? Clicks { get; set; }

        [JsonProperty("cost_per_total_action")]
        public double? CostPerTotalAction { get; set; }

        [JsonProperty("cost_per_unique_click")]
        public double? CostPerUniqueClick { get; set; }

        [JsonProperty("cpc")]
        public double? Cpc { get; set; }

        [JsonProperty("cpm")]
        public double? Cpm { get; set; }

        [JsonProperty("cpp")]
        public double? Cpp { get; set; }

        [JsonProperty("ctr")]
        public double? Ctr { get; set; }

        [JsonProperty("frequency")]
        public double? Frequency { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("impressions")]
        public long? Impressions { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("reach")]
        public long? Reach { get; set; }

        [JsonProperty("spend")]
        public double? Spend { get; set; }

        [JsonProperty("total_actions")]
        public long? TotalActions { get; set; }

        [JsonProperty("total_unique_actions")]
        public long? TotalUniqueActions { get; set; }

        [JsonProperty("unique_actions")]
        public List<AdsActionStats>? UniqueActions { get; set; }

        [JsonProperty("unique_clicks")]
        public long? UniqueClicks { get; set; }

        [JsonProperty("unique_ctr")]
        public double? UniqueCtr { get; set; }

        [JsonProperty("unique_impressions")]
        public long? UniqueImpressions { get; set; }

        public AdKeywordStats()
        {
        }

        public async Task<AdKeywordStats> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<AdKeywordStats> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<AdKeywordStats>();
        }

    }
}
