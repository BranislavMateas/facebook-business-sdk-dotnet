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
    public class BidSchedule : APINode
    {
        [JsonProperty("ad_object_id")]
        public string? AdObjectId { get; set; }

        [JsonProperty("bid_recurrence_type")]
        public string? BidRecurrenceType { get; set; }

        [JsonProperty("bid_timezone")]
        public string? BidTimezone { get; set; }

        [JsonProperty("bid_value")]
        public long? BidValue { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("time_end")]
        public string? TimeEnd { get; set; }

        [JsonProperty("time_start")]
        public string? TimeStart { get; set; }

        public BidSchedule()
        {
        }

        public BidSchedule(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
