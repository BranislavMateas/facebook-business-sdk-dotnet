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
    public class AdProposal : APINode
    {
        [JsonProperty("ad_proposal_type_name")]
        public string? AdProposalTypeName { get; set; }

        [JsonProperty("adaccount")]
        public AdAccount? Adaccount { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("creator")]
        public User? Creator { get; set; }

        [JsonProperty("delivery_interface")]
        public string? DeliveryInterface { get; set; }

        [JsonProperty("expiration_time")]
        public string? ExpirationTime { get; set; }

        [JsonProperty("has_conflict")]
        public bool? HasConflict { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("kpi_metric")]
        public string? KpiMetric { get; set; }

        [JsonProperty("message")]
        public string? Message { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("proposal_dts_template")]
        public string? ProposalDtsTemplate { get; set; }

        [JsonProperty("proposal_template_name")]
        public string? ProposalTemplateName { get; set; }

        [JsonProperty("recommendation")]
        public string? Recommendation { get; set; }

        [JsonProperty("review_time")]
        public string? ReviewTime { get; set; }

        [JsonProperty("reviewed_by")]
        public User? ReviewedBy { get; set; }

        [JsonProperty("send_time")]
        public string? SendTime { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("use_testing")]
        public bool? UseTesting { get; set; }

        public AdProposal()
        {
        }

        public AdProposal(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
