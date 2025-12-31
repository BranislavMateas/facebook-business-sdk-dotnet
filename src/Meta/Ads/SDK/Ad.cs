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
    public class Ad : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("ad_active_time")]
        public string? AdActiveTime { get; set; }

        [JsonProperty("ad_review_feedback")]
        public AdgroupReviewFeedback? AdReviewFeedback { get; set; }

        [JsonProperty("ad_schedule_end_time")]
        public string? AdScheduleEndTime { get; set; }

        [JsonProperty("ad_schedule_start_time")]
        public string? AdScheduleStartTime { get; set; }

        [JsonProperty("adlabels")]
        public List<AdLabel>? Adlabels { get; set; }

        [JsonProperty("adset")]
        public AdSet? Adset { get; set; }

        [JsonProperty("adset_id")]
        public string? AdsetId { get; set; }

        [JsonProperty("bid_amount")]
        public long? BidAmount { get; set; }

        [JsonProperty("bid_info")]
        public Dictionary<string, long>? BidInfo { get; set; }

        [JsonProperty("bid_type")]
        public BidType? BidType { get; set; }

        [JsonProperty("campaign")]
        public Campaign? Campaign { get; set; }

        [JsonProperty("campaign_id")]
        public string? CampaignId { get; set; }

        [JsonProperty("configured_status")]
        public ConfiguredStatus? ConfiguredStatus { get; set; }

        [JsonProperty("conversion_domain")]
        public string? ConversionDomain { get; set; }

        [JsonProperty("conversion_specs")]
        public List<ConversionActionQuery>? ConversionSpecs { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("creative")]
        public AdCreative? Creative { get; set; }

        [JsonProperty("creative_asset_groups_spec")]
        public AdCreativeAssetGroupsSpec? CreativeAssetGroupsSpec { get; set; }

        [JsonProperty("demolink_hash")]
        public string? DemolinkHash { get; set; }

        [JsonProperty("display_sequence")]
        public long? DisplaySequence { get; set; }

        [JsonProperty("effective_status")]
        public EffectiveStatus? EffectiveStatus { get; set; }

        [JsonProperty("engagement_audience")]
        public bool? EngagementAudience { get; set; }

        [JsonProperty("failed_delivery_checks")]
        public List<DeliveryCheck>? FailedDeliveryChecks { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("issues_info")]
        public List<AdgroupIssuesInfo>? IssuesInfo { get; set; }

        [JsonProperty("last_updated_by_app_id")]
        public string? LastUpdatedByAppId { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("placement")]
        public Placement? Placement { get; set; }

        [JsonProperty("preview_shareable_link")]
        public string? PreviewShareableLink { get; set; }

        [JsonProperty("priority")]
        public long? Priority { get; set; }

        [JsonProperty("recommendations")]
        public List<AdRecommendation>? Recommendations { get; set; }

        [JsonProperty("source_ad")]
        public Ad? SourceAd { get; set; }

        [JsonProperty("source_ad_id")]
        public string? SourceAdId { get; set; }

        [JsonProperty("status")]
        public Status? Status { get; set; }

        [JsonProperty("targeting")]
        public Targeting? Targeting { get; set; }

        [JsonProperty("tracking_and_conversion_with_defaults")]
        public TrackingAndConversionWithDefaults? TrackingAndConversionWithDefaults { get; set; }

        [JsonProperty("tracking_specs")]
        public List<ConversionActionQuery>? TrackingSpecs { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonIgnore]
        public string? Filename { get; set; }

        public Ad()
        {
        }

        public Ad(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class BidType
        {
            public const string AbsoluteOcpm = "ABSOLUTE_OCPM";
            public const string Cpa = "CPA";
            public const string Cpc = "CPC";
            public const string Cpm = "CPM";
            public const string MultiPremium = "MULTI_PREMIUM";
        }

        public class ConfiguredStatus
        {
            public const string Active = "ACTIVE";
            public const string Archived = "ARCHIVED";
            public const string Deleted = "DELETED";
            public const string Paused = "PAUSED";
        }

        public class EffectiveStatus
        {
            public const string Active = "ACTIVE";
            public const string AdsetPaused = "ADSET_PAUSED";
            public const string Archived = "ARCHIVED";
            public const string CampaignPaused = "CAMPAIGN_PAUSED";
            public const string Deleted = "DELETED";
            public const string Disapproved = "DISAPPROVED";
            public const string InProcess = "IN_PROCESS";
            public const string Paused = "PAUSED";
            public const string PendingBillingInfo = "PENDING_BILLING_INFO";
            public const string PendingReview = "PENDING_REVIEW";
            public const string Preapproved = "PREAPPROVED";
            public const string WithIssues = "WITH_ISSUES";
        }

        public class Status
        {
            public const string Active = "ACTIVE";
            public const string Archived = "ARCHIVED";
            public const string Deleted = "DELETED";
            public const string Paused = "PAUSED";
        }

        public class DatePreset
        {
            public const string DataMaximum = "data_maximum";
            public const string Last14d = "last_14d";
            public const string Last28d = "last_28d";
            public const string Last30d = "last_30d";
            public const string Last3d = "last_3d";
            public const string Last7d = "last_7d";
            public const string Last90d = "last_90d";
            public const string LastMonth = "last_month";
            public const string LastQuarter = "last_quarter";
            public const string LastWeekMonSun = "last_week_mon_sun";
            public const string LastWeekSunSat = "last_week_sun_sat";
            public const string LastYear = "last_year";
            public const string Maximum = "maximum";
            public const string ThisMonth = "this_month";
            public const string ThisQuarter = "this_quarter";
            public const string ThisWeekMonToday = "this_week_mon_today";
            public const string ThisWeekSunToday = "this_week_sun_today";
            public const string ThisYear = "this_year";
            public const string Today = "today";
            public const string Yesterday = "yesterday";
        }

        public class ExecutionOptions
        {
            public const string IncludeRecommendations = "include_recommendations";
            public const string SynchronousAdReview = "synchronous_ad_review";
            public const string ValidateOnly = "validate_only";
        }

        public class Operator
        {
            public const string All = "ALL";
            public const string Any = "ANY";
        }

        public class StatusOption
        {
            public const string Active = "ACTIVE";
            public const string InheritedFromSource = "INHERITED_FROM_SOURCE";
            public const string Paused = "PAUSED";
        }

        public async Task<Ad> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "ads";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateAdAsync(fields, parameters);
        }

        public async Task<Ad> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<Ad> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<Ad>();
        }

    }
}
