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
    public class PaymentSubscription : APINode
    {
        [JsonProperty("amount")]
        public string? Amount { get; set; }

        [JsonProperty("app_param_data")]
        public string? AppParamData { get; set; }

        [JsonProperty("application")]
        public Application? Application { get; set; }

        [JsonProperty("billing_period")]
        public string? BillingPeriod { get; set; }

        [JsonProperty("canceled_reason")]
        public string? CanceledReason { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("last_payment")]
        public PaymentEnginePayment? LastPayment { get; set; }

        [JsonProperty("next_bill_time")]
        public string? NextBillTime { get; set; }

        [JsonProperty("next_period_amount")]
        public string? NextPeriodAmount { get; set; }

        [JsonProperty("next_period_currency")]
        public string? NextPeriodCurrency { get; set; }

        [JsonProperty("next_period_product")]
        public string? NextPeriodProduct { get; set; }

        [JsonProperty("payment_status")]
        public string? PaymentStatus { get; set; }

        [JsonProperty("pending_cancel")]
        public bool? PendingCancel { get; set; }

        [JsonProperty("period_start_time")]
        public string? PeriodStartTime { get; set; }

        [JsonProperty("product")]
        public string? Product { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("test")]
        public long? Test { get; set; }

        [JsonProperty("trial_amount")]
        public string? TrialAmount { get; set; }

        [JsonProperty("trial_currency")]
        public string? TrialCurrency { get; set; }

        [JsonProperty("trial_expiry_time")]
        public string? TrialExpiryTime { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("user")]
        public User? User { get; set; }

        public PaymentSubscription()
        {
        }

        public PaymentSubscription(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
