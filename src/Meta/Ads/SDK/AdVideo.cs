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
    public class AdVideo : APINode
    {
        [JsonProperty("ad_breaks")]
        public List<long>? AdBreaks { get; set; }

        [JsonProperty("admin_creator")]
        public User? AdminCreator { get; set; }

        [JsonProperty("audio_isrc")]
        public AudioIsrc? AudioIsrc { get; set; }

        [JsonProperty("backdated_time")]
        public string? BackdatedTime { get; set; }

        [JsonProperty("backdated_time_granularity")]
        public string? BackdatedTimeGranularity { get; set; }

        [JsonProperty("boost_eligibility_info")]
        public Object? BoostEligibilityInfo { get; set; }

        [JsonProperty("content_category")]
        public string? ContentCategory { get; set; }

        [JsonProperty("content_tags")]
        public List<string>? ContentTags { get; set; }

        [JsonProperty("copyright")]
        public VideoCopyright? Copyright { get; set; }

        [JsonProperty("copyright_check_information")]
        public Object? CopyrightCheckInformation { get; set; }

        [JsonProperty("copyright_monitoring_status")]
        public string? CopyrightMonitoringStatus { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("custom_labels")]
        public List<string>? CustomLabels { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("embed_html")]
        public Object? EmbedHtml { get; set; }

        [JsonProperty("embeddable")]
        public bool? Embeddable { get; set; }

        [JsonProperty("event")]
        public Event? Event { get; set; }

        [JsonProperty("expiration")]
        public Object? Expiration { get; set; }

        [JsonProperty("format")]
        public List<Object>? Format { get; set; }

        [JsonProperty("from")]
        public Object? From { get; set; }

        [JsonProperty("icon")]
        public string? Icon { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_crosspost_video")]
        public bool? IsCrosspostVideo { get; set; }

        [JsonProperty("is_crossposting_eligible")]
        public bool? IsCrosspostingEligible { get; set; }

        [JsonProperty("is_episode")]
        public bool? IsEpisode { get; set; }

        [JsonProperty("is_instagram_eligible")]
        public bool? IsInstagramEligible { get; set; }

        [JsonProperty("is_reference_only")]
        public bool? IsReferenceOnly { get; set; }

        [JsonProperty("length")]
        public double? Length { get; set; }

        [JsonProperty("live_audience_count")]
        public long? LiveAudienceCount { get; set; }

        [JsonProperty("live_status")]
        public string? LiveStatus { get; set; }

        [JsonProperty("music_video_copyright")]
        public MusicVideoCopyright? MusicVideoCopyright { get; set; }

        [JsonProperty("permalink_url")]
        public string? PermalinkUrl { get; set; }

        [JsonProperty("picture")]
        public string? Picture { get; set; }

        [JsonProperty("place")]
        public Place? Place { get; set; }

        [JsonProperty("post_id")]
        public string? PostId { get; set; }

        [JsonProperty("post_views")]
        public long? PostViews { get; set; }

        [JsonProperty("premiere_living_room_status")]
        public string? PremiereLivingRoomStatus { get; set; }

        [JsonProperty("privacy")]
        public Privacy? Privacy { get; set; }

        [JsonProperty("published")]
        public bool? Published { get; set; }

        [JsonProperty("scheduled_publish_time")]
        public string? ScheduledPublishTime { get; set; }

        [JsonProperty("season")]
        public VideoList? Season { get; set; }

        [JsonProperty("source")]
        public string? Source { get; set; }

        [JsonProperty("spherical")]
        public bool? Spherical { get; set; }

        [JsonProperty("status")]
        public VideoStatus? Status { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("universal_video_id")]
        public string? UniversalVideoId { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("views")]
        public long? Views { get; set; }

        [JsonIgnore]
        public string? Filename { get; set; }

        public AdVideo()
        {
        }

        public AdVideo(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class ContainerType
        {
            public const string AcoVideoVariation = "ACO_VIDEO_VARIATION";
            public const string AdsAiGenerated = "ADS_AI_GENERATED";
            public const string AdBreakPreview = "AD_BREAK_PREVIEW";
            public const string AdDerivative = "AD_DERIVATIVE";
            public const string AdLibraryWatermark = "AD_LIBRARY_WATERMARK";
            public const string AlbumMultimediaPost = "ALBUM_MULTIMEDIA_POST";
            public const string AlohaSuperframe = "ALOHA_SUPERFRAME";
            public const string AppRereviewScreencast = "APP_REREVIEW_SCREENCAST";
            public const string AppReviewScreencast = "APP_REVIEW_SCREENCAST";
            public const string AssetManager = "ASSET_MANAGER";
            public const string AtlasVideo = "ATLAS_VIDEO";
            public const string AudioBroadcast = "AUDIO_BROADCAST";
            public const string AudioComment = "AUDIO_COMMENT";
            public const string Broadcast = "BROADCAST";
            public const string Canvas = "CANVAS";
            public const string CmsMediaManager = "CMS_MEDIA_MANAGER";
            public const string ContainedPostAttachment = "CONTAINED_POST_ATTACHMENT";
            public const string ContainedPostAudioBroadcast = "CONTAINED_POST_AUDIO_BROADCAST";
            public const string ContainedPostCopyrightReferenceBroadcast = "CONTAINED_POST_COPYRIGHT_REFERENCE_BROADCAST";
            public const string CopyrightReferenceBroadcast = "COPYRIGHT_REFERENCE_BROADCAST";
            public const string CopyrightReferenceIgXpostVideo = "COPYRIGHT_REFERENCE_IG_XPOST_VIDEO";
            public const string CopyrightReferenceVideo = "COPYRIGHT_REFERENCE_VIDEO";
            public const string CreationMlPrecreation = "CREATION_ML_PRECREATION";
            public const string CreatorFanChallenge = "CREATOR_FAN_CHALLENGE";
            public const string CreatorStorefrontPersonalizedVideo = "CREATOR_STOREFRONT_PERSONALIZED_VIDEO";
            public const string CreatorStorefrontPromotionalVideo = "CREATOR_STOREFRONT_PROMOTIONAL_VIDEO";
            public const string DatagenixVideo = "DATAGENIX_VIDEO";
            public const string DcoAdAssetFeed = "DCO_AD_ASSET_FEED";
            public const string DcoAutogenVideo = "DCO_AUTOGEN_VIDEO";
            public const string DcoTrimmedVideo = "DCO_TRIMMED_VIDEO";
            public const string DimSum = "DIM_SUM";
            public const string DirectedPostAttachment = "DIRECTED_POST_ATTACHMENT";
            public const string DirectInbox = "DIRECT_INBOX";
            public const string DoubleProdExperiment = "DOUBLE_PROD_EXPERIMENT";
            public const string DropsShoppingEventPage = "DROPS_SHOPPING_EVENT_PAGE";
            public const string DynamicItemVideo = "DYNAMIC_ITEM_VIDEO";
            public const string DynamicTemplateVideo = "DYNAMIC_TEMPLATE_VIDEO";
            public const string EventCoverVideo = "EVENT_COVER_VIDEO";
            public const string EventTour = "EVENT_TOUR";
            public const string FacecastDvr = "FACECAST_DVR";
            public const string FbAvatarAnimatedSatp = "FB_AVATAR_ANIMATED_SATP";
            public const string FbCollectibleVideo = "FB_COLLECTIBLE_VIDEO";
            public const string FbShorts = "FB_SHORTS";
            public const string FbShortsContentRemixable = "FB_SHORTS_CONTENT_REMIXABLE";
            public const string FbShortsGroupPost = "FB_SHORTS_GROUP_POST";
            public const string FbShortsLinkedProduct = "FB_SHORTS_LINKED_PRODUCT";
            public const string FbShortsPmvPost = "FB_SHORTS_PMV_POST";
            public const string FbShortsPost = "FB_SHORTS_POST";
            public const string FbShortsRemixPost = "FB_SHORTS_REMIX_POST";
            public const string FundraiserCoverVideo = "FUNDRAISER_COVER_VIDEO";
            public const string GameClip = "GAME_CLIP";
            public const string GifToVideo = "GIF_TO_VIDEO";
            public const string GoodwillAnniversaryDeprecated = "GOODWILL_ANNIVERSARY_DEPRECATED";
            public const string GoodwillAnniversaryPromotionDeprecated = "GOODWILL_ANNIVERSARY_PROMOTION_DEPRECATED";
            public const string GoodwillVideoContainedShare = "GOODWILL_VIDEO_CONTAINED_SHARE";
            public const string GoodwillVideoPromotion = "GOODWILL_VIDEO_PROMOTION";
            public const string GoodwillVideoShare = "GOODWILL_VIDEO_SHARE";
            public const string GoodwillVideoTokenRequired = "GOODWILL_VIDEO_TOKEN_REQUIRED";
            public const string GroupPost = "GROUP_POST";
            public const string HeuristicClusterVideo = "HEURISTIC_CLUSTER_VIDEO";
            public const string HighlightClipVideo = "HIGHLIGHT_CLIP_VIDEO";
            public const string HorizonWorldsTv = "HORIZON_WORLDS_TV";
            public const string HuddleBroadcast = "HUDDLE_BROADCAST";
            public const string IgReelsXpv = "IG_REELS_XPV";
            public const string InspirationVideo = "INSPIRATION_VIDEO";
            public const string InstagramVideoCopy = "INSTAGRAM_VIDEO_COPY";
            public const string InstantApplicationPreview = "INSTANT_APPLICATION_PREVIEW";
            public const string InstantArticle = "INSTANT_ARTICLE";
            public const string IssueModule = "ISSUE_MODULE";
            public const string Learn = "LEARN";
            public const string Legacy = "LEGACY";
            public const string LegacyContainedPostBroadcast = "LEGACY_CONTAINED_POST_BROADCAST";
            public const string LiveAudioRoomBroadcast = "LIVE_AUDIO_ROOM_BROADCAST";
            public const string LiveClipPreview = "LIVE_CLIP_PREVIEW";
            public const string LiveClipWorkchat = "LIVE_CLIP_WORKCHAT";
            public const string LiveCreativeKitVideo = "LIVE_CREATIVE_KIT_VIDEO";
            public const string LivePhoto = "LIVE_PHOTO";
            public const string LookNowDeprecated = "LOOK_NOW_DEPRECATED";
            public const string MarketplaceListingVideo = "MARKETPLACE_LISTING_VIDEO";
            public const string MarketplacePreRecordedVideo = "MARKETPLACE_PRE_RECORDED_VIDEO";
            public const string MomentsVideo = "MOMENTS_VIDEO";
            public const string MusicClip = "MUSIC_CLIP";
            public const string MusicClipInComment = "MUSIC_CLIP_IN_COMMENT";
            public const string MusicClipInLightweightStatus = "MUSIC_CLIP_IN_LIGHTWEIGHT_STATUS";
            public const string MusicClipInMaplePost = "MUSIC_CLIP_IN_MAPLE_POST";
            public const string MusicClipInMsgrNote = "MUSIC_CLIP_IN_MSGR_NOTE";
            public const string MusicClipInPollOption = "MUSIC_CLIP_IN_POLL_OPTION";
            public const string MusicClipOnDatingProfile = "MUSIC_CLIP_ON_DATING_PROFILE";
            public const string NeoAsyncGameVideo = "NEO_ASYNC_GAME_VIDEO";
            public const string NewContainedPostBroadcast = "NEW_CONTAINED_POST_BROADCAST";
            public const string NoStory = "NO_STORY";
            public const string OculusCreatorPortal = "OCULUS_CREATOR_PORTAL";
            public const string OculusVenuesBroadcast = "OCULUS_VENUES_BROADCAST";
            public const string OriginalitySelfAdvocacy = "ORIGINALITY_SELF_ADVOCACY";
            public const string PagesCoverVideo = "PAGES_COVER_VIDEO";
            public const string PageReviewScreencast = "PAGE_REVIEW_SCREENCAST";
            public const string PageSlideshowVideo = "PAGE_SLIDESHOW_VIDEO";
            public const string PaidContentPreview = "PAID_CONTENT_PREVIEW";
            public const string PaidContentVideo = "PAID_CONTENT_VIDEO";
            public const string PaidContentVideoPost = "PAID_CONTENT_VIDEO__POST";
            public const string Pixelcloud = "PIXELCLOUD";
            public const string PodcastHighlight = "PODCAST_HIGHLIGHT";
            public const string PodcastMlPreview = "PODCAST_ML_PREVIEW";
            public const string PodcastMlPreviewNoNewsfeedStory = "PODCAST_ML_PREVIEW_NO_NEWSFEED_STORY";
            public const string PodcastRss = "PODCAST_RSS";
            public const string PodcastRssEphemeral = "PODCAST_RSS_EPHEMERAL";
            public const string PodcastRssNoNewsfeedStory = "PODCAST_RSS_NO_NEWSFEED_STORY";
            public const string PodcastVoices = "PODCAST_VOICES";
            public const string PodcastVoicesNoNewsfeedStory = "PODCAST_VOICES_NO_NEWSFEED_STORY";
            public const string PremiereSource = "PREMIERE_SOURCE";
            public const string PremiumMusicVideoClip = "PREMIUM_MUSIC_VIDEO_CLIP";
            public const string PremiumMusicVideoCroppedClip = "PREMIUM_MUSIC_VIDEO_CROPPED_CLIP";
            public const string PremiumMusicVideoNoNewsfeedStory = "PREMIUM_MUSIC_VIDEO_NO_NEWSFEED_STORY";
            public const string PremiumMusicVideoWithNewsfeedStory = "PREMIUM_MUSIC_VIDEO_WITH_NEWSFEED_STORY";
            public const string PrivateGalleryVideo = "PRIVATE_GALLERY_VIDEO";
            public const string ProductVideo = "PRODUCT_VIDEO";
            public const string ProfileCoverVideo = "PROFILE_COVER_VIDEO";
            public const string ProfileIntroCard = "PROFILE_INTRO_CARD";
            public const string ProfileVideo = "PROFILE_VIDEO";
            public const string Proton = "PROTON";
            public const string QuickClipWorkplacePost = "QUICK_CLIP_WORKPLACE_POST";
            public const string QuickPromotion = "QUICK_PROMOTION";
            public const string ReplaceVideo = "REPLACE_VIDEO";
            public const string ShowreelNativeDummyVideo = "SHOWREEL_NATIVE_DUMMY_VIDEO";
            public const string SlideshowAnimoto = "SLIDESHOW_ANIMOTO";
            public const string SlideshowShakr = "SLIDESHOW_SHAKR";
            public const string SlideshowVariationVideo = "SLIDESHOW_VARIATION_VIDEO";
            public const string SoundPlatformStream = "SOUND_PLATFORM_STREAM";
            public const string SrtAttachment = "SRT_ATTACHMENT";
            public const string StoriesVideo = "STORIES_VIDEO";
            public const string Storyline = "STORYLINE";
            public const string StorylineWithExternalMusic = "STORYLINE_WITH_EXTERNAL_MUSIC";
            public const string StoryArchiveVideo = "STORY_ARCHIVE_VIDEO";
            public const string StoryCardTemplate = "STORY_CARD_TEMPLATE";
            public const string StreamHighlightsVideo = "STREAM_HIGHLIGHTS_VIDEO";
            public const string TarotDigest = "TAROT_DIGEST";
            public const string Temporary = "TEMPORARY";
            public const string TemporaryUnlisted = "TEMPORARY_UNLISTED";
            public const string TempVideoCopyrightScan = "TEMP_VIDEO_COPYRIGHT_SCAN";
            public const string Unlisted = "UNLISTED";
            public const string UnlistedOculus = "UNLISTED_OCULUS";
            public const string VideoComment = "VIDEO_COMMENT";
            public const string VideoCompositionVariation = "VIDEO_COMPOSITION_VARIATION";
            public const string VideoCreativeEditorAutogenAdVideo = "VIDEO_CREATIVE_EDITOR_AUTOGEN_AD_VIDEO";
            public const string VideoSuperres = "VIDEO_SUPERRES";
            public const string VuGeneratedVideo = "VU_GENERATED_VIDEO";
            public const string Woodhenge = "WOODHENGE";
            public const string WorkKnowledgeVideo = "WORK_KNOWLEDGE_VIDEO";
            public const string YourDay = "YOUR_DAY";
        }

        public class ContentCategory
        {
            public const string BeautyFashion = "BEAUTY_FASHION";
            public const string Business = "BUSINESS";
            public const string CarsTrucks = "CARS_TRUCKS";
            public const string Comedy = "COMEDY";
            public const string CuteAnimals = "CUTE_ANIMALS";
            public const string Entertainment = "ENTERTAINMENT";
            public const string Family = "FAMILY";
            public const string FoodHealth = "FOOD_HEALTH";
            public const string Home = "HOME";
            public const string Lifestyle = "LIFESTYLE";
            public const string Music = "MUSIC";
            public const string News = "NEWS";
            public const string Other = "OTHER";
            public const string Politics = "POLITICS";
            public const string Science = "SCIENCE";
            public const string Sports = "SPORTS";
            public const string Technology = "TECHNOLOGY";
            public const string VideoGaming = "VIDEO_GAMING";
        }

        public class Formatting
        {
            public const string Markdown = "MARKDOWN";
            public const string Plaintext = "PLAINTEXT";
        }

        public class OriginalProjectionType
        {
            public const string Cubemap = "cubemap";
            public const string Equirectangular = "equirectangular";
            public const string HalfEquirectangular = "half_equirectangular";
        }

        public class SwapMode
        {
            public const string Replace = "replace";
        }

        public class UnpublishedContentType
        {
            public const string AdsPost = "ADS_POST";
            public const string Draft = "DRAFT";
            public const string InlineCreated = "INLINE_CREATED";
            public const string Published = "PUBLISHED";
            public const string ReviewableBrandedContent = "REVIEWABLE_BRANDED_CONTENT";
            public const string Scheduled = "SCHEDULED";
            public const string ScheduledRecurring = "SCHEDULED_RECURRING";
        }

        public class UploadPhase
        {
            public const string Cancel = "cancel";
            public const string Finish = "finish";
            public const string Start = "start";
            public const string Transfer = "transfer";
        }

        public class VideoState
        {
            public const string Draft = "DRAFT";
            public const string Published = "PUBLISHED";
            public const string Scheduled = "SCHEDULED";
        }

        public class ValidationAdPlacements
        {
            public const string AudienceNetworkInstreamVideo = "AUDIENCE_NETWORK_INSTREAM_VIDEO";
            public const string AudienceNetworkInstreamVideoMobile = "AUDIENCE_NETWORK_INSTREAM_VIDEO_MOBILE";
            public const string AudienceNetworkRewardedVideo = "AUDIENCE_NETWORK_REWARDED_VIDEO";
            public const string DesktopFeedStandard = "DESKTOP_FEED_STANDARD";
            public const string FacebookStoryMobile = "FACEBOOK_STORY_MOBILE";
            public const string FacebookStoryStickerMobile = "FACEBOOK_STORY_STICKER_MOBILE";
            public const string InstagramStandard = "INSTAGRAM_STANDARD";
            public const string InstagramStory = "INSTAGRAM_STORY";
            public const string InstantArticleStandard = "INSTANT_ARTICLE_STANDARD";
            public const string InstreamBannerDesktop = "INSTREAM_BANNER_DESKTOP";
            public const string InstreamBannerMobile = "INSTREAM_BANNER_MOBILE";
            public const string InstreamVideoDesktop = "INSTREAM_VIDEO_DESKTOP";
            public const string InstreamVideoImage = "INSTREAM_VIDEO_IMAGE";
            public const string InstreamVideoMobile = "INSTREAM_VIDEO_MOBILE";
            public const string MessengerMobileInboxMedia = "MESSENGER_MOBILE_INBOX_MEDIA";
            public const string MessengerMobileStoryMedia = "MESSENGER_MOBILE_STORY_MEDIA";
            public const string MobileFeedStandard = "MOBILE_FEED_STANDARD";
            public const string MobileFullwidth = "MOBILE_FULLWIDTH";
            public const string MobileInterstitial = "MOBILE_INTERSTITIAL";
            public const string MobileMediumRectangle = "MOBILE_MEDIUM_RECTANGLE";
            public const string MobileNative = "MOBILE_NATIVE";
            public const string RightColumnStandard = "RIGHT_COLUMN_STANDARD";
            public const string SuggestedVideoMobile = "SUGGESTED_VIDEO_MOBILE";
        }

        public class Type
        {
            public const string Tagged = "tagged";
            public const string Uploaded = "uploaded";
        }

        public class BackdatedTimeGranularity
        {
            public const string Day = "day";
            public const string Hour = "hour";
            public const string Min = "min";
            public const string Month = "month";
            public const string None = "none";
            public const string Year = "year";
        }

        public async Task<AdVideo> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "advideos";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateAdVideoAsync(fields, parameters);
        }

    }
}
