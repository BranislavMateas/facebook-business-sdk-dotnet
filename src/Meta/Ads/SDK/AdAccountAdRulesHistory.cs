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
    public class AdAccountAdRulesHistory : APINode
    {
        [JsonProperty("evaluation_spec")]
        public AdRuleEvaluationSpec? EvaluationSpec { get; set; }

        [JsonProperty("exception_code")]
        public long? ExceptionCode { get; set; }

        [JsonProperty("exception_message")]
        public string? ExceptionMessage { get; set; }

        [JsonProperty("execution_spec")]
        public AdRuleExecutionSpec? ExecutionSpec { get; set; }

        [JsonProperty("is_manual")]
        public bool? IsManual { get; set; }

        [JsonProperty("results")]
        public List<AdRuleHistoryResult>? Results { get; set; }

        [JsonProperty("rule_id")]
        public long? RuleId { get; set; }

        [JsonProperty("schedule_spec")]
        public AdRuleScheduleSpec? ScheduleSpec { get; set; }

        [JsonProperty("timestamp")]
        public string? Timestamp { get; set; }

        public AdAccountAdRulesHistory()
        {
        }

        public class Action
        {
            public const string BudgetNotRedistributed = "BUDGET_NOT_REDISTRIBUTED";
            public const string ChangedBid = "CHANGED_BID";
            public const string ChangedBudget = "CHANGED_BUDGET";
            public const string ConsolidateAscFragmentation = "CONSOLIDATE_ASC_FRAGMENTATION";
            public const string ConsolidateFragmentation = "CONSOLIDATE_FRAGMENTATION";
            public const string ConvertAscCpSingleInstance = "CONVERT_ASC_CP_SINGLE_INSTANCE";
            public const string Email = "EMAIL";
            public const string EnableAdvantageCampaignBudget = "ENABLE_ADVANTAGE_CAMPAIGN_BUDGET";
            public const string EnableAdvantagePlusAudience = "ENABLE_ADVANTAGE_PLUS_AUDIENCE";
            public const string EnableAdvantagePlusCreative = "ENABLE_ADVANTAGE_PLUS_CREATIVE";
            public const string EnableAdvantagePlusPlacements = "ENABLE_ADVANTAGE_PLUS_PLACEMENTS";
            public const string EnableAutoflow = "ENABLE_AUTOFLOW";
            public const string EnableGenUncrop = "ENABLE_GEN_UNCROP";
            public const string EnableLandingPageViews = "ENABLE_LANDING_PAGE_VIEWS";
            public const string EnableMusic = "ENABLE_MUSIC";
            public const string EnableProductSetBoosting = "ENABLE_PRODUCT_SET_BOOSTING";
            public const string EnableReelsPlacements = "ENABLE_REELS_PLACEMENTS";
            public const string EnableSemanticBasedAudienceExpansion = "ENABLE_SEMANTIC_BASED_AUDIENCE_EXPANSION";
            public const string EnableShopsAds = "ENABLE_SHOPS_ADS";
            public const string EndpointPinged = "ENDPOINT_PINGED";
            public const string Error = "ERROR";
            public const string FacebookNotificationSent = "FACEBOOK_NOTIFICATION_SENT";
            public const string MessageSent = "MESSAGE_SENT";
            public const string NotChanged = "NOT_CHANGED";
            public const string Paused = "PAUSED";
            public const string Unpaused = "UNPAUSED";
        }

        public class EvaluationType
        {
            public const string Schedule = "SCHEDULE";
            public const string Trigger = "TRIGGER";
        }

    }
}
