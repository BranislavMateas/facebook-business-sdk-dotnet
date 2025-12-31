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
    public class CommerceMerchantSettings : APINode
    {
        [JsonProperty("checkout_config")]
        public string? CheckoutConfig { get; set; }

        [JsonProperty("checkout_message")]
        public string? CheckoutMessage { get; set; }

        [JsonProperty("contact_email")]
        public string? ContactEmail { get; set; }

        [JsonProperty("cta")]
        public string? Cta { get; set; }

        [JsonProperty("display_name")]
        public string? DisplayName { get; set; }

        [JsonProperty("facebook_channel")]
        public Object? FacebookChannel { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("instagram_channel")]
        public Object? InstagramChannel { get; set; }

        [JsonProperty("korea_ftc_listing")]
        public string? KoreaFtcListing { get; set; }

        [JsonProperty("merchant_page")]
        public Profile? MerchantPage { get; set; }

        [JsonProperty("merchant_status")]
        public string? MerchantStatus { get; set; }

        [JsonProperty("offsite_iab_checkout_enabled_countries")]
        public List<string>? OffsiteIabCheckoutEnabledCountries { get; set; }

        [JsonProperty("payment_provider")]
        public string? PaymentProvider { get; set; }

        [JsonProperty("privacy_policy_localized")]
        public string? PrivacyPolicyLocalized { get; set; }

        [JsonProperty("return_policy_localized")]
        public string? ReturnPolicyLocalized { get; set; }

        [JsonProperty("shops_ads_setup")]
        public Object? ShopsAdsSetup { get; set; }

        [JsonProperty("terms")]
        public string? Terms { get; set; }

        public CommerceMerchantSettings()
        {
        }

        public CommerceMerchantSettings(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Statuses
        {
            public const string Approved = "APPROVED";
            public const string Disapproved = "DISAPPROVED";
            public const string MerchantMarkedCompleted = "MERCHANT_MARKED_COMPLETED";
            public const string Refunded = "REFUNDED";
            public const string Requested = "REQUESTED";
        }

    }
}
