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
    public class DeliveryInfo : APINode
    {
        [JsonProperty("active_accelerated_campaign_count")]
        public long? ActiveAcceleratedCampaignCount { get; set; }

        [JsonProperty("active_day_parted_campaign_count")]
        public long? ActiveDayPartedCampaignCount { get; set; }

        [JsonProperty("ad_penalty_map")]
        public List<Dictionary<string, bool>>? AdPenaltyMap { get; set; }

        [JsonProperty("are_all_daily_budgets_spent")]
        public bool? AreAllDailyBudgetsSpent { get; set; }

        [JsonProperty("credit_needed_ads_count")]
        public long? CreditNeededAdsCount { get; set; }

        [JsonProperty("eligible_for_delivery_insights")]
        public bool? EligibleForDeliveryInsights { get; set; }

        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("has_account_hit_spend_limit")]
        public bool? HasAccountHitSpendLimit { get; set; }

        [JsonProperty("has_campaign_group_hit_spend_limit")]
        public bool? HasCampaignGroupHitSpendLimit { get; set; }

        [JsonProperty("has_no_active_ads")]
        public bool? HasNoActiveAds { get; set; }

        [JsonProperty("has_no_ads")]
        public bool? HasNoAds { get; set; }

        [JsonProperty("inactive_ads_count")]
        public long? InactiveAdsCount { get; set; }

        [JsonProperty("inactive_campaign_count")]
        public long? InactiveCampaignCount { get; set; }

        [JsonProperty("is_account_closed")]
        public bool? IsAccountClosed { get; set; }

        [JsonProperty("is_account_disabled")]
        public bool? IsAccountDisabled { get; set; }

        [JsonProperty("is_ad_uneconomical")]
        public bool? IsAdUneconomical { get; set; }

        [JsonProperty("is_adfarm_penalized")]
        public bool? IsAdfarmPenalized { get; set; }

        [JsonProperty("is_adgroup_partially_rejected")]
        public bool? IsAdgroupPartiallyRejected { get; set; }

        [JsonProperty("is_campaign_accelerated")]
        public bool? IsCampaignAccelerated { get; set; }

        [JsonProperty("is_campaign_completed")]
        public bool? IsCampaignCompleted { get; set; }

        [JsonProperty("is_campaign_day_parted")]
        public bool? IsCampaignDayParted { get; set; }

        [JsonProperty("is_campaign_disabled")]
        public bool? IsCampaignDisabled { get; set; }

        [JsonProperty("is_campaign_group_disabled")]
        public bool? IsCampaignGroupDisabled { get; set; }

        [JsonProperty("is_clickbait_penalized")]
        public bool? IsClickbaitPenalized { get; set; }

        [JsonProperty("is_daily_budget_spent")]
        public bool? IsDailyBudgetSpent { get; set; }

        [JsonProperty("is_engagement_bait_penalized")]
        public bool? IsEngagementBaitPenalized { get; set; }

        [JsonProperty("is_lqwe_penalized")]
        public bool? IsLqwePenalized { get; set; }

        [JsonProperty("is_reach_and_frequency_misconfigured")]
        public bool? IsReachAndFrequencyMisconfigured { get; set; }

        [JsonProperty("is_sensationalism_penalized")]
        public bool? IsSensationalismPenalized { get; set; }

        [JsonProperty("is_split_test_active")]
        public bool? IsSplitTestActive { get; set; }

        [JsonProperty("is_split_test_valid")]
        public bool? IsSplitTestValid { get; set; }

        [JsonProperty("lift_study_time_period")]
        public string? LiftStudyTimePeriod { get; set; }

        [JsonProperty("needs_credit")]
        public bool? NeedsCredit { get; set; }

        [JsonProperty("needs_tax_number")]
        public bool? NeedsTaxNumber { get; set; }

        [JsonProperty("non_deleted_ads_count")]
        public long? NonDeletedAdsCount { get; set; }

        [JsonProperty("not_delivering_campaign_count")]
        public long? NotDeliveringCampaignCount { get; set; }

        [JsonProperty("pending_ads_count")]
        public long? PendingAdsCount { get; set; }

        [JsonProperty("reach_frequency_campaign_underdelivery_reason")]
        public string? ReachFrequencyCampaignUnderdeliveryReason { get; set; }

        [JsonProperty("rejected_ads_count")]
        public long? RejectedAdsCount { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("text_penalty_level")]
        public string? TextPenaltyLevel { get; set; }

        public DeliveryInfo()
        {
        }

    }
}
