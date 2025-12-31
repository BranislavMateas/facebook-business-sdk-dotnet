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
    public class ThirdPartyPartnerLiftRequest : APINode
    {
        [JsonProperty("ad_entities")]
        public List<string>? AdEntities { get; set; }

        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("holdout_size")]
        public double? HoldoutSize { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("legacy_ads_data_partner_id")]
        public string? LegacyAdsDataPartnerId { get; set; }

        [JsonProperty("legacy_ads_data_partner_name")]
        public string? LegacyAdsDataPartnerName { get; set; }

        [JsonProperty("modified_time")]
        public string? ModifiedTime { get; set; }

        [JsonProperty("owner_instance_id")]
        public string? OwnerInstanceId { get; set; }

        [JsonProperty("partner_household_graph_dataset_id")]
        public string? PartnerHouseholdGraphDatasetId { get; set; }

        [JsonProperty("region")]
        public string? Region { get; set; }

        [JsonProperty("status")]
        public Status? Status { get; set; }

        [JsonProperty("study_cells")]
        public List<string>? StudyCells { get; set; }

        [JsonProperty("study_end_time")]
        public string? StudyEndTime { get; set; }

        [JsonProperty("study_start_time")]
        public string? StudyStartTime { get; set; }

        public ThirdPartyPartnerLiftRequest()
        {
        }

        public ThirdPartyPartnerLiftRequest(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Status
        {
            public const string Created = "CREATED";
            public const string Failure = "FAILURE";
            public const string InProgress = "IN_PROGRESS";
            public const string Scheduled = "SCHEDULED";
            public const string Success = "SUCCESS";
        }

    }
}
