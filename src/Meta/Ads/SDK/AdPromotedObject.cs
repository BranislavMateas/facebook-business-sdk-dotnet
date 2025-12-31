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
    public class AdPromotedObject : APINode
    {
        [JsonProperty("anchor_event_config")]
        public string? AnchorEventConfig { get; set; }

        [JsonProperty("application_id")]
        public string? ApplicationId { get; set; }

        [JsonProperty("boosted_product_set_id")]
        public string? BoostedProductSetId { get; set; }

        [JsonProperty("conversion_goal_id")]
        public string? ConversionGoalId { get; set; }

        [JsonProperty("custom_conversion_id")]
        public string? CustomConversionId { get; set; }

        [JsonProperty("custom_event_str")]
        public string? CustomEventStr { get; set; }

        [JsonProperty("custom_event_type")]
        public CustomEventType? CustomEventType { get; set; }

        [JsonProperty("dataset_split_id")]
        public string? DatasetSplitId { get; set; }

        [JsonProperty("dataset_split_ids")]
        public List<string>? DatasetSplitIds { get; set; }

        [JsonProperty("event_id")]
        public string? EventId { get; set; }

        [JsonProperty("full_funnel_objective")]
        public FullFunnelObjective? FullFunnelObjective { get; set; }

        [JsonProperty("fundraiser_campaign_id")]
        public string? FundraiserCampaignId { get; set; }

        [JsonProperty("lead_ads_custom_event_str")]
        public string? LeadAdsCustomEventStr { get; set; }

        [JsonProperty("lead_ads_custom_event_type")]
        public LeadAdsCustomEventType? LeadAdsCustomEventType { get; set; }

        [JsonProperty("lead_ads_form_event_source_type")]
        public string? LeadAdsFormEventSourceType { get; set; }

        [JsonProperty("lead_ads_offsite_conversion_type")]
        public string? LeadAdsOffsiteConversionType { get; set; }

        [JsonProperty("lead_ads_selected_pixel_id")]
        public string? LeadAdsSelectedPixelId { get; set; }

        [JsonProperty("mcme_conversion_id")]
        public string? McmeConversionId { get; set; }

        [JsonProperty("multi_event_product")]
        public string? MultiEventProduct { get; set; }

        [JsonProperty("object_store_url")]
        public string? ObjectStoreUrl { get; set; }

        [JsonProperty("object_store_urls")]
        public List<string>? ObjectStoreUrls { get; set; }

        [JsonProperty("offer_id")]
        public string? OfferId { get; set; }

        [JsonProperty("offline_conversion_data_set_id")]
        public string? OfflineConversionDataSetId { get; set; }

        [JsonProperty("offsite_conversion_event_id")]
        public string? OffsiteConversionEventId { get; set; }

        [JsonProperty("omnichannel_object")]
        public Object? OmnichannelObject { get; set; }

        [JsonProperty("page_id")]
        public string? PageId { get; set; }

        [JsonProperty("passback_application_id")]
        public string? PassbackApplicationId { get; set; }

        [JsonProperty("passback_pixel_id")]
        public string? PassbackPixelId { get; set; }

        [JsonProperty("pixel_aggregation_rule")]
        public string? PixelAggregationRule { get; set; }

        [JsonProperty("pixel_id")]
        public string? PixelId { get; set; }

        [JsonProperty("pixel_rule")]
        public string? PixelRule { get; set; }

        [JsonProperty("place_page_set")]
        public AdPlacePageSet? PlacePageSet { get; set; }

        [JsonProperty("place_page_set_id")]
        public string? PlacePageSetId { get; set; }

        [JsonProperty("product_catalog_id")]
        public string? ProductCatalogId { get; set; }

        [JsonProperty("product_item_id")]
        public string? ProductItemId { get; set; }

        [JsonProperty("product_set")]
        public ProductSet? ProductSet { get; set; }

        [JsonProperty("product_set_id")]
        public string? ProductSetId { get; set; }

        [JsonProperty("product_set_optimization")]
        public string? ProductSetOptimization { get; set; }

        [JsonProperty("retention_days")]
        public string? RetentionDays { get; set; }

        [JsonProperty("value_semantic_type")]
        public string? ValueSemanticType { get; set; }

        [JsonProperty("variation")]
        public string? Variation { get; set; }

        [JsonProperty("whats_app_business_phone_number_id")]
        public string? WhatsAppBusinessPhoneNumberId { get; set; }

        [JsonProperty("whatsapp_phone_number")]
        public string? WhatsappPhoneNumber { get; set; }

        public AdPromotedObject()
        {
        }

        public class CustomEventType
        {
            public const string AchievementUnlocked = "ACHIEVEMENT_UNLOCKED";
            public const string AddPaymentInfo = "ADD_PAYMENT_INFO";
            public const string AddToCart = "ADD_TO_CART";
            public const string AddToWishlist = "ADD_TO_WISHLIST";
            public const string AdImpression = "AD_IMPRESSION";
            public const string CompleteRegistration = "COMPLETE_REGISTRATION";
            public const string Contact = "CONTACT";
            public const string ContentView = "CONTENT_VIEW";
            public const string CustomizeProduct = "CUSTOMIZE_PRODUCT";
            public const string D2Retention = "D2_RETENTION";
            public const string D7Retention = "D7_RETENTION";
            public const string Donate = "DONATE";
            public const string FindLocation = "FIND_LOCATION";
            public const string InitiatedCheckout = "INITIATED_CHECKOUT";
            public const string Lead = "LEAD";
            public const string LevelAchieved = "LEVEL_ACHIEVED";
            public const string ListingInteraction = "LISTING_INTERACTION";
            public const string MessagingConversationStarted7d = "MESSAGING_CONVERSATION_STARTED_7D";
            public const string Other = "OTHER";
            public const string Purchase = "PURCHASE";
            public const string Rate = "RATE";
            public const string Schedule = "SCHEDULE";
            public const string Search = "SEARCH";
            public const string ServiceBookingRequest = "SERVICE_BOOKING_REQUEST";
            public const string SpentCredits = "SPENT_CREDITS";
            public const string StartTrial = "START_TRIAL";
            public const string SubmitApplication = "SUBMIT_APPLICATION";
            public const string Subscribe = "SUBSCRIBE";
            public const string TutorialCompletion = "TUTORIAL_COMPLETION";
        }

        public class FullFunnelObjective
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

        public class LeadAdsCustomEventType
        {
            public const string AchievementUnlocked = "ACHIEVEMENT_UNLOCKED";
            public const string AddPaymentInfo = "ADD_PAYMENT_INFO";
            public const string AddToCart = "ADD_TO_CART";
            public const string AddToWishlist = "ADD_TO_WISHLIST";
            public const string AdImpression = "AD_IMPRESSION";
            public const string CompleteRegistration = "COMPLETE_REGISTRATION";
            public const string Contact = "CONTACT";
            public const string ContentView = "CONTENT_VIEW";
            public const string CustomizeProduct = "CUSTOMIZE_PRODUCT";
            public const string D2Retention = "D2_RETENTION";
            public const string D7Retention = "D7_RETENTION";
            public const string Donate = "DONATE";
            public const string FindLocation = "FIND_LOCATION";
            public const string InitiatedCheckout = "INITIATED_CHECKOUT";
            public const string Lead = "LEAD";
            public const string LevelAchieved = "LEVEL_ACHIEVED";
            public const string ListingInteraction = "LISTING_INTERACTION";
            public const string MessagingConversationStarted7d = "MESSAGING_CONVERSATION_STARTED_7D";
            public const string Other = "OTHER";
            public const string Purchase = "PURCHASE";
            public const string Rate = "RATE";
            public const string Schedule = "SCHEDULE";
            public const string Search = "SEARCH";
            public const string ServiceBookingRequest = "SERVICE_BOOKING_REQUEST";
            public const string SpentCredits = "SPENT_CREDITS";
            public const string StartTrial = "START_TRIAL";
            public const string SubmitApplication = "SUBMIT_APPLICATION";
            public const string Subscribe = "SUBSCRIBE";
            public const string TutorialCompletion = "TUTORIAL_COMPLETION";
        }

    }
}
