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
    public class AdAccountSpendLimit : APINode
    {
        [JsonProperty("amount_spent")]
        public string? AmountSpent { get; set; }

        [JsonProperty("group_id")]
        public string? GroupId { get; set; }

        [JsonProperty("limit_id")]
        public string? LimitId { get; set; }

        [JsonProperty("limit_value")]
        public string? LimitValue { get; set; }

        [JsonProperty("time_created")]
        public long? TimeCreated { get; set; }

        [JsonProperty("time_start")]
        public long? TimeStart { get; set; }

        [JsonProperty("time_stop")]
        public long? TimeStop { get; set; }

        public AdAccountSpendLimit()
        {
        }

    }
}
