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
    public class CustomAudience : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("approximate_count_lower_bound")]
        public long? ApproximateCountLowerBound { get; set; }

        [JsonProperty("approximate_count_upper_bound")]
        public long? ApproximateCountUpperBound { get; set; }

        [JsonProperty("customer_file_source")]
        public string? CustomerFileSource { get; set; }

        [JsonProperty("data_source")]
        public CustomAudienceDataSource? DataSource { get; set; }

        [JsonProperty("data_source_types")]
        public string? DataSourceTypes { get; set; }

        [JsonProperty("datafile_custom_audience_uploading_status")]
        public string? DatafileCustomAudienceUploadingStatus { get; set; }

        [JsonProperty("delete_time")]
        public long? DeleteTime { get; set; }

        [JsonProperty("delivery_status")]
        public CustomAudienceStatus? DeliveryStatus { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("excluded_custom_audiences")]
        public List<CustomAudience>? ExcludedCustomAudiences { get; set; }

        [JsonProperty("external_event_source")]
        public AdsPixel? ExternalEventSource { get; set; }

        [JsonProperty("fields_violating_integrity_policy")]
        public List<string>? FieldsViolatingIntegrityPolicy { get; set; }

        [JsonProperty("household_audience")]
        public long? HouseholdAudience { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("included_custom_audiences")]
        public List<CustomAudience>? IncludedCustomAudiences { get; set; }

        [JsonProperty("is_eligible_for_sac_campaigns")]
        public bool? IsEligibleForSacCampaigns { get; set; }

        [JsonProperty("is_household")]
        public bool? IsHousehold { get; set; }

        [JsonProperty("is_snapshot")]
        public bool? IsSnapshot { get; set; }

        [JsonProperty("is_value_based")]
        public bool? IsValueBased { get; set; }

        [JsonProperty("lookalike_audience_ids")]
        public List<string>? LookalikeAudienceIds { get; set; }

        [JsonProperty("lookalike_spec")]
        public LookalikeSpec? LookalikeSpec { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("operation_status")]
        public CustomAudienceStatus? OperationStatus { get; set; }

        [JsonProperty("opt_out_link")]
        public string? OptOutLink { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("page_deletion_marked_delete_time")]
        public long? PageDeletionMarkedDeleteTime { get; set; }

        [JsonProperty("permission_for_actions")]
        public AudiencePermissionForActions? PermissionForActions { get; set; }

        [JsonProperty("pixel_id")]
        public string? PixelId { get; set; }

        [JsonProperty("regulated_audience_spec")]
        public LookalikeSpec? RegulatedAudienceSpec { get; set; }

        [JsonProperty("retention_days")]
        public long? RetentionDays { get; set; }

        [JsonProperty("rev_share_policy_id")]
        public long? RevSharePolicyId { get; set; }

        [JsonProperty("rule")]
        public string? Rule { get; set; }

        [JsonProperty("rule_aggregation")]
        public string? RuleAggregation { get; set; }

        [JsonProperty("rule_v2")]
        public string? RuleV2 { get; set; }

        [JsonProperty("seed_audience")]
        public long? SeedAudience { get; set; }

        [JsonProperty("sharing_status")]
        public CustomAudienceSharingStatus? SharingStatus { get; set; }

        [JsonProperty("subtype")]
        public string? Subtype { get; set; }

        [JsonProperty("time_content_updated")]
        public long? TimeContentUpdated { get; set; }

        [JsonProperty("time_created")]
        public long? TimeCreated { get; set; }

        [JsonProperty("time_updated")]
        public long? TimeUpdated { get; set; }

        public CustomAudience()
        {
        }

        public CustomAudience(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class ClaimObjective
        {
            public const string AutomotiveModel = "AUTOMOTIVE_MODEL";
            public const string CollaborativeAds = "COLLABORATIVE_ADS";
            public const string HomeListing = "HOME_LISTING";
            public const string MediaTitle = "MEDIA_TITLE";
            public const string Product = "PRODUCT";
            public const string Travel = "TRAVEL";
            public const string Vehicle = "VEHICLE";
            public const string VehicleOffer = "VEHICLE_OFFER";
        }

        public class ContentType
        {
            public const string AutomotiveModel = "AUTOMOTIVE_MODEL";
            public const string Destination = "DESTINATION";
            public const string Flight = "FLIGHT";
            public const string Generic = "GENERIC";
            public const string HomeListing = "HOME_LISTING";
            public const string Hotel = "HOTEL";
            public const string LocalServiceBusiness = "LOCAL_SERVICE_BUSINESS";
            public const string MediaTitle = "MEDIA_TITLE";
            public const string OfflineProduct = "OFFLINE_PRODUCT";
            public const string Product = "PRODUCT";
            public const string Vehicle = "VEHICLE";
            public const string VehicleOffer = "VEHICLE_OFFER";
        }

        public class CustomerFileSource
        {
            public const string BothUserAndPartnerProvided = "BOTH_USER_AND_PARTNER_PROVIDED";
            public const string PartnerProvidedOnly = "PARTNER_PROVIDED_ONLY";
            public const string UserProvidedOnly = "USER_PROVIDED_ONLY";
        }

        public class SubscriptionInfo
        {
            public const string Messenger = "MESSENGER";
            public const string Whatsapp = "WHATSAPP";
        }

        public class Subtype
        {
            public const string App = "APP";
            public const string BagOfAccounts = "BAG_OF_ACCOUNTS";
            public const string Bidding = "BIDDING";
            public const string Claim = "CLAIM";
            public const string Custom = "CUSTOM";
            public const string Engagement = "ENGAGEMENT";
            public const string Exclusion = "EXCLUSION";
            public const string Fox = "FOX";
            public const string Lookalike = "LOOKALIKE";
            public const string Managed = "MANAGED";
            public const string Measurement = "MEASUREMENT";
            public const string MessengerSubscriberList = "MESSENGER_SUBSCRIBER_LIST";
            public const string OfflineConversion = "OFFLINE_CONVERSION";
            public const string Partner = "PARTNER";
            public const string Primary = "PRIMARY";
            public const string RegulatedCategoriesAudience = "REGULATED_CATEGORIES_AUDIENCE";
            public const string StudyRuleAudience = "STUDY_RULE_AUDIENCE";
            public const string Video = "VIDEO";
            public const string Website = "WEBSITE";
        }

        public class UseForProducts
        {
            public const string Ads = "ADS";
            public const string MarketingMessages = "MARKETING_MESSAGES";
        }

        public class ActionSource
        {
            public const string PhysicalStore = "PHYSICAL_STORE";
            public const string Website = "WEBSITE";
        }

        public async Task<CustomAudience> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "customaudiences";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateCustomAudienceAsync(fields, parameters);
        }

        public async Task<CustomAudience> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<CustomAudience> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<CustomAudience>();
        }

    }
}
