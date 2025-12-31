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
    public class AdAccountUserSettings : APINode
    {
        [JsonProperty("acf_should_opt_out_video_adjustments")]
        public bool? AcfShouldOptOutVideoAdjustments { get; set; }

        [JsonProperty("aco_sticky_settings")]
        public List<Dictionary<string, string>>? AcoStickySettings { get; set; }

        [JsonProperty("actions_quick_view_created")]
        public bool? ActionsQuickViewCreated { get; set; }

        [JsonProperty("active_ads_quick_view_created")]
        public bool? ActiveAdsQuickViewCreated { get; set; }

        [JsonProperty("ad_account")]
        public AdAccount? AdAccount { get; set; }

        [JsonProperty("ad_object_export_format")]
        public string? AdObjectExportFormat { get; set; }

        [JsonProperty("ads_manager_footer_row_toast_impressions")]
        public long? AdsManagerFooterRowToastImpressions { get; set; }

        [JsonProperty("auto_review_video_caption")]
        public bool? AutoReviewVideoCaption { get; set; }

        [JsonProperty("budget_optimization_quick_view_created")]
        public bool? BudgetOptimizationQuickViewCreated { get; set; }

        [JsonProperty("campaign_overview_columns")]
        public List<string>? CampaignOverviewColumns { get; set; }

        [JsonProperty("column_suggestion_status")]
        public string? ColumnSuggestionStatus { get; set; }

        [JsonProperty("conditional_formatting_rules")]
        public List<string>? ConditionalFormattingRules { get; set; }

        [JsonProperty("default_account_overview_agegender_metrics")]
        public List<string>? DefaultAccountOverviewAgegenderMetrics { get; set; }

        [JsonProperty("default_account_overview_location_metrics")]
        public List<string>? DefaultAccountOverviewLocationMetrics { get; set; }

        [JsonProperty("default_account_overview_metrics")]
        public List<string>? DefaultAccountOverviewMetrics { get; set; }

        [JsonProperty("default_account_overview_time_metrics")]
        public List<string>? DefaultAccountOverviewTimeMetrics { get; set; }

        [JsonProperty("default_builtin_column_preset")]
        public string? DefaultBuiltinColumnPreset { get; set; }

        [JsonProperty("default_nam_time_range")]
        public string? DefaultNamTimeRange { get; set; }

        [JsonProperty("draft_mode_enabled")]
        public bool? DraftModeEnabled { get; set; }

        [JsonProperty("export_deleted_items_with_delivery")]
        public bool? ExportDeletedItemsWithDelivery { get; set; }

        [JsonProperty("export_summary_row")]
        public bool? ExportSummaryRow { get; set; }

        [JsonProperty("had_delivery_quick_view_created")]
        public bool? HadDeliveryQuickViewCreated { get; set; }

        [JsonProperty("has_seen_groups_column_flexing_experience")]
        public bool? HasSeenGroupsColumnFlexingExperience { get; set; }

        [JsonProperty("has_seen_instagram_column_flexing_experience")]
        public bool? HasSeenInstagramColumnFlexingExperience { get; set; }

        [JsonProperty("has_seen_leads_column_flexing_experience")]
        public bool? HasSeenLeadsColumnFlexingExperience { get; set; }

        [JsonProperty("has_seen_shops_ads_metrics_onboarding_tour")]
        public bool? HasSeenShopsAdsMetricsOnboardingTour { get; set; }

        [JsonProperty("has_seen_shops_column_flexing_experience")]
        public bool? HasSeenShopsColumnFlexingExperience { get; set; }

        [JsonProperty("has_used_quick_views_panel")]
        public bool? HasUsedQuickViewsPanel { get; set; }

        [JsonProperty("hidden_optimization_tips")]
        public List<Dictionary<string, bool>>? HiddenOptimizationTips { get; set; }

        [JsonProperty("high_performing_quick_view_created")]
        public bool? HighPerformingQuickViewCreated { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_3p_auth_setting_set")]
        public bool? Is3pAuthSettingSet { get; set; }

        [JsonProperty("is_ads_manager_footer_row_preference_set")]
        public bool? IsAdsManagerFooterRowPreferenceSet { get; set; }

        [JsonProperty("is_ads_manager_footer_row_shown")]
        public bool? IsAdsManagerFooterRowShown { get; set; }

        [JsonProperty("is_text_variation_nux_close")]
        public bool? IsTextVariationNuxClose { get; set; }

        [JsonProperty("last_used_columns")]
        public Object? LastUsedColumns { get; set; }

        [JsonProperty("last_used_pe_filters")]
        public List<Object>? LastUsedPeFilters { get; set; }

        [JsonProperty("last_used_website_urls")]
        public List<string>? LastUsedWebsiteUrls { get; set; }

        [JsonProperty("outlier_preferences")]
        public Object? OutlierPreferences { get; set; }

        [JsonProperty("pinned_ad_object_ids")]
        public List<string>? PinnedAdObjectIds { get; set; }

        [JsonProperty("rb_export_format")]
        public string? RbExportFormat { get; set; }

        [JsonProperty("rb_export_raw_data")]
        public bool? RbExportRawData { get; set; }

        [JsonProperty("rb_export_summary_row")]
        public bool? RbExportSummaryRow { get; set; }

        [JsonProperty("recently_used_quick_views")]
        public List<string>? RecentlyUsedQuickViews { get; set; }

        [JsonProperty("saip_advertiser_setup_optimisation_guidance_overall_state")]
        public string? SaipAdvertiserSetupOptimisationGuidanceOverallState { get; set; }

        [JsonProperty("saip_advertiser_setup_optimisation_guidance_state")]
        public List<Dictionary<string, string>>? SaipAdvertiserSetupOptimisationGuidanceState { get; set; }

        [JsonProperty("shops_ads_metrics_onboarding_tour_close_count")]
        public long? ShopsAdsMetricsOnboardingTourCloseCount { get; set; }

        [JsonProperty("shops_ads_metrics_onboarding_tour_last_action_time")]
        public string? ShopsAdsMetricsOnboardingTourLastActionTime { get; set; }

        [JsonProperty("should_default_image_auto_crop")]
        public bool? ShouldDefaultImageAutoCrop { get; set; }

        [JsonProperty("should_default_image_auto_crop_for_tail")]
        public bool? ShouldDefaultImageAutoCropForTail { get; set; }

        [JsonProperty("should_default_image_auto_crop_optimization")]
        public bool? ShouldDefaultImageAutoCropOptimization { get; set; }

        [JsonProperty("should_default_image_dof_toggle")]
        public bool? ShouldDefaultImageDofToggle { get; set; }

        [JsonProperty("should_default_image_lpp_ads_to_square")]
        public bool? ShouldDefaultImageLppAdsToSquare { get; set; }

        [JsonProperty("should_default_instagram_profile_card_optimization")]
        public bool? ShouldDefaultInstagramProfileCardOptimization { get; set; }

        [JsonProperty("should_default_text_swapping_optimization")]
        public bool? ShouldDefaultTextSwappingOptimization { get; set; }

        [JsonProperty("should_logout_of_3p_sourcing")]
        public bool? ShouldLogoutOf3pSourcing { get; set; }

        [JsonProperty("should_show_shops_ads_metrics_onboarding_tour")]
        public bool? ShouldShowShopsAdsMetricsOnboardingTour { get; set; }

        [JsonProperty("show_archived_data")]
        public bool? ShowArchivedData { get; set; }

        [JsonProperty("show_text_variation_nux_tooltip")]
        public bool? ShowTextVariationNuxTooltip { get; set; }

        [JsonProperty("syd_campaign_trends_activemetric")]
        public string? SydCampaignTrendsActivemetric { get; set; }

        [JsonProperty("syd_campaign_trends_attribution")]
        public string? SydCampaignTrendsAttribution { get; set; }

        [JsonProperty("syd_campaign_trends_metrics")]
        public List<string>? SydCampaignTrendsMetrics { get; set; }

        [JsonProperty("syd_campaign_trends_objective")]
        public SydCampaignTrendsObjective? SydCampaignTrendsObjective { get; set; }

        [JsonProperty("syd_campaign_trends_time_range")]
        public string? SydCampaignTrendsTimeRange { get; set; }

        [JsonProperty("syd_landing_page_opt_in_status")]
        public string? SydLandingPageOptInStatus { get; set; }

        [JsonProperty("text_gen_persona_opt_in_type")]
        public string? TextGenPersonaOptInType { get; set; }

        [JsonProperty("text_variations_hl_opt_in_out_ts")]
        public string? TextVariationsHlOptInOutTs { get; set; }

        [JsonProperty("text_variations_hl_opt_in_type")]
        public string? TextVariationsHlOptInType { get; set; }

        [JsonProperty("text_variations_opt_in_out_ts")]
        public string? TextVariationsOptInOutTs { get; set; }

        [JsonProperty("text_variations_opt_in_type")]
        public string? TextVariationsOptInType { get; set; }

        [JsonProperty("user")]
        public User? User { get; set; }

        [JsonProperty("value_optimized_qv_created")]
        public bool? ValueOptimizedQvCreated { get; set; }

        [JsonProperty("value_qv_nux_impressions")]
        public long? ValueQvNuxImpressions { get; set; }

        [JsonProperty("value_suggested_column_status")]
        public string? ValueSuggestedColumnStatus { get; set; }

        public AdAccountUserSettings()
        {
        }

        public AdAccountUserSettings(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class SydCampaignTrendsObjective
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
