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
    public class WoodhengeSupporter : APINode
    {
        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_gifted_subscription")]
        public bool? IsGiftedSubscription { get; set; }

        [JsonProperty("most_recent_subscription_time")]
        public string? MostRecentSubscriptionTime { get; set; }

        [JsonProperty("number_of_months_subscribed")]
        public long? NumberOfMonthsSubscribed { get; set; }

        [JsonProperty("user")]
        public User? User { get; set; }

        public WoodhengeSupporter()
        {
        }

        public WoodhengeSupporter(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
