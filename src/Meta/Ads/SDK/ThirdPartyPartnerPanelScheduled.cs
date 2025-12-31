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
    public class ThirdPartyPartnerPanelScheduled : APINode
    {
        [JsonProperty("adentities_ids")]
        public List<string>? AdentitiesIds { get; set; }

        [JsonProperty("cadence")]
        public string? Cadence { get; set; }

        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("modified_time")]
        public string? ModifiedTime { get; set; }

        [JsonProperty("owner_instance_id")]
        public string? OwnerInstanceId { get; set; }

        [JsonProperty("owner_panel_id")]
        public string? OwnerPanelId { get; set; }

        [JsonProperty("owner_panel_name")]
        public string? OwnerPanelName { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        [JsonProperty("status")]
        public Status? Status { get; set; }

        [JsonProperty("study_type")]
        public StudyType? StudyType { get; set; }

        public ThirdPartyPartnerPanelScheduled()
        {
        }

        public ThirdPartyPartnerPanelScheduled(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Status
        {
            public const string Cancelled = "CANCELLED";
            public const string Created = "CREATED";
            public const string Finished = "FINISHED";
            public const string Ongoing = "ONGOING";
        }

        public class StudyType
        {
            public const string BrandLift = "BRAND_LIFT";
            public const string PanelSalesAttribution = "PANEL_SALES_ATTRIBUTION";
            public const string Reach = "REACH";
        }

    }
}
