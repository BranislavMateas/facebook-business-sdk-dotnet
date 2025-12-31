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
    public class PartnerStudy : APINode
    {
        [JsonProperty("additional_info")]
        public string? AdditionalInfo { get; set; }

        [JsonProperty("brand")]
        public string? Brand { get; set; }

        [JsonProperty("client_name")]
        public string? ClientName { get; set; }

        [JsonProperty("emails")]
        public string? Emails { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("input_ids")]
        public List<string>? InputIds { get; set; }

        [JsonProperty("is_export")]
        public bool? IsExport { get; set; }

        [JsonProperty("lift_study")]
        public AdStudy? LiftStudy { get; set; }

        [JsonProperty("location")]
        public string? Location { get; set; }

        [JsonProperty("match_file_ds")]
        public string? MatchFileDs { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("partner_defined_id")]
        public string? PartnerDefinedId { get; set; }

        [JsonProperty("partner_household_graph_dataset_id")]
        public string? PartnerHouseholdGraphDatasetId { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("study_end_date")]
        public string? StudyEndDate { get; set; }

        [JsonProperty("study_start_date")]
        public string? StudyStartDate { get; set; }

        [JsonProperty("study_type")]
        public string? StudyType { get; set; }

        [JsonProperty("submit_date")]
        public string? SubmitDate { get; set; }

        public PartnerStudy()
        {
        }

        public PartnerStudy(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
