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
    public class Transaction : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("app_amount")]
        public Object? AppAmount { get; set; }

        [JsonProperty("billing_end_time")]
        public long? BillingEndTime { get; set; }

        [JsonProperty("billing_reason")]
        public string? BillingReason { get; set; }

        [JsonProperty("billing_start_time")]
        public long? BillingStartTime { get; set; }

        [JsonProperty("card_charge_mode")]
        public long? CardChargeMode { get; set; }

        [JsonProperty("charge_type")]
        public string? ChargeType { get; set; }

        [JsonProperty("checkout_campaign_group_id")]
        public string? CheckoutCampaignGroupId { get; set; }

        [JsonProperty("credential_id")]
        public string? CredentialId { get; set; }

        [JsonProperty("fatura_id")]
        public long? FaturaId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_business_ec_charge")]
        public bool? IsBusinessEcCharge { get; set; }

        [JsonProperty("is_funding_event")]
        public bool? IsFundingEvent { get; set; }

        [JsonProperty("payment_option")]
        public string? PaymentOption { get; set; }

        [JsonProperty("product_type")]
        public ProductType? ProductType { get; set; }

        [JsonProperty("provider_amount")]
        public Object? ProviderAmount { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("time")]
        public long? Time { get; set; }

        [JsonProperty("tracking_id")]
        public string? TrackingId { get; set; }

        [JsonProperty("transaction_type")]
        public string? TransactionType { get; set; }

        [JsonProperty("tx_type")]
        public long? TxType { get; set; }

        [JsonProperty("vat_invoice_id")]
        public string? VatInvoiceId { get; set; }

        public Transaction()
        {
        }

        public class ProductType
        {
            public const string CpReturnLabel = "cp_return_label";
            public const string FacebookAd = "facebook_ad";
            public const string IgAd = "ig_ad";
            public const string Whatsapp = "whatsapp";
            public const string Workplace = "workplace";
        }

        public async Task<Transaction> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<Transaction> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<Transaction>();
        }

    }
}
