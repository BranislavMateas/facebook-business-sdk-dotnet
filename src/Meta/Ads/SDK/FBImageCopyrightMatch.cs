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
    public class FBImageCopyrightMatch : APINode
    {
        [JsonProperty("added_to_dashboard_time")]
        public string? AddedToDashboardTime { get; set; }

        [JsonProperty("applied_actions")]
        public List<Dictionary<string, Object>>? AppliedActions { get; set; }

        [JsonProperty("audit_log")]
        public List<Object>? AuditLog { get; set; }

        [JsonProperty("available_ui_actions")]
        public List<string>? AvailableUiActions { get; set; }

        [JsonProperty("expiration_days")]
        public long? ExpirationDays { get; set; }

        [JsonProperty("generic_match_data")]
        public List<Object>? GenericMatchData { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_business_page_match")]
        public bool? IsBusinessPageMatch { get; set; }

        [JsonProperty("last_modified_time")]
        public string? LastModifiedTime { get; set; }

        [JsonProperty("match_data")]
        public List<Object>? MatchData { get; set; }

        [JsonProperty("match_status")]
        public string? MatchStatus { get; set; }

        [JsonProperty("ownership_countries")]
        public VideoCopyrightGeoGate? OwnershipCountries { get; set; }

        [JsonProperty("reference_owner")]
        public Profile? ReferenceOwner { get; set; }

        [JsonProperty("time_to_appeal")]
        public long? TimeToAppeal { get; set; }

        public FBImageCopyrightMatch()
        {
        }

        public FBImageCopyrightMatch(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
