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
    public class AdReportRun : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("async_percent_completion")]
        public long? AsyncPercentCompletion { get; set; }

        [JsonProperty("async_report_url")]
        public string? AsyncReportUrl { get; set; }

        [JsonProperty("async_status")]
        public string? AsyncStatus { get; set; }

        [JsonProperty("date_start")]
        public string? DateStart { get; set; }

        [JsonProperty("date_stop")]
        public string? DateStop { get; set; }

        [JsonProperty("emails")]
        public List<string>? Emails { get; set; }

        [JsonProperty("error_code")]
        public long? ErrorCode { get; set; }

        [JsonProperty("friendly_name")]
        public string? FriendlyName { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_async_export")]
        public long? IsAsyncExport { get; set; }

        [JsonProperty("is_bookmarked")]
        public bool? IsBookmarked { get; set; }

        [JsonProperty("is_running")]
        public bool? IsRunning { get; set; }

        [JsonProperty("schedule_id")]
        public string? ScheduleId { get; set; }

        [JsonProperty("time_completed")]
        public long? TimeCompleted { get; set; }

        [JsonProperty("time_ref")]
        public long? TimeRef { get; set; }

        public AdReportRun()
        {
        }

        public AdReportRun(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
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

        public async Task<AdReportRun> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "insights";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).GetInsightsAsyncAsync(fields, parameters);
        }

    }
}
