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
    public class DirectDebit : APINode
    {
        [JsonProperty("bank_account_last_4")]
        public string? BankAccountLast4 { get; set; }

        [JsonProperty("bank_code_last_4")]
        public string? BankCodeLast4 { get; set; }

        [JsonProperty("bank_name")]
        public string? BankName { get; set; }

        [JsonProperty("default_receiving_method_products")]
        public List<string>? DefaultReceivingMethodProducts { get; set; }

        [JsonProperty("display_string")]
        public string? DisplayString { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("last_four_digits")]
        public string? LastFourDigits { get; set; }

        [JsonProperty("onboarding_url")]
        public string? OnboardingUrl { get; set; }

        [JsonProperty("owner_name")]
        public string? OwnerName { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        public DirectDebit()
        {
        }

    }
}
