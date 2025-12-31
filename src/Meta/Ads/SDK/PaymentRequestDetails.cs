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
    public class PaymentRequestDetails : APINode
    {
        [JsonProperty("amount")]
        public Object? Amount { get; set; }

        [JsonProperty("creation_time")]
        public long? CreationTime { get; set; }

        [JsonProperty("note")]
        public string? Note { get; set; }

        [JsonProperty("payment_request_id")]
        public string? PaymentRequestId { get; set; }

        [JsonProperty("receiver_id")]
        public string? ReceiverId { get; set; }

        [JsonProperty("reference_number")]
        public string? ReferenceNumber { get; set; }

        [JsonProperty("sender_id")]
        public string? SenderId { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("transaction_time")]
        public long? TransactionTime { get; set; }

        public PaymentRequestDetails()
        {
        }

    }
}
