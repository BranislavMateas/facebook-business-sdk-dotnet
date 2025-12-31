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
    public class OmegaCustomerTrx : APINode
    {
        [JsonProperty("ad_account_ids")]
        public List<string>? AdAccountIds { get; set; }

        [JsonProperty("advertiser_name")]
        public string? AdvertiserName { get; set; }

        [JsonProperty("amount")]
        public string? Amount { get; set; }

        [JsonProperty("amount_due")]
        public CurrencyAmount? AmountDue { get; set; }

        [JsonProperty("billed_amount_details")]
        public Object? BilledAmountDetails { get; set; }

        [JsonProperty("billing_period")]
        public string? BillingPeriod { get; set; }

        [JsonProperty("cdn_download_uri")]
        public string? CdnDownloadUri { get; set; }

        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("download_uri")]
        public string? DownloadUri { get; set; }

        [JsonProperty("due_date")]
        public string? DueDate { get; set; }

        [JsonProperty("entity")]
        public string? Entity { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("invoice_date")]
        public string? InvoiceDate { get; set; }

        [JsonProperty("invoice_id")]
        public string? InvoiceId { get; set; }

        [JsonProperty("invoice_type")]
        public string? InvoiceType { get; set; }

        [JsonProperty("liability_type")]
        public string? LiabilityType { get; set; }

        [JsonProperty("payment_status")]
        public string? PaymentStatus { get; set; }

        [JsonProperty("payment_term")]
        public string? PaymentTerm { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        public OmegaCustomerTrx()
        {
        }

        public OmegaCustomerTrx(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Type
        {
            public const string Cm = "CM";
            public const string Dm = "DM";
            public const string Inv = "INV";
            public const string ProForma = "PRO_FORMA";
        }

    }
}
