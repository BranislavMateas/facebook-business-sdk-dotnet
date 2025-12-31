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
    public class AdAccountDefaultObjective : APINode
    {
        [JsonProperty("default_objective_for_user")]
        public DefaultObjectiveForUser? DefaultObjectiveForUser { get; set; }

        [JsonProperty("objective_for_level")]
        public ObjectiveForLevel? ObjectiveForLevel { get; set; }

        public AdAccountDefaultObjective()
        {
        }

        public class DefaultObjectiveForUser
        {
            public const string AppInstalls = "APP_INSTALLS";
            public const string BrandAwareness = "BRAND_AWARENESS";
            public const string EventResponses = "EVENT_RESPONSES";
            public const string LeadGeneration = "LEAD_GENERATION";
            public const string LinkClicks = "LINK_CLICKS";
            public const string LocalAwareness = "LOCAL_AWARENESS";
            public const string Messages = "MESSAGES";
            public const string OfferClaims = "OFFER_CLAIMS";
            public const string OutcomeAppPromotion = "OUTCOME_APP_PROMOTION";
            public const string OutcomeAwareness = "OUTCOME_AWARENESS";
            public const string OutcomeEngagement = "OUTCOME_ENGAGEMENT";
            public const string OutcomeLeads = "OUTCOME_LEADS";
            public const string OutcomeSales = "OUTCOME_SALES";
            public const string OutcomeTraffic = "OUTCOME_TRAFFIC";
            public const string PageLikes = "PAGE_LIKES";
            public const string PostEngagement = "POST_ENGAGEMENT";
            public const string ProductCatalogSales = "PRODUCT_CATALOG_SALES";
            public const string Reach = "REACH";
            public const string StoreVisits = "STORE_VISITS";
            public const string VideoViews = "VIDEO_VIEWS";
            public const string WebsiteConversions = "WEBSITE_CONVERSIONS";
        }

        public class ObjectiveForLevel
        {
            public const string AppInstalls = "APP_INSTALLS";
            public const string BrandAwareness = "BRAND_AWARENESS";
            public const string EventResponses = "EVENT_RESPONSES";
            public const string LeadGeneration = "LEAD_GENERATION";
            public const string LinkClicks = "LINK_CLICKS";
            public const string LocalAwareness = "LOCAL_AWARENESS";
            public const string Messages = "MESSAGES";
            public const string OfferClaims = "OFFER_CLAIMS";
            public const string OutcomeAppPromotion = "OUTCOME_APP_PROMOTION";
            public const string OutcomeAwareness = "OUTCOME_AWARENESS";
            public const string OutcomeEngagement = "OUTCOME_ENGAGEMENT";
            public const string OutcomeLeads = "OUTCOME_LEADS";
            public const string OutcomeSales = "OUTCOME_SALES";
            public const string OutcomeTraffic = "OUTCOME_TRAFFIC";
            public const string PageLikes = "PAGE_LIKES";
            public const string PostEngagement = "POST_ENGAGEMENT";
            public const string ProductCatalogSales = "PRODUCT_CATALOG_SALES";
            public const string Reach = "REACH";
            public const string StoreVisits = "STORE_VISITS";
            public const string VideoViews = "VIDEO_VIEWS";
            public const string WebsiteConversions = "WEBSITE_CONVERSIONS";
        }

    }
}
