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
    public class AdsUserSettings : APINode
    {
        [JsonProperty("a_plus_c_survey_seen")]
        public bool? APlusCSurveySeen { get; set; }

        [JsonProperty("add_overlays_opt_in_status")]
        public string? AddOverlaysOptInStatus { get; set; }

        [JsonProperty("adgroup_name_template")]
        public Object? AdgroupNameTemplate { get; set; }

        [JsonProperty("ads_cs_catalog_opt_out_timestamp")]
        public List<Dictionary<string, long>>? AdsCsCatalogOptOutTimestamp { get; set; }

        [JsonProperty("ads_cs_dynamic_se_opt_in_status")]
        public string? AdsCsDynamicSeOptInStatus { get; set; }

        [JsonProperty("ads_cs_dynamic_se_opt_out_timestamp")]
        public List<Dictionary<string, long>>? AdsCsDynamicSeOptOutTimestamp { get; set; }

        [JsonProperty("ads_cs_sitelinks_opt_in_status")]
        public string? AdsCsSitelinksOptInStatus { get; set; }

        [JsonProperty("ads_cs_sitelinks_opt_out_timestamp")]
        public List<Dictionary<string, long>>? AdsCsSitelinksOptOutTimestamp { get; set; }

        [JsonProperty("ads_destination_optimization_opt_out_timestamp")]
        public List<Dictionary<string, long>>? AdsDestinationOptimizationOptOutTimestamp { get; set; }

        [JsonProperty("ads_tool_visits")]
        public List<Object>? AdsToolVisits { get; set; }

        [JsonProperty("aplusc_ai_agent_opt_in_status")]
        public string? ApluscAiAgentOptInStatus { get; set; }

        [JsonProperty("aplusc_carousel_cda_opt_in_status")]
        public string? ApluscCarouselCdaOptInStatus { get; set; }

        [JsonProperty("aplusc_carousel_inline_comment_opt_in_status")]
        public string? ApluscCarouselInlineCommentOptInStatus { get; set; }

        [JsonProperty("aplusc_da_opt_in_status")]
        public string? ApluscDaOptInStatus { get; set; }

        [JsonProperty("aplusc_enhance_cta_opt_in_status")]
        public string? ApluscEnhanceCtaOptInStatus { get; set; }

        [JsonProperty("aplusc_epa_opt_in_status")]
        public string? ApluscEpaOptInStatus { get; set; }

        [JsonProperty("aplusc_local_store_extension_opt_in_status")]
        public string? ApluscLocalStoreExtensionOptInStatus { get; set; }

        [JsonProperty("aplusc_opt_out_friction")]
        public List<string>? ApluscOptOutFriction { get; set; }

        [JsonProperty("aplusc_videofilter_opt_in_status")]
        public string? ApluscVideofilterOptInStatus { get; set; }

        [JsonProperty("aplusc_videouncrop_opt_in_status")]
        public string? ApluscVideouncropOptInStatus { get; set; }

        [JsonProperty("autoflow_lite_opt_in_status")]
        public string? AutoflowLiteOptInStatus { get; set; }

        [JsonProperty("autoflow_lite_should_opt_in")]
        public bool? AutoflowLiteShouldOptIn { get; set; }

        [JsonProperty("blended_ads_creation_defaulting_opt_in_status")]
        public string? BlendedAdsCreationDefaultingOptInStatus { get; set; }

        [JsonProperty("blended_ads_creation_defaulting_opt_out_campaign_group_ids")]
        public List<long>? BlendedAdsCreationDefaultingOptOutCampaignGroupIds { get; set; }

        [JsonProperty("bookmarked_pages")]
        public List<Page>? BookmarkedPages { get; set; }

        [JsonProperty("campaign_group_name_template")]
        public Object? CampaignGroupNameTemplate { get; set; }

        [JsonProperty("campaign_name_template")]
        public Object? CampaignNameTemplate { get; set; }

        [JsonProperty("carousel_to_video_opt_in_status")]
        public string? CarouselToVideoOptInStatus { get; set; }

        [JsonProperty("connected_sources_catalog_opt_in_status")]
        public string? ConnectedSourcesCatalogOptInStatus { get; set; }

        [JsonProperty("create_cta_sticker_opt_in_status")]
        public string? CreateCtaStickerOptInStatus { get; set; }

        [JsonProperty("creative_flex_opt_in_status")]
        public string? CreativeFlexOptInStatus { get; set; }

        [JsonProperty("da_add_overlays_opt_in_status")]
        public string? DaAddOverlaysOptInStatus { get; set; }

        [JsonProperty("da_creative_flex_opt_in_status")]
        public string? DaCreativeFlexOptInStatus { get; set; }

        [JsonProperty("da_hide_price_opt_in_status")]
        public string? DaHidePriceOptInStatus { get; set; }

        [JsonProperty("da_manual_media_nux_impressions")]
        public long? DaManualMediaNuxImpressions { get; set; }

        [JsonProperty("default_creation_mode")]
        public string? DefaultCreationMode { get; set; }

        [JsonProperty("dynamic_partnership_ads_opt_in_status")]
        public string? DynamicPartnershipAdsOptInStatus { get; set; }

        [JsonProperty("enhance_cta_text_extraction_opt_in_status")]
        public string? EnhanceCtaTextExtractionOptInStatus { get; set; }

        [JsonProperty("export_format_default")]
        public string? ExportFormatDefault { get; set; }

        [JsonProperty("focus_mode_default")]
        public string? FocusModeDefault { get; set; }

        [JsonProperty("gen_ai_alpha_test_status")]
        public long? GenAiAlphaTestStatus { get; set; }

        [JsonProperty("gen_ai_auto_select_opt_in_status")]
        public string? GenAiAutoSelectOptInStatus { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("image_background_generation_opt_in_status")]
        public string? ImageBackgroundGenerationOptInStatus { get; set; }

        [JsonProperty("image_brightness_and_contrast_opt_in_status")]
        public string? ImageBrightnessAndContrastOptInStatus { get; set; }

        [JsonProperty("image_expansion_opt_in_status")]
        public string? ImageExpansionOptInStatus { get; set; }

        [JsonProperty("image_templates_text_extraction_opt_in_status")]
        public string? ImageTemplatesTextExtractionOptInStatus { get; set; }

        [JsonProperty("is_ads_ai_consented")]
        public bool? IsAdsAiConsented { get; set; }

        [JsonProperty("is_cbo_default_on")]
        public bool? IsCboDefaultOn { get; set; }

        [JsonProperty("is_se_removal_guidance_dismissed")]
        public bool? IsSeRemovalGuidanceDismissed { get; set; }

        [JsonProperty("last_used_post_format")]
        public string? LastUsedPostFormat { get; set; }

        [JsonProperty("last_visited_time")]
        public string? LastVisitedTime { get; set; }

        [JsonProperty("metadata_brand_kit_last_opt_out_timestamp")]
        public long? MetadataBrandKitLastOptOutTimestamp { get; set; }

        [JsonProperty("metadata_brand_kit_opt_in_status")]
        public string? MetadataBrandKitOptInStatus { get; set; }

        [JsonProperty("music_on_reels_opt_in")]
        public List<Dictionary<string, string>>? MusicOnReelsOptIn { get; set; }

        [JsonProperty("muted_cbo_midflight_education_messages")]
        public List<string>? MutedCboMidflightEducationMessages { get; set; }

        [JsonProperty("onsite_destination_optimization_opt_in")]
        public string? OnsiteDestinationOptimizationOptIn { get; set; }

        [JsonProperty("open_tabs")]
        public List<string>? OpenTabs { get; set; }

        [JsonProperty("pac_relaxation_opt_in_status")]
        public string? PacRelaxationOptInStatus { get; set; }

        [JsonProperty("placement_group_square_opt_in_status")]
        public string? PlacementGroupSquareOptInStatus { get; set; }

        [JsonProperty("placement_group_vertical_opt_in_status")]
        public string? PlacementGroupVerticalOptInStatus { get; set; }

        [JsonProperty("previously_seen_recommendations")]
        public List<string>? PreviouslySeenRecommendations { get; set; }

        [JsonProperty("product_extensions_opt_in")]
        public string? ProductExtensionsOptIn { get; set; }

        [JsonProperty("reactive_control_settings")]
        public List<Object>? ReactiveControlSettings { get; set; }

        [JsonProperty("replace_media_text_opt_in_status")]
        public string? ReplaceMediaTextOptInStatus { get; set; }

        [JsonProperty("sa_off_conv_loc_seen")]
        public string? SaOffConvLocSeen { get; set; }

        [JsonProperty("saoff_published_l2_conv_loc_seen")]
        public string? SaoffPublishedL2ConvLocSeen { get; set; }

        [JsonProperty("saon_migr_l1_seen_status")]
        public string? SaonMigrL1SeenStatus { get; set; }

        [JsonProperty("selected_ad_account")]
        public AdAccount? SelectedAdAccount { get; set; }

        [JsonProperty("selected_comparison_timerange")]
        public Object? SelectedComparisonTimerange { get; set; }

        [JsonProperty("selected_metric_cic")]
        public string? SelectedMetricCic { get; set; }

        [JsonProperty("selected_metrics_cic")]
        public List<string>? SelectedMetricsCic { get; set; }

        [JsonProperty("selected_page")]
        public Page? SelectedPage { get; set; }

        [JsonProperty("selected_page_section")]
        public string? SelectedPageSection { get; set; }

        [JsonProperty("selected_power_editor_pane")]
        public string? SelectedPowerEditorPane { get; set; }

        [JsonProperty("selected_stat_range")]
        public Object? SelectedStatRange { get; set; }

        [JsonProperty("should_export_filter_empty_cols")]
        public string? ShouldExportFilterEmptyCols { get; set; }

        [JsonProperty("should_export_rows_without_unsupported_feature")]
        public string? ShouldExportRowsWithoutUnsupportedFeature { get; set; }

        [JsonProperty("should_not_auto_expand_tree_table")]
        public bool? ShouldNotAutoExpandTreeTable { get; set; }

        [JsonProperty("should_not_show_cbo_campaign_toggle_off_confirmation_message")]
        public bool? ShouldNotShowCboCampaignToggleOffConfirmationMessage { get; set; }

        [JsonProperty("should_not_show_publish_message_on_editor_close")]
        public bool? ShouldNotShowPublishMessageOnEditorClose { get; set; }

        [JsonProperty("show_original_videos_opt_in")]
        public string? ShowOriginalVideosOptIn { get; set; }

        [JsonProperty("show_summary_opt_in_status")]
        public string? ShowSummaryOptInStatus { get; set; }

        [JsonProperty("static_ad_product_extensions_opt_in")]
        public string? StaticAdProductExtensionsOptIn { get; set; }

        [JsonProperty("sticky_setting_after_default_on")]
        public string? StickySettingAfterDefaultOn { get; set; }

        [JsonProperty("syd_campaign_trends_metric")]
        public string? SydCampaignTrendsMetric { get; set; }

        [JsonProperty("text_optimizations_text_extraction_opt_in_status")]
        public string? TextOptimizationsTextExtractionOptInStatus { get; set; }

        [JsonProperty("text_translation_opt_in_status")]
        public string? TextTranslationOptInStatus { get; set; }

        [JsonProperty("text_variations_sticky_opt_in_status")]
        public string? TextVariationsStickyOptInStatus { get; set; }

        [JsonProperty("total_coupon_syd_dismissals")]
        public long? TotalCouponSydDismissals { get; set; }

        [JsonProperty("total_coupon_upsell_dismissals")]
        public long? TotalCouponUpsellDismissals { get; set; }

        [JsonProperty("url_prefill_removal_timestamp")]
        public long? UrlPrefillRemovalTimestamp { get; set; }

        [JsonProperty("use_pe_create_flow")]
        public bool? UsePeCreateFlow { get; set; }

        [JsonProperty("use_stepper_primary_entry")]
        public bool? UseStepperPrimaryEntry { get; set; }

        [JsonProperty("user")]
        public User? User { get; set; }

        [JsonProperty("website_media_opt_in_status")]
        public string? WebsiteMediaOptInStatus { get; set; }

        [JsonProperty("website_reviews_data_opt_in_status")]
        public string? WebsiteReviewsDataOptInStatus { get; set; }

        [JsonProperty("website_selling_points_data_opt_in_status")]
        public string? WebsiteSellingPointsDataOptInStatus { get; set; }

        public AdsUserSettings()
        {
        }

        public AdsUserSettings(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
