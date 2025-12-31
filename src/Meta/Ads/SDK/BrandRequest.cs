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
    public class BrandRequest : APINode
    {
        [JsonProperty("ad_countries")]
        public List<string>? AdCountries { get; set; }

        [JsonProperty("additional_contacts")]
        public List<string>? AdditionalContacts { get; set; }

        [JsonProperty("approval_level")]
        public long? ApprovalLevel { get; set; }

        [JsonProperty("cells")]
        public List<Object>? Cells { get; set; }

        [JsonProperty("countries")]
        public List<string>? Countries { get; set; }

        [JsonProperty("deny_reason")]
        public string? DenyReason { get; set; }

        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("estimated_reach")]
        public long? EstimatedReach { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_multicell")]
        public bool? IsMulticell { get; set; }

        [JsonProperty("locale")]
        public string? Locale { get; set; }

        [JsonProperty("max_age")]
        public long? MaxAge { get; set; }

        [JsonProperty("min_age")]
        public long? MinAge { get; set; }

        [JsonProperty("questions")]
        public List<Object>? Questions { get; set; }

        [JsonProperty("region")]
        public string? Region { get; set; }

        [JsonProperty("request_status")]
        public string? RequestStatus { get; set; }

        [JsonProperty("review_date")]
        public string? ReviewDate { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("submit_date")]
        public string? SubmitDate { get; set; }

        [JsonProperty("total_budget")]
        public long? TotalBudget { get; set; }

        public BrandRequest()
        {
        }

        public BrandRequest(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
