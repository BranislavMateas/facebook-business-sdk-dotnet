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
    public class AdsInsights : APINode
    {
        [JsonProperty("account_currency")]
        public string? AccountCurrency { get; set; }

        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("account_name")]
        public string? AccountName { get; set; }

        [JsonProperty("action_values")]
        public List<AdsActionStats>? ActionValues { get; set; }

        [JsonProperty("actions")]
        public List<AdsActionStats>? Actions { get; set; }

        [JsonProperty("ad_click_actions")]
        public List<AdsActionStats>? AdClickActions { get; set; }

        [JsonProperty("ad_id")]
        public string? AdId { get; set; }

        [JsonProperty("ad_impression_actions")]
        public List<AdsActionStats>? AdImpressionActions { get; set; }

        [JsonProperty("ad_name")]
        public string? AdName { get; set; }

        [JsonProperty("adset_end")]
        public string? AdsetEnd { get; set; }

        [JsonProperty("adset_id")]
        public string? AdsetId { get; set; }

        [JsonProperty("adset_name")]
        public string? AdsetName { get; set; }

        [JsonProperty("adset_start")]
        public string? AdsetStart { get; set; }

        [JsonProperty("age_targeting")]
        public string? AgeTargeting { get; set; }

        [JsonProperty("anchor_events_performance_indicator")]
        public string? AnchorEventsPerformanceIndicator { get; set; }

        [JsonProperty("attribution_setting")]
        public string? AttributionSetting { get; set; }

        [JsonProperty("auction_bid")]
        public string? AuctionBid { get; set; }

        [JsonProperty("auction_competitiveness")]
        public string? AuctionCompetitiveness { get; set; }

        [JsonProperty("auction_max_competitor_bid")]
        public string? AuctionMaxCompetitorBid { get; set; }

        [JsonProperty("average_purchases_conversion_value")]
        public List<AdsActionStats>? AveragePurchasesConversionValue { get; set; }

        [JsonProperty("buying_type")]
        public string? BuyingType { get; set; }

        [JsonProperty("campaign_id")]
        public string? CampaignId { get; set; }

        [JsonProperty("campaign_name")]
        public string? CampaignName { get; set; }

        [JsonProperty("canvas_avg_view_percent")]
        public string? CanvasAvgViewPercent { get; set; }

        [JsonProperty("canvas_avg_view_time")]
        public string? CanvasAvgViewTime { get; set; }

        [JsonProperty("catalog_segment_actions")]
        public List<AdsActionStats>? CatalogSegmentActions { get; set; }

        [JsonProperty("catalog_segment_value")]
        public List<AdsActionStats>? CatalogSegmentValue { get; set; }

        [JsonProperty("catalog_segment_value_mobile_purchase_roas")]
        public List<AdsActionStats>? CatalogSegmentValueMobilePurchaseRoas { get; set; }

        [JsonProperty("catalog_segment_value_omni_purchase_roas")]
        public List<AdsActionStats>? CatalogSegmentValueOmniPurchaseRoas { get; set; }

        [JsonProperty("catalog_segment_value_website_purchase_roas")]
        public List<AdsActionStats>? CatalogSegmentValueWebsitePurchaseRoas { get; set; }

        [JsonProperty("clicks")]
        public string? Clicks { get; set; }

        [JsonProperty("conversion_lead_rate")]
        public List<AdsActionStats>? ConversionLeadRate { get; set; }

        [JsonProperty("conversion_leads")]
        public List<AdsActionStats>? ConversionLeads { get; set; }

        [JsonProperty("conversion_rate_ranking")]
        public string? ConversionRateRanking { get; set; }

        [JsonProperty("conversion_values")]
        public List<AdsActionStats>? ConversionValues { get; set; }

        [JsonProperty("conversions")]
        public List<AdsActionStats>? Conversions { get; set; }

        [JsonProperty("converted_product_app_custom_event_fb_mobile_purchase")]
        public List<AdsActionStats>? ConvertedProductAppCustomEventFbMobilePurchase { get; set; }

        [JsonProperty("converted_product_app_custom_event_fb_mobile_purchase_value")]
        public List<AdsActionStats>? ConvertedProductAppCustomEventFbMobilePurchaseValue { get; set; }

        [JsonProperty("converted_product_offline_purchase")]
        public List<AdsActionStats>? ConvertedProductOfflinePurchase { get; set; }

        [JsonProperty("converted_product_offline_purchase_value")]
        public List<AdsActionStats>? ConvertedProductOfflinePurchaseValue { get; set; }

        [JsonProperty("converted_product_omni_purchase")]
        public List<AdsActionStats>? ConvertedProductOmniPurchase { get; set; }

        [JsonProperty("converted_product_omni_purchase_values")]
        public List<AdsActionStats>? ConvertedProductOmniPurchaseValues { get; set; }

        [JsonProperty("converted_product_quantity")]
        public List<AdsActionStats>? ConvertedProductQuantity { get; set; }

        [JsonProperty("converted_product_value")]
        public List<AdsActionStats>? ConvertedProductValue { get; set; }

        [JsonProperty("converted_product_website_pixel_purchase")]
        public List<AdsActionStats>? ConvertedProductWebsitePixelPurchase { get; set; }

        [JsonProperty("converted_product_website_pixel_purchase_value")]
        public List<AdsActionStats>? ConvertedProductWebsitePixelPurchaseValue { get; set; }

        [JsonProperty("converted_promoted_product_app_custom_event_fb_mobile_purchase")]
        public List<AdsActionStats>? ConvertedPromotedProductAppCustomEventFbMobilePurchase { get; set; }

        [JsonProperty("converted_promoted_product_app_custom_event_fb_mobile_purchase_value")]
        public List<AdsActionStats>? ConvertedPromotedProductAppCustomEventFbMobilePurchaseValue { get; set; }

        [JsonProperty("converted_promoted_product_offline_purchase")]
        public List<AdsActionStats>? ConvertedPromotedProductOfflinePurchase { get; set; }

        [JsonProperty("converted_promoted_product_offline_purchase_value")]
        public List<AdsActionStats>? ConvertedPromotedProductOfflinePurchaseValue { get; set; }

        [JsonProperty("converted_promoted_product_omni_purchase")]
        public List<AdsActionStats>? ConvertedPromotedProductOmniPurchase { get; set; }

        [JsonProperty("converted_promoted_product_omni_purchase_values")]
        public List<AdsActionStats>? ConvertedPromotedProductOmniPurchaseValues { get; set; }

        [JsonProperty("converted_promoted_product_quantity")]
        public List<AdsActionStats>? ConvertedPromotedProductQuantity { get; set; }

        [JsonProperty("converted_promoted_product_value")]
        public List<AdsActionStats>? ConvertedPromotedProductValue { get; set; }

        [JsonProperty("converted_promoted_product_website_pixel_purchase")]
        public List<AdsActionStats>? ConvertedPromotedProductWebsitePixelPurchase { get; set; }

        [JsonProperty("converted_promoted_product_website_pixel_purchase_value")]
        public List<AdsActionStats>? ConvertedPromotedProductWebsitePixelPurchaseValue { get; set; }

        [JsonProperty("cost_per_15_sec_video_view")]
        public List<AdsActionStats>? CostPer15SecVideoView { get; set; }

        [JsonProperty("cost_per_2_sec_continuous_video_view")]
        public List<AdsActionStats>? CostPer2SecContinuousVideoView { get; set; }

        [JsonProperty("cost_per_action_type")]
        public List<AdsActionStats>? CostPerActionType { get; set; }

        [JsonProperty("cost_per_ad_click")]
        public List<AdsActionStats>? CostPerAdClick { get; set; }

        [JsonProperty("cost_per_conversion")]
        public List<AdsActionStats>? CostPerConversion { get; set; }

        [JsonProperty("cost_per_conversion_lead")]
        public List<AdsActionStats>? CostPerConversionLead { get; set; }

        [JsonProperty("cost_per_dda_countby_convs")]
        public string? CostPerDdaCountbyConvs { get; set; }

        [JsonProperty("cost_per_estimated_ad_recallers")]
        public string? CostPerEstimatedAdRecallers { get; set; }

        [JsonProperty("cost_per_inline_link_click")]
        public string? CostPerInlineLinkClick { get; set; }

        [JsonProperty("cost_per_inline_post_engagement")]
        public string? CostPerInlinePostEngagement { get; set; }

        [JsonProperty("cost_per_objective_result")]
        public List<Object>? CostPerObjectiveResult { get; set; }

        [JsonProperty("cost_per_one_thousand_ad_impression")]
        public List<AdsActionStats>? CostPerOneThousandAdImpression { get; set; }

        [JsonProperty("cost_per_outbound_click")]
        public List<AdsActionStats>? CostPerOutboundClick { get; set; }

        [JsonProperty("cost_per_result")]
        public List<Object>? CostPerResult { get; set; }

        [JsonProperty("cost_per_thruplay")]
        public List<AdsActionStats>? CostPerThruplay { get; set; }

        [JsonProperty("cost_per_unique_action_type")]
        public List<AdsActionStats>? CostPerUniqueActionType { get; set; }

        [JsonProperty("cost_per_unique_click")]
        public string? CostPerUniqueClick { get; set; }

        [JsonProperty("cost_per_unique_conversion")]
        public List<AdsActionStats>? CostPerUniqueConversion { get; set; }

        [JsonProperty("cost_per_unique_inline_link_click")]
        public string? CostPerUniqueInlineLinkClick { get; set; }

        [JsonProperty("cost_per_unique_outbound_click")]
        public List<AdsActionStats>? CostPerUniqueOutboundClick { get; set; }

        [JsonProperty("cpc")]
        public string? Cpc { get; set; }

        [JsonProperty("cpm")]
        public string? Cpm { get; set; }

        [JsonProperty("cpp")]
        public string? Cpp { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("creative_media_type")]
        public string? CreativeMediaType { get; set; }

        [JsonProperty("ctr")]
        public string? Ctr { get; set; }

        [JsonProperty("date_start")]
        public string? DateStart { get; set; }

        [JsonProperty("date_stop")]
        public string? DateStop { get; set; }

        [JsonProperty("dda_countby_convs")]
        public string? DdaCountbyConvs { get; set; }

        [JsonProperty("dda_results")]
        public List<Object>? DdaResults { get; set; }

        [JsonProperty("engagement_rate_ranking")]
        public string? EngagementRateRanking { get; set; }

        [JsonProperty("estimated_ad_recall_rate")]
        public string? EstimatedAdRecallRate { get; set; }

        [JsonProperty("estimated_ad_recall_rate_lower_bound")]
        public string? EstimatedAdRecallRateLowerBound { get; set; }

        [JsonProperty("estimated_ad_recall_rate_upper_bound")]
        public string? EstimatedAdRecallRateUpperBound { get; set; }

        [JsonProperty("estimated_ad_recallers")]
        public string? EstimatedAdRecallers { get; set; }

        [JsonProperty("estimated_ad_recallers_lower_bound")]
        public string? EstimatedAdRecallersLowerBound { get; set; }

        [JsonProperty("estimated_ad_recallers_upper_bound")]
        public string? EstimatedAdRecallersUpperBound { get; set; }

        [JsonProperty("frequency")]
        public string? Frequency { get; set; }

        [JsonProperty("full_view_impressions")]
        public string? FullViewImpressions { get; set; }

        [JsonProperty("full_view_reach")]
        public string? FullViewReach { get; set; }

        [JsonProperty("gender_targeting")]
        public string? GenderTargeting { get; set; }

        [JsonProperty("impressions")]
        public string? Impressions { get; set; }

        [JsonProperty("inline_link_click_ctr")]
        public string? InlineLinkClickCtr { get; set; }

        [JsonProperty("inline_link_clicks")]
        public string? InlineLinkClicks { get; set; }

        [JsonProperty("inline_post_engagement")]
        public string? InlinePostEngagement { get; set; }

        [JsonProperty("instagram_upcoming_event_reminders_set")]
        public string? InstagramUpcomingEventRemindersSet { get; set; }

        [JsonProperty("instant_experience_clicks_to_open")]
        public string? InstantExperienceClicksToOpen { get; set; }

        [JsonProperty("instant_experience_clicks_to_start")]
        public string? InstantExperienceClicksToStart { get; set; }

        [JsonProperty("instant_experience_outbound_clicks")]
        public List<AdsActionStats>? InstantExperienceOutboundClicks { get; set; }

        [JsonProperty("interactive_component_tap")]
        public List<AdsActionStats>? InteractiveComponentTap { get; set; }

        [JsonProperty("labels")]
        public string? Labels { get; set; }

        [JsonProperty("landing_page_view_actions_per_link_click")]
        public string? LandingPageViewActionsPerLinkClick { get; set; }

        [JsonProperty("landing_page_view_per_link_click")]
        public string? LandingPageViewPerLinkClick { get; set; }

        [JsonProperty("landing_page_view_per_purchase_rate")]
        public string? LandingPageViewPerPurchaseRate { get; set; }

        [JsonProperty("link_clicks_per_results")]
        public List<Object>? LinkClicksPerResults { get; set; }

        [JsonProperty("location")]
        public string? Location { get; set; }

        [JsonProperty("marketing_messages_click_rate_benchmark")]
        public string? MarketingMessagesClickRateBenchmark { get; set; }

        [JsonProperty("marketing_messages_cost_per_delivered")]
        public string? MarketingMessagesCostPerDelivered { get; set; }

        [JsonProperty("marketing_messages_cost_per_link_btn_click")]
        public string? MarketingMessagesCostPerLinkBtnClick { get; set; }

        [JsonProperty("marketing_messages_delivered")]
        public string? MarketingMessagesDelivered { get; set; }

        [JsonProperty("marketing_messages_delivery_rate")]
        public string? MarketingMessagesDeliveryRate { get; set; }

        [JsonProperty("marketing_messages_link_btn_click")]
        public string? MarketingMessagesLinkBtnClick { get; set; }

        [JsonProperty("marketing_messages_link_btn_click_rate")]
        public string? MarketingMessagesLinkBtnClickRate { get; set; }

        [JsonProperty("marketing_messages_media_view_rate")]
        public string? MarketingMessagesMediaViewRate { get; set; }

        [JsonProperty("marketing_messages_phone_call_btn_click_rate")]
        public string? MarketingMessagesPhoneCallBtnClickRate { get; set; }

        [JsonProperty("marketing_messages_quick_reply_btn_click")]
        public string? MarketingMessagesQuickReplyBtnClick { get; set; }

        [JsonProperty("marketing_messages_quick_reply_btn_click_rate")]
        public string? MarketingMessagesQuickReplyBtnClickRate { get; set; }

        [JsonProperty("marketing_messages_read")]
        public string? MarketingMessagesRead { get; set; }

        [JsonProperty("marketing_messages_read_rate")]
        public string? MarketingMessagesReadRate { get; set; }

        [JsonProperty("marketing_messages_read_rate_benchmark")]
        public string? MarketingMessagesReadRateBenchmark { get; set; }

        [JsonProperty("marketing_messages_sent")]
        public string? MarketingMessagesSent { get; set; }

        [JsonProperty("marketing_messages_spend")]
        public string? MarketingMessagesSpend { get; set; }

        [JsonProperty("marketing_messages_spend_currency")]
        public string? MarketingMessagesSpendCurrency { get; set; }

        [JsonProperty("marketing_messages_website_add_to_cart")]
        public string? MarketingMessagesWebsiteAddToCart { get; set; }

        [JsonProperty("marketing_messages_website_initiate_checkout")]
        public string? MarketingMessagesWebsiteInitiateCheckout { get; set; }

        [JsonProperty("marketing_messages_website_purchase")]
        public string? MarketingMessagesWebsitePurchase { get; set; }

        [JsonProperty("marketing_messages_website_purchase_values")]
        public string? MarketingMessagesWebsitePurchaseValues { get; set; }

        [JsonProperty("mobile_app_purchase_roas")]
        public List<AdsActionStats>? MobileAppPurchaseRoas { get; set; }

        [JsonProperty("objective")]
        public string? Objective { get; set; }

        [JsonProperty("objective_result_rate")]
        public List<Object>? ObjectiveResultRate { get; set; }

        [JsonProperty("objective_results")]
        public List<Object>? ObjectiveResults { get; set; }

        [JsonProperty("onsite_conversion_messaging_detected_purchase_deduped")]
        public List<AdsActionStats>? OnsiteConversionMessagingDetectedPurchaseDeduped { get; set; }

        [JsonProperty("optimization_goal")]
        public string? OptimizationGoal { get; set; }

        [JsonProperty("outbound_clicks")]
        public List<AdsActionStats>? OutboundClicks { get; set; }

        [JsonProperty("outbound_clicks_ctr")]
        public List<AdsActionStats>? OutboundClicksCtr { get; set; }

        [JsonProperty("place_page_name")]
        public string? PlacePageName { get; set; }

        [JsonProperty("product_group_retailer_id")]
        public string? ProductGroupRetailerId { get; set; }

        [JsonProperty("product_retailer_id")]
        public string? ProductRetailerId { get; set; }

        [JsonProperty("product_views")]
        public string? ProductViews { get; set; }

        [JsonProperty("purchase_per_landing_page_view")]
        public string? PurchasePerLandingPageView { get; set; }

        [JsonProperty("purchase_roas")]
        public List<AdsActionStats>? PurchaseRoas { get; set; }

        [JsonProperty("purchases_per_link_click")]
        public string? PurchasesPerLinkClick { get; set; }

        [JsonProperty("qualifying_question_qualify_answer_rate")]
        public string? QualifyingQuestionQualifyAnswerRate { get; set; }

        [JsonProperty("quality_ranking")]
        public string? QualityRanking { get; set; }

        [JsonProperty("reach")]
        public string? Reach { get; set; }

        [JsonProperty("result_rate")]
        public List<Object>? ResultRate { get; set; }

        [JsonProperty("result_values_performance_indicator")]
        public string? ResultValuesPerformanceIndicator { get; set; }

        [JsonProperty("results")]
        public List<Object>? Results { get; set; }

        [JsonProperty("shops_assisted_purchases")]
        public string? ShopsAssistedPurchases { get; set; }

        [JsonProperty("social_spend")]
        public string? SocialSpend { get; set; }

        [JsonProperty("spend")]
        public string? Spend { get; set; }

        [JsonProperty("total_card_view")]
        public string? TotalCardView { get; set; }

        [JsonProperty("total_postbacks")]
        public string? TotalPostbacks { get; set; }

        [JsonProperty("total_postbacks_detailed")]
        public List<AdsActionStats>? TotalPostbacksDetailed { get; set; }

        [JsonProperty("total_postbacks_detailed_v4")]
        public List<AdsActionStats>? TotalPostbacksDetailedV4 { get; set; }

        [JsonProperty("unique_actions")]
        public List<AdsActionStats>? UniqueActions { get; set; }

        [JsonProperty("unique_clicks")]
        public string? UniqueClicks { get; set; }

        [JsonProperty("unique_conversions")]
        public List<AdsActionStats>? UniqueConversions { get; set; }

        [JsonProperty("unique_ctr")]
        public string? UniqueCtr { get; set; }

        [JsonProperty("unique_inline_link_click_ctr")]
        public string? UniqueInlineLinkClickCtr { get; set; }

        [JsonProperty("unique_inline_link_clicks")]
        public string? UniqueInlineLinkClicks { get; set; }

        [JsonProperty("unique_link_clicks_ctr")]
        public string? UniqueLinkClicksCtr { get; set; }

        [JsonProperty("unique_outbound_clicks")]
        public List<AdsActionStats>? UniqueOutboundClicks { get; set; }

        [JsonProperty("unique_outbound_clicks_ctr")]
        public List<AdsActionStats>? UniqueOutboundClicksCtr { get; set; }

        [JsonProperty("unique_video_continuous_2_sec_watched_actions")]
        public List<AdsActionStats>? UniqueVideoContinuous2SecWatchedActions { get; set; }

        [JsonProperty("unique_video_view_15_sec")]
        public List<AdsActionStats>? UniqueVideoView15Sec { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("video_15_sec_watched_actions")]
        public List<AdsActionStats>? Video15SecWatchedActions { get; set; }

        [JsonProperty("video_30_sec_watched_actions")]
        public List<AdsActionStats>? Video30SecWatchedActions { get; set; }

        [JsonProperty("video_avg_time_watched_actions")]
        public List<AdsActionStats>? VideoAvgTimeWatchedActions { get; set; }

        [JsonProperty("video_continuous_2_sec_watched_actions")]
        public List<AdsActionStats>? VideoContinuous2SecWatchedActions { get; set; }

        [JsonProperty("video_p100_watched_actions")]
        public List<AdsActionStats>? VideoP100WatchedActions { get; set; }

        [JsonProperty("video_p25_watched_actions")]
        public List<AdsActionStats>? VideoP25WatchedActions { get; set; }

        [JsonProperty("video_p50_watched_actions")]
        public List<AdsActionStats>? VideoP50WatchedActions { get; set; }

        [JsonProperty("video_p75_watched_actions")]
        public List<AdsActionStats>? VideoP75WatchedActions { get; set; }

        [JsonProperty("video_p95_watched_actions")]
        public List<AdsActionStats>? VideoP95WatchedActions { get; set; }

        [JsonProperty("video_play_actions")]
        public List<AdsActionStats>? VideoPlayActions { get; set; }

        [JsonProperty("video_play_curve_actions")]
        public List<AdsHistogramStats>? VideoPlayCurveActions { get; set; }

        [JsonProperty("video_play_retention_0_to_15s_actions")]
        public List<AdsHistogramStats>? VideoPlayRetention0To15sActions { get; set; }

        [JsonProperty("video_play_retention_20_to_60s_actions")]
        public List<AdsHistogramStats>? VideoPlayRetention20To60sActions { get; set; }

        [JsonProperty("video_play_retention_graph_actions")]
        public List<AdsHistogramStats>? VideoPlayRetentionGraphActions { get; set; }

        [JsonProperty("video_thruplay_watched_actions")]
        public List<AdsActionStats>? VideoThruplayWatchedActions { get; set; }

        [JsonProperty("video_time_watched_actions")]
        public List<AdsActionStats>? VideoTimeWatchedActions { get; set; }

        [JsonProperty("video_view_per_impression")]
        public List<AdsActionStats>? VideoViewPerImpression { get; set; }

        [JsonProperty("website_ctr")]
        public List<AdsActionStats>? WebsiteCtr { get; set; }

        [JsonProperty("website_purchase_roas")]
        public List<AdsActionStats>? WebsitePurchaseRoas { get; set; }

        [JsonProperty("wish_bid")]
        public string? WishBid { get; set; }

        public AdsInsights()
        {
        }

        public class ActionAttributionWindows
        {
            public const string 1dClick = "1d_click";
            public const string 1dEv = "1d_ev";
            public const string 1dView = "1d_view";
            public const string 28dClick = "28d_click";
            public const string 28dView = "28d_view";
            public const string 28dViewAllConversions = "28d_view_all_conversions";
            public const string 28dViewFirstConversion = "28d_view_first_conversion";
            public const string 7dClick = "7d_click";
            public const string 7dView = "7d_view";
            public const string 7dViewAllConversions = "7d_view_all_conversions";
            public const string 7dViewFirstConversion = "7d_view_first_conversion";
            public const string Dda = "dda";
            public const string Default = "default";
            public const string SkanClick = "skan_click";
            public const string SkanClickSecondPostback = "skan_click_second_postback";
            public const string SkanClickThirdPostback = "skan_click_third_postback";
            public const string SkanView = "skan_view";
            public const string SkanViewSecondPostback = "skan_view_second_postback";
            public const string SkanViewThirdPostback = "skan_view_third_postback";
        }

        public class ActionBreakdowns
        {
            public const string ActionCanvasComponentName = "action_canvas_component_name";
            public const string ActionCarouselCardId = "action_carousel_card_id";
            public const string ActionCarouselCardName = "action_carousel_card_name";
            public const string ActionDestination = "action_destination";
            public const string ActionDevice = "action_device";
            public const string ActionReaction = "action_reaction";
            public const string ActionTargetId = "action_target_id";
            public const string ActionType = "action_type";
            public const string ActionVideoSound = "action_video_sound";
            public const string ActionVideoType = "action_video_type";
            public const string ConversionDestination = "conversion_destination";
            public const string MatchedPersonaId = "matched_persona_id";
            public const string MatchedPersonaName = "matched_persona_name";
            public const string SignalSourceBucket = "signal_source_bucket";
            public const string StandardEventContentType = "standard_event_content_type";
        }

        public class ActionReportTime
        {
            public const string Conversion = "conversion";
            public const string Impression = "impression";
            public const string Lifetime = "lifetime";
            public const string Mixed = "mixed";
        }

        public class Breakdowns
        {
            public const string AdExtensionDomain = "ad_extension_domain";
            public const string AdExtensionUrl = "ad_extension_url";
            public const string AdFormatAsset = "ad_format_asset";
            public const string Age = "age";
            public const string AppId = "app_id";
            public const string BodyAsset = "body_asset";
            public const string BreakdownAdObjective = "breakdown_ad_objective";
            public const string BreakdownReportingAdId = "breakdown_reporting_ad_id";
            public const string CallToActionAsset = "call_to_action_asset";
            public const string CoarseConversionValue = "coarse_conversion_value";
            public const string ComscoreMarket = "comscore_market";
            public const string ConversionDestination = "conversion_destination";
            public const string Country = "country";
            public const string CreativeAutomationAssetId = "creative_automation_asset_id";
            public const string CreativeRelaxationAssetType = "creative_relaxation_asset_type";
            public const string CrmAdvertiserL12TerritoryIds = "crm_advertiser_l12_territory_ids";
            public const string CrmAdvertiserSubverticalId = "crm_advertiser_subvertical_id";
            public const string CrmAdvertiserVerticalId = "crm_advertiser_vertical_id";
            public const string CrmUltAdvertiserId = "crm_ult_advertiser_id";
            public const string DescriptionAsset = "description_asset";
            public const string DevicePlatform = "device_platform";
            public const string Dma = "dma";
            public const string FidelityType = "fidelity_type";
            public const string FlexibleFormatAssetType = "flexible_format_asset_type";
            public const string FrequencyValue = "frequency_value";
            public const string GenAiAssetType = "gen_ai_asset_type";
            public const string Gender = "gender";
            public const string HourlyStatsAggregatedByAdvertiserTimeZone = "hourly_stats_aggregated_by_advertiser_time_zone";
            public const string HourlyStatsAggregatedByAudienceTimeZone = "hourly_stats_aggregated_by_audience_time_zone";
            public const string Hsid = "hsid";
            public const string ImageAsset = "image_asset";
            public const string ImpressionDevice = "impression_device";
            public const string ImpressionViewTimeAdvertiserHourV2 = "impression_view_time_advertiser_hour_v2";
            public const string IsAutoAdvance = "is_auto_advance";
            public const string IsConversionIdModeled = "is_conversion_id_modeled";
            public const string IsRenderedAsDelayedSkipAd = "is_rendered_as_delayed_skip_ad";
            public const string LandingDestination = "landing_destination";
            public const string LinkUrlAsset = "link_url_asset";
            public const string MarketingMessagesBtnName = "marketing_messages_btn_name";
            public const string MdsaLandingDestination = "mdsa_landing_destination";
            public const string MediaAssetUrl = "media_asset_url";
            public const string MediaCreator = "media_creator";
            public const string MediaDestinationUrl = "media_destination_url";
            public const string MediaFormat = "media_format";
            public const string MediaOriginUrl = "media_origin_url";
            public const string MediaTextContent = "media_text_content";
            public const string MediaType = "media_type";
            public const string Mmm = "mmm";
            public const string PlacePageId = "place_page_id";
            public const string PlatformPosition = "platform_position";
            public const string PostbackSequenceIndex = "postback_sequence_index";
            public const string ProductBrandBreakdown = "product_brand_breakdown";
            public const string ProductCategoryBreakdown = "product_category_breakdown";
            public const string ProductCustomLabel0Breakdown = "product_custom_label_0_breakdown";
            public const string ProductCustomLabel1Breakdown = "product_custom_label_1_breakdown";
            public const string ProductCustomLabel2Breakdown = "product_custom_label_2_breakdown";
            public const string ProductCustomLabel3Breakdown = "product_custom_label_3_breakdown";
            public const string ProductCustomLabel4Breakdown = "product_custom_label_4_breakdown";
            public const string ProductGroupContentIdBreakdown = "product_group_content_id_breakdown";
            public const string ProductGroupId = "product_group_id";
            public const string ProductId = "product_id";
            public const string ProductSetIdBreakdown = "product_set_id_breakdown";
            public const string PublisherPlatform = "publisher_platform";
            public const string Redownload = "redownload";
            public const string Region = "region";
            public const string RtaUgcTopic = "rta_ugc_topic";
            public const string RuleSetId = "rule_set_id";
            public const string RuleSetName = "rule_set_name";
            public const string SignalSourceBucket = "signal_source_bucket";
            public const string SkanCampaignId = "skan_campaign_id";
            public const string SkanConversionId = "skan_conversion_id";
            public const string SkanVersion = "skan_version";
            public const string SotAttributionModelType = "sot_attribution_model_type";
            public const string SotAttributionWindow = "sot_attribution_window";
            public const string SotChannel = "sot_channel";
            public const string SotEventType = "sot_event_type";
            public const string SotSource = "sot_source";
            public const string StandardEventContentType = "standard_event_content_type";
            public const string TitleAsset = "title_asset";
            public const string UserPersonaId = "user_persona_id";
            public const string UserPersonaName = "user_persona_name";
            public const string VideoAsset = "video_asset";
        }

        public class DatePreset
        {
            public const string DataMaximum = "data_maximum";
            public const string Last14d = "last_14d";
            public const string Last28d = "last_28d";
            public const string Last30d = "last_30d";
            public const string Last3d = "last_3d";
            public const string Last7d = "last_7d";
            public const string Last90d = "last_90d";
            public const string LastMonth = "last_month";
            public const string LastQuarter = "last_quarter";
            public const string LastWeekMonSun = "last_week_mon_sun";
            public const string LastWeekSunSat = "last_week_sun_sat";
            public const string LastYear = "last_year";
            public const string Maximum = "maximum";
            public const string ThisMonth = "this_month";
            public const string ThisQuarter = "this_quarter";
            public const string ThisWeekMonToday = "this_week_mon_today";
            public const string ThisWeekSunToday = "this_week_sun_today";
            public const string ThisYear = "this_year";
            public const string Today = "today";
            public const string Yesterday = "yesterday";
        }

        public class Level
        {
            public const string Account = "account";
            public const string Ad = "ad";
            public const string Adset = "adset";
            public const string Campaign = "campaign";
        }

        public class SummaryActionBreakdowns
        {
            public const string ActionCanvasComponentName = "action_canvas_component_name";
            public const string ActionCarouselCardId = "action_carousel_card_id";
            public const string ActionCarouselCardName = "action_carousel_card_name";
            public const string ActionDestination = "action_destination";
            public const string ActionDevice = "action_device";
            public const string ActionReaction = "action_reaction";
            public const string ActionTargetId = "action_target_id";
            public const string ActionType = "action_type";
            public const string ActionVideoSound = "action_video_sound";
            public const string ActionVideoType = "action_video_type";
            public const string ConversionDestination = "conversion_destination";
            public const string MatchedPersonaId = "matched_persona_id";
            public const string MatchedPersonaName = "matched_persona_name";
            public const string SignalSourceBucket = "signal_source_bucket";
            public const string StandardEventContentType = "standard_event_content_type";
        }

        public async Task<AdsInsights> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<AdsInsights> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<AdsInsights>();
        }

    }
}
