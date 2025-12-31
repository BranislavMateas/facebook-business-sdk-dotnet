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
    public class AdSet : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("adlabels")]
        public List<AdLabel>? Adlabels { get; set; }

        [JsonProperty("adset_schedule")]
        public List<DayPart>? AdsetSchedule { get; set; }

        [JsonProperty("anchor_event_attribution_window_days")]
        public long? AnchorEventAttributionWindowDays { get; set; }

        [JsonProperty("asset_feed_id")]
        public string? AssetFeedId { get; set; }

        [JsonProperty("attribution_spec")]
        public List<AttributionSpec>? AttributionSpec { get; set; }

        [JsonProperty("automatic_manual_state")]
        public string? AutomaticManualState { get; set; }

        [JsonProperty("bid_adjustments")]
        public AdBidAdjustments? BidAdjustments { get; set; }

        [JsonProperty("bid_amount")]
        public long? BidAmount { get; set; }

        [JsonProperty("bid_constraints")]
        public AdCampaignBidConstraint? BidConstraints { get; set; }

        [JsonProperty("bid_info")]
        public Dictionary<string, long>? BidInfo { get; set; }

        [JsonProperty("bid_strategy")]
        public BidStrategy? BidStrategy { get; set; }

        [JsonProperty("billing_event")]
        public BillingEvent? BillingEvent { get; set; }

        [JsonProperty("brand_safety_config")]
        public BrandSafetyCampaignConfig? BrandSafetyConfig { get; set; }

        [JsonProperty("budget_remaining")]
        public string? BudgetRemaining { get; set; }

        [JsonProperty("campaign")]
        public Campaign? Campaign { get; set; }

        [JsonProperty("campaign_active_time")]
        public string? CampaignActiveTime { get; set; }

        [JsonProperty("campaign_attribution")]
        public string? CampaignAttribution { get; set; }

        [JsonProperty("campaign_id")]
        public string? CampaignId { get; set; }

        [JsonProperty("configured_status")]
        public ConfiguredStatus? ConfiguredStatus { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("creative_sequence")]
        public List<string>? CreativeSequence { get; set; }

        [JsonProperty("creative_sequence_repetition_pattern")]
        public string? CreativeSequenceRepetitionPattern { get; set; }

        [JsonProperty("daily_budget")]
        public string? DailyBudget { get; set; }

        [JsonProperty("daily_min_spend_target")]
        public string? DailyMinSpendTarget { get; set; }

        [JsonProperty("daily_spend_cap")]
        public string? DailySpendCap { get; set; }

        [JsonProperty("destination_type")]
        public string? DestinationType { get; set; }

        [JsonProperty("dsa_beneficiary")]
        public string? DsaBeneficiary { get; set; }

        [JsonProperty("dsa_payor")]
        public string? DsaPayor { get; set; }

        [JsonProperty("effective_status")]
        public EffectiveStatus? EffectiveStatus { get; set; }

        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("existing_customer_budget_percentage")]
        public long? ExistingCustomerBudgetPercentage { get; set; }

        [JsonProperty("frequency_control_specs")]
        public List<AdCampaignFrequencyControlSpecs>? FrequencyControlSpecs { get; set; }

        [JsonProperty("full_funnel_exploration_mode")]
        public string? FullFunnelExplorationMode { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("instagram_user_id")]
        public string? InstagramUserId { get; set; }

        [JsonProperty("is_ba_skip_delayed_eligible")]
        public bool? IsBaSkipDelayedEligible { get; set; }

        [JsonProperty("is_budget_schedule_enabled")]
        public bool? IsBudgetScheduleEnabled { get; set; }

        [JsonProperty("is_dynamic_creative")]
        public bool? IsDynamicCreative { get; set; }

        [JsonProperty("is_incremental_attribution_enabled")]
        public bool? IsIncrementalAttributionEnabled { get; set; }

        [JsonProperty("issues_info")]
        public List<AdCampaignIssuesInfo>? IssuesInfo { get; set; }

        [JsonProperty("learning_stage_info")]
        public AdCampaignLearningStageInfo? LearningStageInfo { get; set; }

        [JsonProperty("lifetime_budget")]
        public string? LifetimeBudget { get; set; }

        [JsonProperty("lifetime_imps")]
        public long? LifetimeImps { get; set; }

        [JsonProperty("lifetime_min_spend_target")]
        public string? LifetimeMinSpendTarget { get; set; }

        [JsonProperty("lifetime_spend_cap")]
        public string? LifetimeSpendCap { get; set; }

        [JsonProperty("max_budget_spend_percentage")]
        public string? MaxBudgetSpendPercentage { get; set; }

        [JsonProperty("min_budget_spend_percentage")]
        public string? MinBudgetSpendPercentage { get; set; }

        [JsonProperty("multi_optimization_goal_weight")]
        public string? MultiOptimizationGoalWeight { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("optimization_goal")]
        public OptimizationGoal? OptimizationGoal { get; set; }

        [JsonProperty("optimization_sub_event")]
        public string? OptimizationSubEvent { get; set; }

        [JsonProperty("pacing_type")]
        public List<string>? PacingType { get; set; }

        [JsonProperty("placement_soft_opt_out")]
        public PlacementSoftOptOut? PlacementSoftOptOut { get; set; }

        [JsonProperty("promoted_object")]
        public AdPromotedObject? PromotedObject { get; set; }

        [JsonProperty("recommendations")]
        public List<AdRecommendation>? Recommendations { get; set; }

        [JsonProperty("recurring_budget_semantics")]
        public bool? RecurringBudgetSemantics { get; set; }

        [JsonProperty("regional_regulated_categories")]
        public List<string>? RegionalRegulatedCategories { get; set; }

        [JsonProperty("regional_regulation_identities")]
        public RegionalRegulationIdentities? RegionalRegulationIdentities { get; set; }

        [JsonProperty("review_feedback")]
        public string? ReviewFeedback { get; set; }

        [JsonProperty("rf_prediction_id")]
        public string? RfPredictionId { get; set; }

        [JsonProperty("source_adset")]
        public AdSet? SourceAdset { get; set; }

        [JsonProperty("source_adset_id")]
        public string? SourceAdsetId { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        [JsonProperty("status")]
        public Status? Status { get; set; }

        [JsonProperty("targeting")]
        public Targeting? Targeting { get; set; }

        [JsonProperty("targeting_optimization_types")]
        public List<Dictionary<string, long>>? TargetingOptimizationTypes { get; set; }

        [JsonProperty("time_based_ad_rotation_id_blocks")]
        public List<List<long>>? TimeBasedAdRotationIdBlocks { get; set; }

        [JsonProperty("time_based_ad_rotation_intervals")]
        public List<long>? TimeBasedAdRotationIntervals { get; set; }

        [JsonProperty("trending_topics_spec")]
        public TrendingTopicsSpec? TrendingTopicsSpec { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("use_new_app_click")]
        public bool? UseNewAppClick { get; set; }

        [JsonProperty("value_rule_set_id")]
        public string? ValueRuleSetId { get; set; }

        [JsonProperty("value_rules_applied")]
        public bool? ValueRulesApplied { get; set; }

        public AdSet()
        {
        }

        public AdSet(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class BidStrategy
        {
            public const string CostCap = "COST_CAP";
            public const string LowestCostWithoutCap = "LOWEST_COST_WITHOUT_CAP";
            public const string LowestCostWithBidCap = "LOWEST_COST_WITH_BID_CAP";
            public const string LowestCostWithMinRoas = "LOWEST_COST_WITH_MIN_ROAS";
        }

        public class BillingEvent
        {
            public const string AppInstalls = "APP_INSTALLS";
            public const string Clicks = "CLICKS";
            public const string Impressions = "IMPRESSIONS";
            public const string LinkClicks = "LINK_CLICKS";
            public const string ListingInteraction = "LISTING_INTERACTION";
            public const string None = "NONE";
            public const string OfferClaims = "OFFER_CLAIMS";
            public const string PageLikes = "PAGE_LIKES";
            public const string PostEngagement = "POST_ENGAGEMENT";
            public const string Purchase = "PURCHASE";
            public const string Thruplay = "THRUPLAY";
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
            public const string Archived = "ARCHIVED";
            public const string CampaignPaused = "CAMPAIGN_PAUSED";
            public const string Deleted = "DELETED";
            public const string InProcess = "IN_PROCESS";
            public const string Paused = "PAUSED";
            public const string WithIssues = "WITH_ISSUES";
        }

        public class OptimizationGoal
        {
            public const string AdvertiserSiloedValue = "ADVERTISER_SILOED_VALUE";
            public const string AdRecallLift = "AD_RECALL_LIFT";
            public const string AppInstalls = "APP_INSTALLS";
            public const string AppInstallsAndOffsiteConversions = "APP_INSTALLS_AND_OFFSITE_CONVERSIONS";
            public const string AutomaticObjective = "AUTOMATIC_OBJECTIVE";
            public const string Conversations = "CONVERSATIONS";
            public const string DerivedEvents = "DERIVED_EVENTS";
            public const string EngagedUsers = "ENGAGED_USERS";
            public const string EventResponses = "EVENT_RESPONSES";
            public const string Impressions = "IMPRESSIONS";
            public const string InAppValue = "IN_APP_VALUE";
            public const string LandingPageViews = "LANDING_PAGE_VIEWS";
            public const string LeadGeneration = "LEAD_GENERATION";
            public const string LinkClicks = "LINK_CLICKS";
            public const string MeaningfulCallAttempt = "MEANINGFUL_CALL_ATTEMPT";
            public const string MessagingAppointmentConversion = "MESSAGING_APPOINTMENT_CONVERSION";
            public const string MessagingPurchaseConversion = "MESSAGING_PURCHASE_CONVERSION";
            public const string None = "NONE";
            public const string OffsiteConversions = "OFFSITE_CONVERSIONS";
            public const string PageLikes = "PAGE_LIKES";
            public const string PostEngagement = "POST_ENGAGEMENT";
            public const string ProfileAndPageEngagement = "PROFILE_AND_PAGE_ENGAGEMENT";
            public const string ProfileVisit = "PROFILE_VISIT";
            public const string QualityCall = "QUALITY_CALL";
            public const string QualityLead = "QUALITY_LEAD";
            public const string Reach = "REACH";
            public const string RemindersSet = "REMINDERS_SET";
            public const string Subscribers = "SUBSCRIBERS";
            public const string Thruplay = "THRUPLAY";
            public const string Value = "VALUE";
            public const string VisitInstagramProfile = "VISIT_INSTAGRAM_PROFILE";
        }

        public class Status
        {
            public const string Active = "ACTIVE";
            public const string Archived = "ARCHIVED";
            public const string Deleted = "DELETED";
            public const string Paused = "PAUSED";
        }

        public class AutomaticManualState
        {
            public const string Automatic = "AUTOMATIC";
            public const string Manual = "MANUAL";
            public const string Unset = "UNSET";
        }

        public class BudgetSource
        {
            public const string None = "NONE";
            public const string Rmn = "RMN";
        }

        public class CreativeSequenceRepetitionPattern
        {
            public const string FullSequence = "FULL_SEQUENCE";
            public const string LastAd = "LAST_AD";
        }

        public class DatePreset
        {
            public const string DataMaximum = "DATA_MAXIMUM";
            public const string Last14d = "LAST_14D";
            public const string Last28d = "LAST_28D";
            public const string Last30d = "LAST_30D";
            public const string Last3d = "LAST_3D";
            public const string Last7d = "LAST_7D";
            public const string Last90d = "LAST_90D";
            public const string LastMonth = "LAST_MONTH";
            public const string LastQuarter = "LAST_QUARTER";
            public const string LastWeekMonSun = "LAST_WEEK_MON_SUN";
            public const string LastWeekSunSat = "LAST_WEEK_SUN_SAT";
            public const string LastYear = "LAST_YEAR";
            public const string Maximum = "MAXIMUM";
            public const string ThisMonth = "THIS_MONTH";
            public const string ThisQuarter = "THIS_QUARTER";
            public const string ThisWeekMonToday = "THIS_WEEK_MON_TODAY";
            public const string ThisWeekSunToday = "THIS_WEEK_SUN_TODAY";
            public const string ThisYear = "THIS_YEAR";
            public const string Today = "TODAY";
            public const string Yesterday = "YESTERDAY";
        }

        public class DestinationType
        {
            public const string App = "APP";
            public const string ApplinksAutomatic = "APPLINKS_AUTOMATIC";
            public const string Facebook = "FACEBOOK";
            public const string FacebookLive = "FACEBOOK_LIVE";
            public const string FacebookPage = "FACEBOOK_PAGE";
            public const string Imagine = "IMAGINE";
            public const string InstagramDirect = "INSTAGRAM_DIRECT";
            public const string InstagramLive = "INSTAGRAM_LIVE";
            public const string InstagramProfile = "INSTAGRAM_PROFILE";
            public const string InstagramProfileAndFacebookPage = "INSTAGRAM_PROFILE_AND_FACEBOOK_PAGE";
            public const string MessagingInstagramDirectMessenger = "MESSAGING_INSTAGRAM_DIRECT_MESSENGER";
            public const string MessagingInstagramDirectMessengerWhatsapp = "MESSAGING_INSTAGRAM_DIRECT_MESSENGER_WHATSAPP";
            public const string MessagingInstagramDirectWhatsapp = "MESSAGING_INSTAGRAM_DIRECT_WHATSAPP";
            public const string MessagingMessengerWhatsapp = "MESSAGING_MESSENGER_WHATSAPP";
            public const string Messenger = "MESSENGER";
            public const string OnAd = "ON_AD";
            public const string OnEvent = "ON_EVENT";
            public const string OnPage = "ON_PAGE";
            public const string OnPost = "ON_POST";
            public const string OnVideo = "ON_VIDEO";
            public const string ShopAutomatic = "SHOP_AUTOMATIC";
            public const string Website = "WEBSITE";
            public const string Whatsapp = "WHATSAPP";
        }

        public class ExecutionOptions
        {
            public const string IncludeRecommendations = "include_recommendations";
            public const string ValidateOnly = "validate_only";
        }

        public class FullFunnelExplorationMode
        {
            public const string ExtendedExploration = "EXTENDED_EXPLORATION";
            public const string LimitedExploration = "LIMITED_EXPLORATION";
            public const string NoneExploration = "NONE_EXPLORATION";
        }

        public class MultiOptimizationGoalWeight
        {
            public const string Balanced = "BALANCED";
            public const string PreferEvent = "PREFER_EVENT";
            public const string PreferInstall = "PREFER_INSTALL";
            public const string Undefined = "UNDEFINED";
        }

        public class OptimizationSubEvent
        {
            public const string None = "NONE";
            public const string PostInteraction = "POST_INTERACTION";
            public const string TravelIntent = "TRAVEL_INTENT";
            public const string TravelIntentBucket01 = "TRAVEL_INTENT_BUCKET_01";
            public const string TravelIntentBucket02 = "TRAVEL_INTENT_BUCKET_02";
            public const string TravelIntentBucket03 = "TRAVEL_INTENT_BUCKET_03";
            public const string TravelIntentBucket04 = "TRAVEL_INTENT_BUCKET_04";
            public const string TravelIntentBucket05 = "TRAVEL_INTENT_BUCKET_05";
            public const string TravelIntentNoDestinationIntent = "TRAVEL_INTENT_NO_DESTINATION_INTENT";
            public const string TripConsideration = "TRIP_CONSIDERATION";
            public const string VideoSoundOn = "VIDEO_SOUND_ON";
        }

        public class RegionalRegulatedCategories
        {
            public const string 0 = "0";
            public const string 1 = "1";
            public const string 2 = "2";
            public const string 3 = "3";
            public const string 4 = "4";
            public const string 5 = "5";
            public const string 6 = "6";
            public const string 7 = "7";
            public const string 8 = "8";
            public const string 9 = "9";
            public const string 10 = "10";
            public const string 11 = "11";
            public const string 12 = "12";
        }

        public class TuneForCategory
        {
            public const string Credit = "CREDIT";
            public const string Employment = "EMPLOYMENT";
            public const string FinancialProductsServices = "FINANCIAL_PRODUCTS_SERVICES";
            public const string Housing = "HOUSING";
            public const string IssuesElectionsPolitics = "ISSUES_ELECTIONS_POLITICS";
            public const string None = "NONE";
            public const string OnlineGamblingAndGaming = "ONLINE_GAMBLING_AND_GAMING";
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

        public async Task<AdSet> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "adsets";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateAdSetAsync(fields, parameters);
        }

        public async Task<AdSet> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<AdSet> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<AdSet>();
        }

    }
}
