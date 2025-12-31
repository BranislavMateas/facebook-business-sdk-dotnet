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
    public class AdsPixel : APINode
    {
        [JsonProperty("automatic_matching_fields")]
        public List<string>? AutomaticMatchingFields { get; set; }

        [JsonProperty("can_proxy")]
        public bool? CanProxy { get; set; }

        [JsonProperty("code")]
        public string? Code { get; set; }

        [JsonProperty("config")]
        public string? Config { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("creator")]
        public User? Creator { get; set; }

        [JsonProperty("data_use_setting")]
        public string? DataUseSetting { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("duplicate_entries")]
        public long? DuplicateEntries { get; set; }

        [JsonProperty("enable_auto_assign_to_accounts")]
        public bool? EnableAutoAssignToAccounts { get; set; }

        [JsonProperty("enable_automatic_matching")]
        public bool? EnableAutomaticMatching { get; set; }

        [JsonProperty("event_stats")]
        public string? EventStats { get; set; }

        [JsonProperty("event_time_max")]
        public long? EventTimeMax { get; set; }

        [JsonProperty("event_time_min")]
        public long? EventTimeMin { get; set; }

        [JsonProperty("first_party_cookie_status")]
        public string? FirstPartyCookieStatus { get; set; }

        [JsonProperty("has_1p_pixel_event")]
        public bool? Has1pPixelEvent { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_consolidated_container")]
        public bool? IsConsolidatedContainer { get; set; }

        [JsonProperty("is_created_by_business")]
        public bool? IsCreatedByBusiness { get; set; }

        [JsonProperty("is_crm")]
        public bool? IsCrm { get; set; }

        [JsonProperty("is_mta_use")]
        public bool? IsMtaUse { get; set; }

        [JsonProperty("is_restricted_use")]
        public bool? IsRestrictedUse { get; set; }

        [JsonProperty("is_unavailable")]
        public bool? IsUnavailable { get; set; }

        [JsonProperty("last_fired_time")]
        public string? LastFiredTime { get; set; }

        [JsonProperty("last_upload_app")]
        public string? LastUploadApp { get; set; }

        [JsonProperty("last_upload_app_changed_time")]
        public long? LastUploadAppChangedTime { get; set; }

        [JsonProperty("match_rate_approx")]
        public long? MatchRateApprox { get; set; }

        [JsonProperty("matched_entries")]
        public long? MatchedEntries { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("owner_ad_account")]
        public AdAccount? OwnerAdAccount { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("usage")]
        public OfflineConversionDataSetUsage? Usage { get; set; }

        [JsonProperty("user_access_expire_time")]
        public string? UserAccessExpireTime { get; set; }

        [JsonProperty("valid_entries")]
        public long? ValidEntries { get; set; }

        public AdsPixel()
        {
        }

        public AdsPixel(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class SortBy
        {
            public const string LastFiredTime = "LAST_FIRED_TIME";
            public const string Name = "NAME";
        }

        public class AutomaticMatchingFields
        {
            public const string Country = "country";
            public const string Ct = "ct";
            public const string Db = "db";
            public const string Em = "em";
            public const string ExternalId = "external_id";
            public const string Fn = "fn";
            public const string Ge = "ge";
            public const string Ln = "ln";
            public const string Ph = "ph";
            public const string St = "st";
            public const string Zp = "zp";
        }

        public class DataUseSetting
        {
            public const string AdvertisingAndAnalytics = "ADVERTISING_AND_ANALYTICS";
            public const string AnalyticsOnly = "ANALYTICS_ONLY";
            public const string Empty = "EMPTY";
        }

        public class FirstPartyCookieStatus
        {
            public const string Empty = "EMPTY";
            public const string FirstPartyCookieDisabled = "FIRST_PARTY_COOKIE_DISABLED";
            public const string FirstPartyCookieEnabled = "FIRST_PARTY_COOKIE_ENABLED";
        }

        public class PermittedTasks
        {
            public const string Advertise = "ADVERTISE";
            public const string Analyze = "ANALYZE";
            public const string Edit = "EDIT";
            public const string Upload = "UPLOAD";
        }

        public class Tasks
        {
            public const string AaAnalyze = "AA_ANALYZE";
            public const string Advertise = "ADVERTISE";
            public const string Analyze = "ANALYZE";
            public const string Edit = "EDIT";
            public const string Upload = "UPLOAD";
        }

        public async Task<AdsPixel> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "adspixels";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateAdsPixelAsync(fields, parameters);
        }

    }
}
