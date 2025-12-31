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
    public class Lead : APINode
    {
        [JsonProperty("ad_id")]
        public string? AdId { get; set; }

        [JsonProperty("ad_name")]
        public string? AdName { get; set; }

        [JsonProperty("adset_id")]
        public string? AdsetId { get; set; }

        [JsonProperty("adset_name")]
        public string? AdsetName { get; set; }

        [JsonProperty("campaign_id")]
        public string? CampaignId { get; set; }

        [JsonProperty("campaign_name")]
        public string? CampaignName { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("custom_disclaimer_responses")]
        public List<UserLeadGenDisclaimerResponse>? CustomDisclaimerResponses { get; set; }

        [JsonProperty("field_data")]
        public List<UserLeadGenFieldData>? FieldData { get; set; }

        [JsonProperty("form_id")]
        public string? FormId { get; set; }

        [JsonProperty("home_listing")]
        public HomeListing? HomeListing { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_organic")]
        public bool? IsOrganic { get; set; }

        [JsonProperty("partner_name")]
        public string? PartnerName { get; set; }

        [JsonProperty("platform")]
        public string? Platform { get; set; }

        [JsonProperty("post")]
        public Link? Post { get; set; }

        [JsonProperty("post_submission_check_result")]
        public LeadGenPostSubmissionCheckResult? PostSubmissionCheckResult { get; set; }

        [JsonProperty("retailer_item_id")]
        public string? RetailerItemId { get; set; }

        [JsonProperty("vehicle")]
        public Vehicle? Vehicle { get; set; }

        public Lead()
        {
        }

        public Lead(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public async Task<Lead> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<Lead> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<Lead>();
        }

    }
}
