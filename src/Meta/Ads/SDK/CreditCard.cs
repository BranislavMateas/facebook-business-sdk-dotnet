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
    public class CreditCard : APINode
    {
        [JsonProperty("billing_address")]
        public Object? BillingAddress { get; set; }

        [JsonProperty("card_cobadging")]
        public string? CardCobadging { get; set; }

        [JsonProperty("card_holder_name")]
        public string? CardHolderName { get; set; }

        [JsonProperty("card_type")]
        public string? CardType { get; set; }

        [JsonProperty("credential_id")]
        public long? CredentialId { get; set; }

        [JsonProperty("default_receiving_method_products")]
        public List<string>? DefaultReceivingMethodProducts { get; set; }

        [JsonProperty("expiry_month")]
        public string? ExpiryMonth { get; set; }

        [JsonProperty("expiry_year")]
        public string? ExpiryYear { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_cvv_tricky_bin")]
        public bool? IsCvvTrickyBin { get; set; }

        [JsonProperty("is_enabled")]
        public bool? IsEnabled { get; set; }

        [JsonProperty("is_last_used")]
        public bool? IsLastUsed { get; set; }

        [JsonProperty("is_network_tokenized_in_india")]
        public bool? IsNetworkTokenizedInIndia { get; set; }

        [JsonProperty("is_soft_disabled")]
        public bool? IsSoftDisabled { get; set; }

        [JsonProperty("is_user_verified")]
        public bool? IsUserVerified { get; set; }

        [JsonProperty("is_zip_verified")]
        public bool? IsZipVerified { get; set; }

        [JsonProperty("last4")]
        public string? Last4 { get; set; }

        [JsonProperty("readable_card_type")]
        public string? ReadableCardType { get; set; }

        [JsonProperty("time_created")]
        public string? TimeCreated { get; set; }

        [JsonProperty("time_created_ts")]
        public long? TimeCreatedTs { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        public CreditCard()
        {
        }

        public CreditCard(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
