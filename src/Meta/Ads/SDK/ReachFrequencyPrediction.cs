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
    public class ReachFrequencyPrediction : APINode
    {
        [JsonProperty("account_id")]
        public long? AccountId { get; set; }

        [JsonProperty("activity_status")]
        public ReachFrequencyActivity? ActivityStatus { get; set; }

        [JsonProperty("ad_formats")]
        public List<ReachFrequencyAdFormat>? AdFormats { get; set; }

        [JsonProperty("auction_entry_option_index")]
        public long? AuctionEntryOptionIndex { get; set; }

        [JsonProperty("audience_size_lower_bound")]
        public long? AudienceSizeLowerBound { get; set; }

        [JsonProperty("audience_size_upper_bound")]
        public long? AudienceSizeUpperBound { get; set; }

        [JsonProperty("business_id")]
        public long? BusinessId { get; set; }

        [JsonProperty("buying_type")]
        public string? BuyingType { get; set; }

        [JsonProperty("campaign_group_id")]
        public long? CampaignGroupId { get; set; }

        [JsonProperty("campaign_id")]
        public string? CampaignId { get; set; }

        [JsonProperty("campaign_time_start")]
        public string? CampaignTimeStart { get; set; }

        [JsonProperty("campaign_time_stop")]
        public string? CampaignTimeStop { get; set; }

        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("curve_budget_reach")]
        public ReachFrequencyEstimatesCurve? CurveBudgetReach { get; set; }

        [JsonProperty("curve_reach")]
        public List<long>? CurveReach { get; set; }

        [JsonProperty("daily_grp_curve")]
        public List<double>? DailyGrpCurve { get; set; }

        [JsonProperty("daily_impression_curve")]
        public List<double>? DailyImpressionCurve { get; set; }

        [JsonProperty("daily_impression_curve_map")]
        public List<Dictionary<long, List<double>>>? DailyImpressionCurveMap { get; set; }

        [JsonProperty("day_parting_schedule")]
        public List<ReachFrequencyDayPart>? DayPartingSchedule { get; set; }

        [JsonProperty("destination_id")]
        public string? DestinationId { get; set; }

        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("expiration_time")]
        public string? ExpirationTime { get; set; }

        [JsonProperty("external_budget")]
        public long? ExternalBudget { get; set; }

        [JsonProperty("external_impression")]
        public long? ExternalImpression { get; set; }

        [JsonProperty("external_maximum_budget")]
        public long? ExternalMaximumBudget { get; set; }

        [JsonProperty("external_maximum_impression")]
        public string? ExternalMaximumImpression { get; set; }

        [JsonProperty("external_maximum_reach")]
        public long? ExternalMaximumReach { get; set; }

        [JsonProperty("external_minimum_budget")]
        public long? ExternalMinimumBudget { get; set; }

        [JsonProperty("external_minimum_impression")]
        public long? ExternalMinimumImpression { get; set; }

        [JsonProperty("external_minimum_reach")]
        public long? ExternalMinimumReach { get; set; }

        [JsonProperty("external_reach")]
        public long? ExternalReach { get; set; }

        [JsonProperty("feed_ratio_0000")]
        public long? FeedRatio0000 { get; set; }

        [JsonProperty("frequency_cap")]
        public long? FrequencyCap { get; set; }

        [JsonProperty("frequency_distribution_map")]
        public List<Dictionary<long, List<double>>>? FrequencyDistributionMap { get; set; }

        [JsonProperty("frequency_distribution_map_agg")]
        public List<Dictionary<long, List<long>>>? FrequencyDistributionMapAgg { get; set; }

        [JsonProperty("grp_audience_size")]
        public double? GrpAudienceSize { get; set; }

        [JsonProperty("grp_avg_probability_map")]
        public string? GrpAvgProbabilityMap { get; set; }

        [JsonProperty("grp_country_audience_size")]
        public double? GrpCountryAudienceSize { get; set; }

        [JsonProperty("grp_curve")]
        public List<double>? GrpCurve { get; set; }

        [JsonProperty("grp_dmas_audience_size")]
        public double? GrpDmasAudienceSize { get; set; }

        [JsonProperty("grp_filtering_threshold_00")]
        public long? GrpFilteringThreshold00 { get; set; }

        [JsonProperty("grp_points")]
        public double? GrpPoints { get; set; }

        [JsonProperty("grp_ratio")]
        public double? GrpRatio { get; set; }

        [JsonProperty("grp_reach_ratio")]
        public double? GrpReachRatio { get; set; }

        [JsonProperty("grp_status")]
        public string? GrpStatus { get; set; }

        [JsonProperty("holdout_percentage")]
        public long? HoldoutPercentage { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("impression_curve")]
        public List<long>? ImpressionCurve { get; set; }

        [JsonProperty("instagram_destination_id")]
        public string? InstagramDestinationId { get; set; }

        [JsonProperty("instream_packages")]
        public List<string>? InstreamPackages { get; set; }

        [JsonProperty("interval_frequency_cap")]
        public long? IntervalFrequencyCap { get; set; }

        [JsonProperty("interval_frequency_cap_reset_period")]
        public long? IntervalFrequencyCapResetPeriod { get; set; }

        [JsonProperty("is_balanced_frequency")]
        public bool? IsBalancedFrequency { get; set; }

        [JsonProperty("is_bonus_media")]
        public long? IsBonusMedia { get; set; }

        [JsonProperty("is_conversion_goal")]
        public long? IsConversionGoal { get; set; }

        [JsonProperty("is_higher_average_frequency")]
        public bool? IsHigherAverageFrequency { get; set; }

        [JsonProperty("is_io")]
        public bool? IsIo { get; set; }

        [JsonProperty("is_reserved_buying")]
        public long? IsReservedBuying { get; set; }

        [JsonProperty("is_trp")]
        public bool? IsTrp { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("objective")]
        public long? Objective { get; set; }

        [JsonProperty("objective_name")]
        public string? ObjectiveName { get; set; }

        [JsonProperty("odax_objective")]
        public long? OdaxObjective { get; set; }

        [JsonProperty("odax_objective_name")]
        public string? OdaxObjectiveName { get; set; }

        [JsonProperty("optimization_goal")]
        public long? OptimizationGoal { get; set; }

        [JsonProperty("optimization_goal_name")]
        public string? OptimizationGoalName { get; set; }

        [JsonProperty("pause_periods")]
        public List<Object>? PausePeriods { get; set; }

        [JsonProperty("percent_reach_at_target_frequency")]
        public long? PercentReachAtTargetFrequency { get; set; }

        [JsonProperty("placement_breakdown")]
        public ReachFrequencyEstimatesPlacementBreakdown? PlacementBreakdown { get; set; }

        [JsonProperty("placement_breakdown_map")]
        public List<Dictionary<long, ReachFrequencyEstimatesPlacementBreakdown>>? PlacementBreakdownMap { get; set; }

        [JsonProperty("plan_name")]
        public string? PlanName { get; set; }

        [JsonProperty("plan_type")]
        public string? PlanType { get; set; }

        [JsonProperty("prediction_mode")]
        public long? PredictionMode { get; set; }

        [JsonProperty("prediction_progress")]
        public long? PredictionProgress { get; set; }

        [JsonProperty("reference_id")]
        public string? ReferenceId { get; set; }

        [JsonProperty("reservation_status")]
        public long? ReservationStatus { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("story_event_type")]
        public long? StoryEventType { get; set; }

        [JsonProperty("target_cpm")]
        public long? TargetCpm { get; set; }

        [JsonProperty("target_frequency")]
        public long? TargetFrequency { get; set; }

        [JsonProperty("target_frequency_reset_period")]
        public long? TargetFrequencyResetPeriod { get; set; }

        [JsonProperty("target_spec")]
        public Targeting? TargetSpec { get; set; }

        [JsonProperty("time_created")]
        public string? TimeCreated { get; set; }

        [JsonProperty("time_updated")]
        public string? TimeUpdated { get; set; }

        [JsonProperty("timezone_id")]
        public long? TimezoneId { get; set; }

        [JsonProperty("timezone_name")]
        public string? TimezoneName { get; set; }

        [JsonProperty("topline_id")]
        public long? ToplineId { get; set; }

        [JsonProperty("trending_topics_spec")]
        public TrendingTopicsSpec? TrendingTopicsSpec { get; set; }

        [JsonProperty("video_view_length_constraint")]
        public long? VideoViewLengthConstraint { get; set; }

        [JsonProperty("viewtag")]
        public string? Viewtag { get; set; }

        public ReachFrequencyPrediction()
        {
        }

        public ReachFrequencyPrediction(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Action
        {
            public const string Cancel = "cancel";
            public const string Quote = "quote";
            public const string Reserve = "reserve";
        }

        public class BuyingType
        {
            public const string Auction = "AUCTION";
            public const string DeprecatedReachBlock = "DEPRECATED_REACH_BLOCK";
            public const string FixedCpm = "FIXED_CPM";
            public const string Mixed = "MIXED";
            public const string Reachblock = "REACHBLOCK";
            public const string ResearchPoll = "RESEARCH_POLL";
            public const string Reserved = "RESERVED";
        }

        public class InstreamPackages
        {
            public const string Beauty = "BEAUTY";
            public const string Entertainment = "ENTERTAINMENT";
            public const string Food = "FOOD";
            public const string Normal = "NORMAL";
            public const string Premium = "PREMIUM";
            public const string RegularAnimalsPets = "REGULAR_ANIMALS_PETS";
            public const string RegularFood = "REGULAR_FOOD";
            public const string RegularGames = "REGULAR_GAMES";
            public const string RegularPolitics = "REGULAR_POLITICS";
            public const string RegularSports = "REGULAR_SPORTS";
            public const string RegularStyle = "REGULAR_STYLE";
            public const string RegularTvMovies = "REGULAR_TV_MOVIES";
            public const string Spanish = "SPANISH";
            public const string Sports = "SPORTS";
        }

        public async Task<ReachFrequencyPrediction> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "reachfrequencypredictions";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateReachFrequencyPredictionAsync(fields, parameters);
        }

        public async Task<ReachFrequencyPrediction> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<ReachFrequencyPrediction> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<ReachFrequencyPrediction>();
        }

    }
}
