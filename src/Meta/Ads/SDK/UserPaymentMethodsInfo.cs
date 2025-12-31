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
    public class UserPaymentMethodsInfo : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("available_card_types")]
        public List<string>? AvailableCardTypes { get; set; }

        [JsonProperty("available_payment_methods")]
        public List<string>? AvailablePaymentMethods { get; set; }

        [JsonProperty("available_payment_methods_details")]
        public List<Object>? AvailablePaymentMethodsDetails { get; set; }

        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("existing_payment_methods")]
        public List<Object>? ExistingPaymentMethods { get; set; }

        public UserPaymentMethodsInfo()
        {
        }

    }
}
