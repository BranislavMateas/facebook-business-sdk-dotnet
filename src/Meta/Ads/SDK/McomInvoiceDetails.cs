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
    public class McomInvoiceDetails : APINode
    {
        [JsonProperty("additional_amounts")]
        public List<Object>? AdditionalAmounts { get; set; }

        [JsonProperty("buyer_notes")]
        public string? BuyerNotes { get; set; }

        [JsonProperty("currency_amount")]
        public Object? CurrencyAmount { get; set; }

        [JsonProperty("external_invoice_id")]
        public string? ExternalInvoiceId { get; set; }

        [JsonProperty("features")]
        public Object? Features { get; set; }

        [JsonProperty("invoice_created")]
        public long? InvoiceCreated { get; set; }

        [JsonProperty("invoice_id")]
        public string? InvoiceId { get; set; }

        [JsonProperty("invoice_instructions")]
        public string? InvoiceInstructions { get; set; }

        [JsonProperty("invoice_instructions_image_url")]
        public string? InvoiceInstructionsImageUrl { get; set; }

        [JsonProperty("invoice_updated")]
        public long? InvoiceUpdated { get; set; }

        [JsonProperty("outstanding_amount")]
        public Object? OutstandingAmount { get; set; }

        [JsonProperty("paid_amount")]
        public Object? PaidAmount { get; set; }

        [JsonProperty("payments")]
        public List<Object>? Payments { get; set; }

        [JsonProperty("platform_logo_url")]
        public string? PlatformLogoUrl { get; set; }

        [JsonProperty("platform_name")]
        public string? PlatformName { get; set; }

        [JsonProperty("product_items")]
        public List<Object>? ProductItems { get; set; }

        [JsonProperty("shipping_address")]
        public Object? ShippingAddress { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("tracking_info")]
        public Object? TrackingInfo { get; set; }

        public McomInvoiceDetails()
        {
        }

    }
}
