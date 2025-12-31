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
    public class AdAccountPaymentOptions : APINode
    {
        [JsonProperty("available_altpay_options")]
        public List<Object>? AvailableAltpayOptions { get; set; }

        [JsonProperty("available_card_types")]
        public List<string>? AvailableCardTypes { get; set; }

        [JsonProperty("available_payment_options")]
        public List<string>? AvailablePaymentOptions { get; set; }

        [JsonProperty("existing_payment_methods")]
        public List<Object>? ExistingPaymentMethods { get; set; }

        public AdAccountPaymentOptions()
        {
        }

    }
}
