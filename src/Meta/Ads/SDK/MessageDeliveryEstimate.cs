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
    public class MessageDeliveryEstimate : APINode
    {
        [JsonProperty("estimate_cost")]
        public double? EstimateCost { get; set; }

        [JsonProperty("estimate_cost_lower_bound")]
        public double? EstimateCostLowerBound { get; set; }

        [JsonProperty("estimate_cost_upper_bound")]
        public double? EstimateCostUpperBound { get; set; }

        [JsonProperty("estimate_coverage_lower_bound")]
        public long? EstimateCoverageLowerBound { get; set; }

        [JsonProperty("estimate_coverage_upper_bound")]
        public long? EstimateCoverageUpperBound { get; set; }

        [JsonProperty("estimate_delivery")]
        public long? EstimateDelivery { get; set; }

        [JsonProperty("estimate_delivery_lower_bound")]
        public long? EstimateDeliveryLowerBound { get; set; }

        [JsonProperty("estimate_delivery_upper_bound")]
        public long? EstimateDeliveryUpperBound { get; set; }

        [JsonProperty("estimate_status")]
        public string? EstimateStatus { get; set; }

        public MessageDeliveryEstimate()
        {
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

        public class PacingType
        {
            public const string DayParting = "DAY_PARTING";
            public const string Disabled = "DISABLED";
            public const string NoPacing = "NO_PACING";
            public const string ProbabilisticPacing = "PROBABILISTIC_PACING";
            public const string ProbabilisticPacingV2 = "PROBABILISTIC_PACING_V2";
            public const string Standard = "STANDARD";
        }

    }
}
