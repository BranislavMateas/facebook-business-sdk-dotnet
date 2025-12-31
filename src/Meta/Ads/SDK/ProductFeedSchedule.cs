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
    public class ProductFeedSchedule : APINode
    {
        [JsonProperty("day_of_month")]
        public long? DayOfMonth { get; set; }

        [JsonProperty("day_of_week")]
        public string? DayOfWeek { get; set; }

        [JsonProperty("hour")]
        public long? Hour { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("interval")]
        public Interval? Interval { get; set; }

        [JsonProperty("interval_count")]
        public long? IntervalCount { get; set; }

        [JsonProperty("minute")]
        public long? Minute { get; set; }

        [JsonProperty("timezone")]
        public string? Timezone { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("username")]
        public string? Username { get; set; }

        public ProductFeedSchedule()
        {
        }

        public ProductFeedSchedule(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Interval
        {
            public const string Daily = "DAILY";
            public const string Hourly = "HOURLY";
            public const string Monthly = "MONTHLY";
            public const string Weekly = "WEEKLY";
        }

    }
}
