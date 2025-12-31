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
    public class CustomAudienceDataSource : APINode
    {
        [JsonProperty("creation_params")]
        public string? CreationParams { get; set; }

        [JsonProperty("sub_type")]
        public SubType? SubType { get; set; }

        [JsonProperty("type")]
        public Type? Type { get; set; }

        public CustomAudienceDataSource()
        {
        }

        public class SubType
        {
            public const string AdCampaign = "AD_CAMPAIGN";
            public const string Anything = "ANYTHING";
            public const string AppUsers = "APP_USERS";
            public const string ArEffectsEvents = "AR_EFFECTS_EVENTS";
            public const string ArExperienceEvents = "AR_EXPERIENCE_EVENTS";
            public const string CampaignConversions = "CAMPAIGN_CONVERSIONS";
            public const string CombinationCustomAudienceUsers = "COMBINATION_CUSTOM_AUDIENCE_USERS";
            public const string ConstantContactsEmailHashes = "CONSTANT_CONTACTS_EMAIL_HASHES";
            public const string ContactImporter = "CONTACT_IMPORTER";
            public const string ConversionPixelHits = "CONVERSION_PIXEL_HITS";
            public const string CopyPasteEmailHashes = "COPY_PASTE_EMAIL_HASHES";
            public const string CustomAudienceUsers = "CUSTOM_AUDIENCE_USERS";
            public const string CustomDataTargeting = "CUSTOM_DATA_TARGETING";
            public const string DataFile = "DATA_FILE";
            public const string DynamicRule = "DYNAMIC_RULE";
            public const string EngagementEventUsers = "ENGAGEMENT_EVENT_USERS";
            public const string ExpandedAudience = "EXPANDED_AUDIENCE";
            public const string ExternalIds = "EXTERNAL_IDS";
            public const string ExternalIdsMix = "EXTERNAL_IDS_MIX";
            public const string FacebookWifiEvents = "FACEBOOK_WIFI_EVENTS";
            public const string FbEventSignals = "FB_EVENT_SIGNALS";
            public const string FbPixelHits = "FB_PIXEL_HITS";
            public const string GroupEvents = "GROUP_EVENTS";
            public const string Hashes = "HASHES";
            public const string HashesOrUserIds = "HASHES_OR_USER_IDS";
            public const string HouseholdExpansion = "HOUSEHOLD_EXPANSION";
            public const string IgBusinessEvents = "IG_BUSINESS_EVENTS";
            public const string IgPromotedPost = "IG_PROMOTED_POST";
            public const string InstantArticleEvents = "INSTANT_ARTICLE_EVENTS";
            public const string LookalikePlatform = "LOOKALIKE_PLATFORM";
            public const string MailChimpEmailHashes = "MAIL_CHIMP_EMAIL_HASHES";
            public const string MarketplaceListings = "MARKETPLACE_LISTINGS";
            public const string MessengerOnsiteSubscription = "MESSENGER_ONSITE_SUBSCRIPTION";
            public const string MobileAdvertiserIds = "MOBILE_ADVERTISER_IDS";
            public const string MobileAppCombinationEvents = "MOBILE_APP_COMBINATION_EVENTS";
            public const string MobileAppCustomAudienceUsers = "MOBILE_APP_CUSTOM_AUDIENCE_USERS";
            public const string MobileAppEvents = "MOBILE_APP_EVENTS";
            public const string MulticountryCombination = "MULTICOUNTRY_COMBINATION";
            public const string MultiDataEvents = "MULTI_DATA_EVENTS";
            public const string MultiEventSource = "MULTI_EVENT_SOURCE";
            public const string MultiHashes = "MULTI_HASHES";
            public const string Nothing = "NOTHING";
            public const string OfflineEventUsers = "OFFLINE_EVENT_USERS";
            public const string PageFans = "PAGE_FANS";
            public const string PageSmartAudience = "PAGE_SMART_AUDIENCE";
            public const string PartnerCategoryUsers = "PARTNER_CATEGORY_USERS";
            public const string PlaceVisits = "PLACE_VISITS";
            public const string Platform = "PLATFORM";
            public const string PlatformUsers = "PLATFORM_USERS";
            public const string SeedList = "SEED_LIST";
            public const string SignalSource = "SIGNAL_SOURCE";
            public const string SmartAudience = "SMART_AUDIENCE";
            public const string StoreVisitEvents = "STORE_VISIT_EVENTS";
            public const string SubscriberList = "SUBSCRIBER_LIST";
            public const string SExpr = "S_EXPR";
            public const string Tokens = "TOKENS";
            public const string UserIds = "USER_IDS";
            public const string VideoEvents = "VIDEO_EVENTS";
            public const string VideoEventUsers = "VIDEO_EVENT_USERS";
            public const string WebPixelCombinationEvents = "WEB_PIXEL_COMBINATION_EVENTS";
            public const string WebPixelHits = "WEB_PIXEL_HITS";
            public const string WebPixelHitsCustomAudienceUsers = "WEB_PIXEL_HITS_CUSTOM_AUDIENCE_USERS";
            public const string WhatsappSubscriberPool = "WHATSAPP_SUBSCRIBER_POOL";
        }

        public class Type
        {
            public const string ContactImporter = "CONTACT_IMPORTER";
            public const string CopyPaste = "COPY_PASTE";
            public const string EventBased = "EVENT_BASED";
            public const string FileImported = "FILE_IMPORTED";
            public const string HouseholdAudience = "HOUSEHOLD_AUDIENCE";
            public const string SeedBased = "SEED_BASED";
            public const string ThirdPartyImported = "THIRD_PARTY_IMPORTED";
            public const string Unknown = "UNKNOWN";
        }

    }
}
