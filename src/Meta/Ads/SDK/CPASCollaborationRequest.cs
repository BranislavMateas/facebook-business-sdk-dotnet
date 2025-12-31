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
    public class CPASCollaborationRequest : APINode
    {
        [JsonProperty("brands")]
        public List<string>? Brands { get; set; }

        [JsonProperty("contact_email")]
        public string? ContactEmail { get; set; }

        [JsonProperty("contact_first_name")]
        public string? ContactFirstName { get; set; }

        [JsonProperty("contact_last_name")]
        public string? ContactLastName { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }

        [JsonProperty("receiver_business")]
        public Business? ReceiverBusiness { get; set; }

        [JsonProperty("requester_agency_or_brand")]
        public string? RequesterAgencyOrBrand { get; set; }

        [JsonProperty("sender_client_business")]
        public Business? SenderClientBusiness { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        public CPASCollaborationRequest()
        {
        }

        public CPASCollaborationRequest(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class RequesterAgencyOrBrand
        {
            public const string Agency = "AGENCY";
            public const string Brand = "BRAND";
            public const string Merchant = "MERCHANT";
        }

        public async Task<CPASCollaborationRequest> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "collaborative_ads_collaboration_requests";
            return await ((Business)APINode.FromId(parentId, typeof(Business), this.Context)).CreateCollaborativeAdsCollaborationRequestAsync(fields, parameters);
        }

    }
}
