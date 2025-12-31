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
    public class AdsDataset : APINode
    {
        [JsonProperty("can_proxy")]
        public bool? CanProxy { get; set; }

        [JsonProperty("collection_rate")]
        public double? CollectionRate { get; set; }

        [JsonProperty("config")]
        public string? Config { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("creator")]
        public User? Creator { get; set; }

        [JsonProperty("dataset_id")]
        public string? DatasetId { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("duplicate_entries")]
        public long? DuplicateEntries { get; set; }

        [JsonProperty("enable_auto_assign_to_accounts")]
        public bool? EnableAutoAssignToAccounts { get; set; }

        [JsonProperty("enable_automatic_events")]
        public bool? EnableAutomaticEvents { get; set; }

        [JsonProperty("enable_automatic_matching")]
        public bool? EnableAutomaticMatching { get; set; }

        [JsonProperty("enable_real_time_event_log")]
        public bool? EnableRealTimeEventLog { get; set; }

        [JsonProperty("event_stats")]
        public string? EventStats { get; set; }

        [JsonProperty("event_time_max")]
        public long? EventTimeMax { get; set; }

        [JsonProperty("event_time_min")]
        public long? EventTimeMin { get; set; }

        [JsonProperty("first_party_cookie_status")]
        public string? FirstPartyCookieStatus { get; set; }

        [JsonProperty("has_bapi_domains")]
        public bool? HasBapiDomains { get; set; }

        [JsonProperty("has_catalog_microdata_activity")]
        public bool? HasCatalogMicrodataActivity { get; set; }

        [JsonProperty("has_ofa_redacted_keys")]
        public bool? HasOfaRedactedKeys { get; set; }

        [JsonProperty("has_sent_pii")]
        public bool? HasSentPii { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_consolidated_container")]
        public bool? IsConsolidatedContainer { get; set; }

        [JsonProperty("is_created_by_business")]
        public bool? IsCreatedByBusiness { get; set; }

        [JsonProperty("is_crm")]
        public bool? IsCrm { get; set; }

        [JsonProperty("is_eligible_for_sharing_to_ad_account")]
        public bool? IsEligibleForSharingToAdAccount { get; set; }

        [JsonProperty("is_eligible_for_sharing_to_business")]
        public bool? IsEligibleForSharingToBusiness { get; set; }

        [JsonProperty("is_eligible_for_value_optimization")]
        public bool? IsEligibleForValueOptimization { get; set; }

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

        [JsonProperty("last_upload_time")]
        public long? LastUploadTime { get; set; }

        [JsonProperty("late_upload_reminder_eligibility")]
        public bool? LateUploadReminderEligibility { get; set; }

        [JsonProperty("match_rate_approx")]
        public long? MatchRateApprox { get; set; }

        [JsonProperty("matched_entries")]
        public long? MatchedEntries { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("no_ads_tracked_for_weekly_uploaded_events_reminder_eligibility")]
        public bool? NoAdsTrackedForWeeklyUploadedEventsReminderEligibility { get; set; }

        [JsonProperty("num_active_ad_set_tracked")]
        public long? NumActiveAdSetTracked { get; set; }

        [JsonProperty("num_recent_offline_conversions_uploaded")]
        public long? NumRecentOfflineConversionsUploaded { get; set; }

        [JsonProperty("num_uploads")]
        public long? NumUploads { get; set; }

        [JsonProperty("owner_ad_account")]
        public AdAccount? OwnerAdAccount { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("percentage_of_late_uploads_in_external_suboptimal_window")]
        public long? PercentageOfLateUploadsInExternalSuboptimalWindow { get; set; }

        [JsonProperty("permissions")]
        public OfflineConversionDataSetPermissions? Permissions { get; set; }

        [JsonProperty("server_last_fired_time")]
        public string? ServerLastFiredTime { get; set; }

        [JsonProperty("show_automatic_events")]
        public bool? ShowAutomaticEvents { get; set; }

        [JsonProperty("upload_rate")]
        public double? UploadRate { get; set; }

        [JsonProperty("upload_reminder_eligibility")]
        public bool? UploadReminderEligibility { get; set; }

        [JsonProperty("usage")]
        public OfflineConversionDataSetUsage? Usage { get; set; }

        [JsonProperty("valid_entries")]
        public long? ValidEntries { get; set; }

        public AdsDataset()
        {
        }

        public class SortBy
        {
            public const string LastFiredTime = "LAST_FIRED_TIME";
            public const string Name = "NAME";
        }

    }
}
