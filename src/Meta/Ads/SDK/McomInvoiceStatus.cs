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
    public class McomInvoiceStatus : APINode
    {
        [JsonProperty("bank_account_number")]
        public string? BankAccountNumber { get; set; }

        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        [JsonProperty("invoice_id")]
        public string? InvoiceId { get; set; }

        [JsonProperty("invoice_status")]
        public string? InvoiceStatus { get; set; }

        [JsonProperty("page_id")]
        public string? PageId { get; set; }

        [JsonProperty("payment_method")]
        public string? PaymentMethod { get; set; }

        [JsonProperty("payment_type")]
        public string? PaymentType { get; set; }

        [JsonProperty("payout_amount")]
        public Object? PayoutAmount { get; set; }

        [JsonProperty("slip_verification_error")]
        public string? SlipVerificationError { get; set; }

        [JsonProperty("slip_verification_status")]
        public string? SlipVerificationStatus { get; set; }

        [JsonProperty("sof_transfer_id")]
        public string? SofTransferId { get; set; }

        [JsonProperty("sof_transfer_timestamp")]
        public long? SofTransferTimestamp { get; set; }

        [JsonProperty("transaction_fee")]
        public Object? TransactionFee { get; set; }

        [JsonProperty("transfer_slip")]
        public string? TransferSlip { get; set; }

        [JsonProperty("transfer_slip_qr_code")]
        public string? TransferSlipQrCode { get; set; }

        public McomInvoiceStatus()
        {
        }

    }
}
