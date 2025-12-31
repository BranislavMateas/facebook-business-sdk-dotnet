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
    public class PaymentEnginePayment : APINode
    {
        [JsonProperty("actions")]
        public List<Object>? Actions { get; set; }

        [JsonProperty("application")]
        public Application? Application { get; set; }

        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("disputes")]
        public List<Object>? Disputes { get; set; }

        [JsonProperty("fraud_status")]
        public string? FraudStatus { get; set; }

        [JsonProperty("fulfillment_status")]
        public string? FulfillmentStatus { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_from_ad")]
        public bool? IsFromAd { get; set; }

        [JsonProperty("is_from_page_post")]
        public bool? IsFromPagePost { get; set; }

        [JsonProperty("items")]
        public List<Object>? Items { get; set; }

        [JsonProperty("payout_foreign_exchange_rate")]
        public double? PayoutForeignExchangeRate { get; set; }

        [JsonProperty("phone_support_eligible")]
        public bool? PhoneSupportEligible { get; set; }

        [JsonProperty("platform")]
        public string? Platform { get; set; }

        [JsonProperty("refundable_amount")]
        public CurrencyAmount? RefundableAmount { get; set; }

        [JsonProperty("request_id")]
        public string? RequestId { get; set; }

        [JsonProperty("tax")]
        public string? Tax { get; set; }

        [JsonProperty("tax_country")]
        public string? TaxCountry { get; set; }

        [JsonProperty("test")]
        public long? Test { get; set; }

        [JsonProperty("user")]
        public User? User { get; set; }

        public PaymentEnginePayment()
        {
        }

        public PaymentEnginePayment(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Reason
        {
            public const string BannedUser = "BANNED_USER";
            public const string DeniedRefund = "DENIED_REFUND";
            public const string GrantedReplacementItem = "GRANTED_REPLACEMENT_ITEM";
        }

    }
}
