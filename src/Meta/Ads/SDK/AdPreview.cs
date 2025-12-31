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
    public class AdPreview : APINode
    {
        [JsonProperty("body")]
        public string? Body { get; set; }

        [JsonProperty("transformation_spec")]
        public Object? TransformationSpec { get; set; }

        public AdPreview()
        {
        }

        public class AdFormat
        {
            public const string AudienceNetworkInstreamVideo = "AUDIENCE_NETWORK_INSTREAM_VIDEO";
            public const string AudienceNetworkInstreamVideoMobile = "AUDIENCE_NETWORK_INSTREAM_VIDEO_MOBILE";
            public const string AudienceNetworkOutstreamVideo = "AUDIENCE_NETWORK_OUTSTREAM_VIDEO";
            public const string AudienceNetworkRewardedVideo = "AUDIENCE_NETWORK_REWARDED_VIDEO";
            public const string BizDiscoFeedMobile = "BIZ_DISCO_FEED_MOBILE";
            public const string DesktopFeedStandard = "DESKTOP_FEED_STANDARD";
            public const string FacebookIfuReelsMobile = "FACEBOOK_IFU_REELS_MOBILE";
            public const string FacebookProfileFeedDesktop = "FACEBOOK_PROFILE_FEED_DESKTOP";
            public const string FacebookProfileFeedMobile = "FACEBOOK_PROFILE_FEED_MOBILE";
            public const string FacebookProfileReelsMobile = "FACEBOOK_PROFILE_REELS_MOBILE";
            public const string FacebookReelsBanner = "FACEBOOK_REELS_BANNER";
            public const string FacebookReelsBannerDesktop = "FACEBOOK_REELS_BANNER_DESKTOP";
            public const string FacebookReelsBannerFeedAndroid = "FACEBOOK_REELS_BANNER_FEED_ANDROID";
            public const string FacebookReelsBannerFeedAndroidLarge = "FACEBOOK_REELS_BANNER_FEED_ANDROID_LARGE";
            public const string FacebookReelsBannerFullscreenIos = "FACEBOOK_REELS_BANNER_FULLSCREEN_IOS";
            public const string FacebookReelsBannerFullscreenMobile = "FACEBOOK_REELS_BANNER_FULLSCREEN_MOBILE";
            public const string FacebookReelsMobile = "FACEBOOK_REELS_MOBILE";
            public const string FacebookReelsPostloop = "FACEBOOK_REELS_POSTLOOP";
            public const string FacebookReelsPostloopFeed = "FACEBOOK_REELS_POSTLOOP_FEED";
            public const string FacebookReelsSticker = "FACEBOOK_REELS_STICKER";
            public const string FacebookStoryMobile = "FACEBOOK_STORY_MOBILE";
            public const string FacebookStoryStickerMobile = "FACEBOOK_STORY_STICKER_MOBILE";
            public const string InstagramExploreContextual = "INSTAGRAM_EXPLORE_CONTEXTUAL";
            public const string InstagramExploreGridHome = "INSTAGRAM_EXPLORE_GRID_HOME";
            public const string InstagramExploreImmersive = "INSTAGRAM_EXPLORE_IMMERSIVE";
            public const string InstagramFeedWeb = "INSTAGRAM_FEED_WEB";
            public const string InstagramFeedWebMSite = "INSTAGRAM_FEED_WEB_M_SITE";
            public const string InstagramLeadGenMultiSubmitAds = "INSTAGRAM_LEAD_GEN_MULTI_SUBMIT_ADS";
            public const string InstagramProfileFeed = "INSTAGRAM_PROFILE_FEED";
            public const string InstagramProfileReels = "INSTAGRAM_PROFILE_REELS";
            public const string InstagramReels = "INSTAGRAM_REELS";
            public const string InstagramReelsInstream = "INSTAGRAM_REELS_INSTREAM";
            public const string InstagramReelsOverlay = "INSTAGRAM_REELS_OVERLAY";
            public const string InstagramReelsWeb = "INSTAGRAM_REELS_WEB";
            public const string InstagramReelsWebMSite = "INSTAGRAM_REELS_WEB_M_SITE";
            public const string InstagramSearchChain = "INSTAGRAM_SEARCH_CHAIN";
            public const string InstagramSearchGrid = "INSTAGRAM_SEARCH_GRID";
            public const string InstagramStandard = "INSTAGRAM_STANDARD";
            public const string InstagramStory = "INSTAGRAM_STORY";
            public const string InstagramStoryEffectTray = "INSTAGRAM_STORY_EFFECT_TRAY";
            public const string InstagramStoryWeb = "INSTAGRAM_STORY_WEB";
            public const string InstagramStoryWebMSite = "INSTAGRAM_STORY_WEB_M_SITE";
            public const string InstantArticleRecirculationAd = "INSTANT_ARTICLE_RECIRCULATION_AD";
            public const string InstantArticleStandard = "INSTANT_ARTICLE_STANDARD";
            public const string InstreamBannerDesktop = "INSTREAM_BANNER_DESKTOP";
            public const string InstreamBannerFeedIos = "INSTREAM_BANNER_FEED_IOS";
            public const string InstreamBannerFullscreenIos = "INSTREAM_BANNER_FULLSCREEN_IOS";
            public const string InstreamBannerFullscreenMobile = "INSTREAM_BANNER_FULLSCREEN_MOBILE";
            public const string InstreamBannerImmersiveMobile = "INSTREAM_BANNER_IMMERSIVE_MOBILE";
            public const string InstreamBannerMobile = "INSTREAM_BANNER_MOBILE";
            public const string InstreamVideoDesktop = "INSTREAM_VIDEO_DESKTOP";
            public const string InstreamVideoFullscreenIos = "INSTREAM_VIDEO_FULLSCREEN_IOS";
            public const string InstreamVideoFullscreenMobile = "INSTREAM_VIDEO_FULLSCREEN_MOBILE";
            public const string InstreamVideoImage = "INSTREAM_VIDEO_IMAGE";
            public const string InstreamVideoImmersiveMobile = "INSTREAM_VIDEO_IMMERSIVE_MOBILE";
            public const string InstreamVideoMobile = "INSTREAM_VIDEO_MOBILE";
            public const string JobBrowserDesktop = "JOB_BROWSER_DESKTOP";
            public const string JobBrowserMobile = "JOB_BROWSER_MOBILE";
            public const string MarketplaceMobile = "MARKETPLACE_MOBILE";
            public const string MessengerMobileInboxMedia = "MESSENGER_MOBILE_INBOX_MEDIA";
            public const string MessengerMobileStoryMedia = "MESSENGER_MOBILE_STORY_MEDIA";
            public const string MobileBanner = "MOBILE_BANNER";
            public const string MobileFeedBasic = "MOBILE_FEED_BASIC";
            public const string MobileFeedStandard = "MOBILE_FEED_STANDARD";
            public const string MobileFullwidth = "MOBILE_FULLWIDTH";
            public const string MobileInterstitial = "MOBILE_INTERSTITIAL";
            public const string MobileMediumRectangle = "MOBILE_MEDIUM_RECTANGLE";
            public const string MobileNative = "MOBILE_NATIVE";
            public const string RightColumnStandard = "RIGHT_COLUMN_STANDARD";
            public const string SuggestedVideoDesktop = "SUGGESTED_VIDEO_DESKTOP";
            public const string SuggestedVideoFullscreenMobile = "SUGGESTED_VIDEO_FULLSCREEN_MOBILE";
            public const string SuggestedVideoImmersiveMobile = "SUGGESTED_VIDEO_IMMERSIVE_MOBILE";
            public const string SuggestedVideoMobile = "SUGGESTED_VIDEO_MOBILE";
            public const string WatchFeedHome = "WATCH_FEED_HOME";
            public const string WatchFeedMobile = "WATCH_FEED_MOBILE";
        }

        public class CreativeFeature
        {
            public const string ProductMetadataAutomation = "product_metadata_automation";
            public const string ProfileCard = "profile_card";
            public const string StandardEnhancementsCatalog = "standard_enhancements_catalog";
            public const string TextOverlayTranslation = "text_overlay_translation";
        }

        public class RenderType
        {
            public const string Fallback = "FALLBACK";
        }

        public async Task<AdPreview> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<AdPreview> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<AdPreview>();
        }

    }
}
