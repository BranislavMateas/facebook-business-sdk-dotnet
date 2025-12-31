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
    public class MinimumBudget : APINode
    {
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("min_daily_budget_high_freq")]
        public long? MinDailyBudgetHighFreq { get; set; }

        [JsonProperty("min_daily_budget_imp")]
        public long? MinDailyBudgetImp { get; set; }

        [JsonProperty("min_daily_budget_low_freq")]
        public long? MinDailyBudgetLowFreq { get; set; }

        [JsonProperty("min_daily_budget_video_views")]
        public long? MinDailyBudgetVideoViews { get; set; }

        public MinimumBudget()
        {
        }

        public async Task<MinimumBudget> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<MinimumBudget> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<MinimumBudget>();
        }

    }
}
