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
    public class BusinessOwnedObjectOnBehalfOfRequest : APINode
    {
        [JsonProperty("business_owned_object")]
        public string? BusinessOwnedObject { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("receiving_business")]
        public Business? ReceivingBusiness { get; set; }

        [JsonProperty("requesting_business")]
        public Business? RequestingBusiness { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        public BusinessOwnedObjectOnBehalfOfRequest()
        {
        }

        public BusinessOwnedObjectOnBehalfOfRequest(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Status
        {
            public const string Approve = "APPROVE";
            public const string Canceled = "CANCELED";
            public const string Decline = "DECLINE";
            public const string Expired = "EXPIRED";
            public const string InProgress = "IN_PROGRESS";
            public const string MmaDirectAssetsApproved = "MMA_DIRECT_ASSETS_APPROVED";
            public const string MmaDirectAssetsDeclined = "MMA_DIRECT_ASSETS_DECLINED";
            public const string MmaDirectAssetsExpired = "MMA_DIRECT_ASSETS_EXPIRED";
            public const string MmaDirectAssetsPending = "MMA_DIRECT_ASSETS_PENDING";
            public const string Pending = "PENDING";
            public const string PendingEmailVerification = "PENDING_EMAIL_VERIFICATION";
            public const string PendingIntegrityReview = "PENDING_INTEGRITY_REVIEW";
        }

    }
}
