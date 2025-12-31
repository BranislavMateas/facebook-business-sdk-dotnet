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
    public class WoodhengePurchasedPAYGReceipt : APINode
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("number_of_subscriptions_purchased")]
        public long? NumberOfSubscriptionsPurchased { get; set; }

        [JsonProperty("purchase_time")]
        public string? PurchaseTime { get; set; }

        [JsonProperty("user")]
        public User? User { get; set; }

        public WoodhengePurchasedPAYGReceipt()
        {
        }

        public WoodhengePurchasedPAYGReceipt(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
