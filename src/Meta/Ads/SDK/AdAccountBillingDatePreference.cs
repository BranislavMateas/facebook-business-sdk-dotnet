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
    public class AdAccountBillingDatePreference : APINode
    {
        [JsonProperty("ad_account")]
        public AdAccount? AdAccount { get; set; }

        [JsonProperty("day_of_month")]
        public long? DayOfMonth { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("next_bill_date")]
        public string? NextBillDate { get; set; }

        [JsonProperty("time_created")]
        public string? TimeCreated { get; set; }

        [JsonProperty("time_effective")]
        public string? TimeEffective { get; set; }

        public AdAccountBillingDatePreference()
        {
        }

    }
}
