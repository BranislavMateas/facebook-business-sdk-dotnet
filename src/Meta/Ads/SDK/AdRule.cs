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
    public class AdRule : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("created_by")]
        public User? CreatedBy { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("disable_error_code")]
        public long? DisableErrorCode { get; set; }

        [JsonProperty("evaluation_spec")]
        public AdRuleEvaluationSpec? EvaluationSpec { get; set; }

        [JsonProperty("execution_spec")]
        public AdRuleExecutionSpec? ExecutionSpec { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("schedule_spec")]
        public AdRuleScheduleSpec? ScheduleSpec { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        public AdRule()
        {
        }

        public AdRule(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Status
        {
            public const string Deleted = "DELETED";
            public const string Disabled = "DISABLED";
            public const string Enabled = "ENABLED";
            public const string HasIssues = "HAS_ISSUES";
        }

        public class UiCreationSource
        {
            public const string AmAccountOverviewRecommendations = "AM_ACCOUNT_OVERVIEW_RECOMMENDATIONS";
            public const string AmActivityHistoryTable = "AM_ACTIVITY_HISTORY_TABLE";
            public const string AmAdObjectNameCard = "AM_AD_OBJECT_NAME_CARD";
            public const string AmAmfeL3Recommendation = "AM_AMFE_L3_RECOMMENDATION";
            public const string AmAutoflowGuidanceCard = "AM_AUTOFLOW_GUIDANCE_CARD";
            public const string AmAutoApplyWidget = "AM_AUTO_APPLY_WIDGET";
            public const string AmEditorCard = "AM_EDITOR_CARD";
            public const string AmInfoCard = "AM_INFO_CARD";
            public const string AmNameCellDropdown = "AM_NAME_CELL_DROPDOWN";
            public const string AmOptimizationTipGuidanceCard = "AM_OPTIMIZATION_TIP_GUIDANCE_CARD";
            public const string AmPerformanceSummary = "AM_PERFORMANCE_SUMMARY";
            public const string AmRuleLandingPageBanner = "AM_RULE_LANDING_PAGE_BANNER";
            public const string AmSydResolutionFlow = "AM_SYD_RESOLUTION_FLOW";
            public const string AmSydResolutionFlowModal = "AM_SYD_RESOLUTION_FLOW_MODAL";
            public const string AmTableDeliveryColumnPopover = "AM_TABLE_DELIVERY_COLUMN_POPOVER";
            public const string AmTableMoreRulesDropdown = "AM_TABLE_MORE_RULES_DROPDOWN";
            public const string AmTableTogglePopover = "AM_TABLE_TOGGLE_POPOVER";
            public const string AmToolbarCreateRuleDropdown = "AM_TOOLBAR_CREATE_RULE_DROPDOWN";
            public const string PeCampaignStructureMenu = "PE_CAMPAIGN_STRUCTURE_MENU";
            public const string PeEditorCard = "PE_EDITOR_CARD";
            public const string PeInfoCard = "PE_INFO_CARD";
            public const string PeToolbarCreateRuleDropdown = "PE_TOOLBAR_CREATE_RULE_DROPDOWN";
            public const string RulesManagementPageActionDropdown = "RULES_MANAGEMENT_PAGE_ACTION_DROPDOWN";
            public const string RulesManagementPageRuleGroup = "RULES_MANAGEMENT_PAGE_RULE_GROUP";
            public const string RulesManagementPageRuleName = "RULES_MANAGEMENT_PAGE_RULE_NAME";
            public const string RulesManagementPageTopNav = "RULES_MANAGEMENT_PAGE_TOP_NAV";
            public const string RulesViewActiveRulesDialog = "RULES_VIEW_ACTIVE_RULES_DIALOG";
            public const string RuleCreationSuccessDialog = "RULE_CREATION_SUCCESS_DIALOG";
            public const string RuleSydRedirect = "RULE_SYD_REDIRECT";
            public const string RuleTemplatesDialog = "RULE_TEMPLATES_DIALOG";
        }

        public async Task<AdRule> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "adrules_library";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateAdRulesLibraryAsync(fields, parameters);
        }

    }
}
