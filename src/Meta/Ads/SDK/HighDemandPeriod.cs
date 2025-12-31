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
    public class HighDemandPeriod : APINode
    {
        [JsonProperty("ad_object_id")]
        public string? AdObjectId { get; set; }

        [JsonProperty("budget_value")]
        public long? BudgetValue { get; set; }

        [JsonProperty("budget_value_type")]
        public string? BudgetValueType { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("recurrence_type")]
        public string? RecurrenceType { get; set; }

        [JsonProperty("time_end")]
        public string? TimeEnd { get; set; }

        [JsonProperty("time_start")]
        public string? TimeStart { get; set; }

        [JsonProperty("weekly_schedule")]
        public List<HighDemandPeriodTimeSuggestionWeeklySegment>? WeeklySchedule { get; set; }

        public HighDemandPeriod()
        {
        }

        public HighDemandPeriod(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class BudgetValueType
        {
            public const string Absolute = "ABSOLUTE";
            public const string Multiplier = "MULTIPLIER";
        }

    }
}
