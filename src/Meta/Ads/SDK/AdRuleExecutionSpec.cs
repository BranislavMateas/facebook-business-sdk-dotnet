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
    public class AdRuleExecutionSpec : APINode
    {
        [JsonProperty("execution_options")]
        public List<AdRuleExecutionOptions>? ExecutionOptions { get; set; }

        [JsonProperty("execution_type")]
        public ExecutionType? ExecutionType { get; set; }

        [JsonProperty("is_once_off")]
        public bool? IsOnceOff { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        public AdRuleExecutionSpec()
        {
        }

        public AdRuleExecutionSpec(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class ExecutionType
        {
            public const string AddInterestRelaxation = "ADD_INTEREST_RELAXATION";
            public const string AddQuestionnaireInterests = "ADD_QUESTIONNAIRE_INTERESTS";
            public const string AdRecommendationApply = "AD_RECOMMENDATION_APPLY";
            public const string AudienceConsolidation = "AUDIENCE_CONSOLIDATION";
            public const string AudienceConsolidationAskFirst = "AUDIENCE_CONSOLIDATION_ASK_FIRST";
            public const string ChangeBid = "CHANGE_BID";
            public const string ChangeBudget = "CHANGE_BUDGET";
            public const string ChangeCampaignBudget = "CHANGE_CAMPAIGN_BUDGET";
            public const string Dco = "DCO";
            public const string IncreaseRadius = "INCREASE_RADIUS";
            public const string Notification = "NOTIFICATION";
            public const string Pause = "PAUSE";
            public const string PingEndpoint = "PING_ENDPOINT";
            public const string RebalanceBudget = "REBALANCE_BUDGET";
            public const string Rotate = "ROTATE";
            public const string Unpause = "UNPAUSE";
            public const string UpdateCreative = "UPDATE_CREATIVE";
            public const string UpdateLaxBudget = "UPDATE_LAX_BUDGET";
            public const string UpdateLaxDuration = "UPDATE_LAX_DURATION";
        }

    }
}
