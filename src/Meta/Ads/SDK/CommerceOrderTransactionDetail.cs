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
    public class CommerceOrderTransactionDetail : APINode
    {
        [JsonProperty("merchant_order_id")]
        public string? MerchantOrderId { get; set; }

        [JsonProperty("net_payment_amount")]
        public Object? NetPaymentAmount { get; set; }

        [JsonProperty("order_created")]
        public string? OrderCreated { get; set; }

        [JsonProperty("order_details")]
        public CommerceOrder? OrderDetails { get; set; }

        [JsonProperty("order_id")]
        public string? OrderId { get; set; }

        [JsonProperty("payout_reference_id")]
        public string? PayoutReferenceId { get; set; }

        [JsonProperty("postal_code")]
        public string? PostalCode { get; set; }

        [JsonProperty("processing_fee")]
        public Object? ProcessingFee { get; set; }

        [JsonProperty("state")]
        public string? State { get; set; }

        [JsonProperty("tax_rate")]
        public string? TaxRate { get; set; }

        [JsonProperty("transaction_date")]
        public string? TransactionDate { get; set; }

        [JsonProperty("transaction_type")]
        public string? TransactionType { get; set; }

        [JsonProperty("transfer_id")]
        public string? TransferId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        public CommerceOrderTransactionDetail()
        {
        }

    }
}
