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
    public class CommerceOrder : APINode
    {
        [JsonProperty("buyer_details")]
        public Object? BuyerDetails { get; set; }

        [JsonProperty("channel")]
        public string? Channel { get; set; }

        [JsonProperty("contains_bopis_items")]
        public bool? ContainsBopisItems { get; set; }

        [JsonProperty("created")]
        public string? Created { get; set; }

        [JsonProperty("estimated_payment_details")]
        public Object? EstimatedPaymentDetails { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_group_buy")]
        public bool? IsGroupBuy { get; set; }

        [JsonProperty("is_test_order")]
        public bool? IsTestOrder { get; set; }

        [JsonProperty("last_updated")]
        public string? LastUpdated { get; set; }

        [JsonProperty("merchant_order_id")]
        public string? MerchantOrderId { get; set; }

        [JsonProperty("order_status")]
        public Object? OrderStatus { get; set; }

        [JsonProperty("pre_order_details")]
        public Object? PreOrderDetails { get; set; }

        [JsonProperty("selected_shipping_option")]
        public Object? SelectedShippingOption { get; set; }

        [JsonProperty("ship_by_date")]
        public string? ShipByDate { get; set; }

        [JsonProperty("shipping_address")]
        public Object? ShippingAddress { get; set; }

        public CommerceOrder()
        {
        }

        public CommerceOrder(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Filters
        {
            public const string HasCancellations = "HAS_CANCELLATIONS";
            public const string HasFulfillments = "HAS_FULFILLMENTS";
            public const string HasRefunds = "HAS_REFUNDS";
            public const string NoCancellations = "NO_CANCELLATIONS";
            public const string NoRefunds = "NO_REFUNDS";
            public const string NoShipments = "NO_SHIPMENTS";
        }

        public class State
        {
            public const string Completed = "COMPLETED";
            public const string Created = "CREATED";
            public const string FbProcessing = "FB_PROCESSING";
            public const string InProgress = "IN_PROGRESS";
        }

        public class ReasonCode
        {
            public const string BuyersRemorse = "BUYERS_REMORSE";
            public const string DamagedGoods = "DAMAGED_GOODS";
            public const string FacebookInitiated = "FACEBOOK_INITIATED";
            public const string NotAsDescribed = "NOT_AS_DESCRIBED";
            public const string QualityIssue = "QUALITY_ISSUE";
            public const string RefundCompromised = "REFUND_COMPROMISED";
            public const string RefundForReturn = "REFUND_FOR_RETURN";
            public const string RefundReasonOther = "REFUND_REASON_OTHER";
            public const string RefundSfiFake = "REFUND_SFI_FAKE";
            public const string RefundSfiReal = "REFUND_SFI_REAL";
            public const string WrongItem = "WRONG_ITEM";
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
