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
    public class Targeting : APINode
    {
        [JsonProperty("adgroup_id")]
        public string? AdgroupId { get; set; }

        [JsonProperty("age_max")]
        public long? AgeMax { get; set; }

        [JsonProperty("age_min")]
        public long? AgeMin { get; set; }

        [JsonProperty("age_range")]
        public List<long>? AgeRange { get; set; }

        [JsonProperty("alternate_auto_targeting_option")]
        public string? AlternateAutoTargetingOption { get; set; }

        [JsonProperty("app_install_state")]
        public string? AppInstallState { get; set; }

        [JsonProperty("audience_network_positions")]
        public List<string>? AudienceNetworkPositions { get; set; }

        [JsonProperty("behaviors")]
        public List<IDName>? Behaviors { get; set; }

        [JsonProperty("brand_safety_content_filter_levels")]
        public List<string>? BrandSafetyContentFilterLevels { get; set; }

        [JsonProperty("catalog_based_targeting")]
        public CatalogBasedTargeting? CatalogBasedTargeting { get; set; }

        [JsonProperty("cities")]
        public List<IDName>? Cities { get; set; }

        [JsonProperty("college_years")]
        public List<long>? CollegeYears { get; set; }

        [JsonProperty("connections")]
        public List<ConnectionsTargeting>? Connections { get; set; }

        [JsonProperty("contextual_targeting_categories")]
        public List<IDName>? ContextualTargetingCategories { get; set; }

        [JsonProperty("countries")]
        public List<string>? Countries { get; set; }

        [JsonProperty("country")]
        public List<string>? Country { get; set; }

        [JsonProperty("country_groups")]
        public List<string>? CountryGroups { get; set; }

        [JsonProperty("custom_audiences")]
        public List<RawCustomAudience>? CustomAudiences { get; set; }

        [JsonProperty("device_platforms")]
        public List<DevicePlatforms>? DevicePlatforms { get; set; }

        [JsonProperty("direct_install_devices")]
        public bool? DirectInstallDevices { get; set; }

        [JsonProperty("dynamic_audience_ids")]
        public List<string>? DynamicAudienceIds { get; set; }

        [JsonProperty("education_majors")]
        public List<IDName>? EducationMajors { get; set; }

        [JsonProperty("education_schools")]
        public List<IDName>? EducationSchools { get; set; }

        [JsonProperty("education_statuses")]
        public List<long>? EducationStatuses { get; set; }

        [JsonProperty("effective_audience_network_positions")]
        public List<string>? EffectiveAudienceNetworkPositions { get; set; }

        [JsonProperty("effective_device_platforms")]
        public List<EffectiveDevicePlatforms>? EffectiveDevicePlatforms { get; set; }

        [JsonProperty("effective_facebook_positions")]
        public List<string>? EffectiveFacebookPositions { get; set; }

        [JsonProperty("effective_instagram_positions")]
        public List<string>? EffectiveInstagramPositions { get; set; }

        [JsonProperty("effective_messenger_positions")]
        public List<string>? EffectiveMessengerPositions { get; set; }

        [JsonProperty("effective_publisher_platforms")]
        public List<string>? EffectivePublisherPlatforms { get; set; }

        [JsonProperty("effective_threads_positions")]
        public List<string>? EffectiveThreadsPositions { get; set; }

        [JsonProperty("engagement_specs")]
        public List<TargetingDynamicRule>? EngagementSpecs { get; set; }

        [JsonProperty("ethnic_affinity")]
        public List<IDName>? EthnicAffinity { get; set; }

        [JsonProperty("exclude_reached_since")]
        public List<string>? ExcludeReachedSince { get; set; }

        [JsonProperty("excluded_brand_safety_content_types")]
        public List<string>? ExcludedBrandSafetyContentTypes { get; set; }

        [JsonProperty("excluded_connections")]
        public List<ConnectionsTargeting>? ExcludedConnections { get; set; }

        [JsonProperty("excluded_custom_audiences")]
        public List<RawCustomAudience>? ExcludedCustomAudiences { get; set; }

        [JsonProperty("excluded_dynamic_audience_ids")]
        public List<string>? ExcludedDynamicAudienceIds { get; set; }

        [JsonProperty("excluded_engagement_specs")]
        public List<TargetingDynamicRule>? ExcludedEngagementSpecs { get; set; }

        [JsonProperty("excluded_geo_locations")]
        public TargetingGeoLocation? ExcludedGeoLocations { get; set; }

        [JsonProperty("excluded_mobile_device_model")]
        public List<string>? ExcludedMobileDeviceModel { get; set; }

        [JsonProperty("excluded_product_audience_specs")]
        public List<TargetingProductAudienceSpec>? ExcludedProductAudienceSpecs { get; set; }

        [JsonProperty("excluded_publisher_categories")]
        public List<string>? ExcludedPublisherCategories { get; set; }

        [JsonProperty("excluded_publisher_list_ids")]
        public List<string>? ExcludedPublisherListIds { get; set; }

        [JsonProperty("excluded_user_device")]
        public List<string>? ExcludedUserDevice { get; set; }

        [JsonProperty("exclusions")]
        public FlexibleTargeting? Exclusions { get; set; }

        [JsonProperty("facebook_positions")]
        public List<string>? FacebookPositions { get; set; }

        [JsonProperty("family_statuses")]
        public List<IDName>? FamilyStatuses { get; set; }

        [JsonProperty("fb_deal_id")]
        public string? FbDealId { get; set; }

        [JsonProperty("flexible_spec")]
        public List<FlexibleTargeting>? FlexibleSpec { get; set; }

        [JsonProperty("friends_of_connections")]
        public List<ConnectionsTargeting>? FriendsOfConnections { get; set; }

        [JsonProperty("genders")]
        public List<long>? Genders { get; set; }

        [JsonProperty("generation")]
        public List<IDName>? Generation { get; set; }

        [JsonProperty("geo_locations")]
        public TargetingGeoLocation? GeoLocations { get; set; }

        [JsonProperty("home_ownership")]
        public List<IDName>? HomeOwnership { get; set; }

        [JsonProperty("home_type")]
        public List<IDName>? HomeType { get; set; }

        [JsonProperty("home_value")]
        public List<IDName>? HomeValue { get; set; }

        [JsonProperty("household_composition")]
        public List<IDName>? HouseholdComposition { get; set; }

        [JsonProperty("income")]
        public List<IDName>? Income { get; set; }

        [JsonProperty("industries")]
        public List<IDName>? Industries { get; set; }

        [JsonProperty("instagram_positions")]
        public List<string>? InstagramPositions { get; set; }

        [JsonProperty("instream_video_skippable_excluded")]
        public bool? InstreamVideoSkippableExcluded { get; set; }

        [JsonProperty("interested_in")]
        public List<long>? InterestedIn { get; set; }

        [JsonProperty("interests")]
        public List<IDName>? Interests { get; set; }

        [JsonProperty("is_whatsapp_destination_ad")]
        public bool? IsWhatsappDestinationAd { get; set; }

        [JsonProperty("keywords")]
        public List<string>? Keywords { get; set; }

        [JsonProperty("life_events")]
        public List<IDName>? LifeEvents { get; set; }

        [JsonProperty("locales")]
        public List<long>? Locales { get; set; }

        [JsonProperty("messenger_positions")]
        public List<string>? MessengerPositions { get; set; }

        [JsonProperty("moms")]
        public List<IDName>? Moms { get; set; }

        [JsonProperty("net_worth")]
        public List<IDName>? NetWorth { get; set; }

        [JsonProperty("office_type")]
        public List<IDName>? OfficeType { get; set; }

        [JsonProperty("place_page_set_ids")]
        public List<string>? PlacePageSetIds { get; set; }

        [JsonProperty("political_views")]
        public List<long>? PoliticalViews { get; set; }

        [JsonProperty("politics")]
        public List<IDName>? Politics { get; set; }

        [JsonProperty("product_audience_specs")]
        public List<TargetingProductAudienceSpec>? ProductAudienceSpecs { get; set; }

        [JsonProperty("prospecting_audience")]
        public TargetingProspectingAudience? ProspectingAudience { get; set; }

        [JsonProperty("publisher_platforms")]
        public List<string>? PublisherPlatforms { get; set; }

        [JsonProperty("radius")]
        public string? Radius { get; set; }

        [JsonProperty("regions")]
        public List<IDName>? Regions { get; set; }

        [JsonProperty("relationship_statuses")]
        public List<long>? RelationshipStatuses { get; set; }

        [JsonProperty("site_category")]
        public List<string>? SiteCategory { get; set; }

        [JsonProperty("targeting_automation")]
        public TargetingAutomation? TargetingAutomation { get; set; }

        [JsonProperty("targeting_optimization")]
        public string? TargetingOptimization { get; set; }

        [JsonProperty("targeting_relaxation_types")]
        public TargetingRelaxation? TargetingRelaxationTypes { get; set; }

        [JsonProperty("threads_positions")]
        public List<string>? ThreadsPositions { get; set; }

        [JsonProperty("user_adclusters")]
        public List<IDName>? UserAdclusters { get; set; }

        [JsonProperty("user_device")]
        public List<string>? UserDevice { get; set; }

        [JsonProperty("user_event")]
        public List<long>? UserEvent { get; set; }

        [JsonProperty("user_os")]
        public List<string>? UserOs { get; set; }

        [JsonProperty("wireless_carrier")]
        public List<string>? WirelessCarrier { get; set; }

        [JsonProperty("work_employers")]
        public List<IDName>? WorkEmployers { get; set; }

        [JsonProperty("work_positions")]
        public List<IDName>? WorkPositions { get; set; }

        [JsonProperty("zips")]
        public List<string>? Zips { get; set; }

        public Targeting()
        {
        }

        public class DevicePlatforms
        {
            public const string Desktop = "desktop";
            public const string Mobile = "mobile";
        }

        public class EffectiveDevicePlatforms
        {
            public const string Desktop = "desktop";
            public const string Mobile = "mobile";
        }

    }
}
