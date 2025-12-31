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
    public class AdCreative : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("actor_id")]
        public string? ActorId { get; set; }

        [JsonProperty("ad_disclaimer_spec")]
        public AdCreativeAdDisclaimer? AdDisclaimerSpec { get; set; }

        [JsonProperty("adlabels")]
        public List<AdLabel>? Adlabels { get; set; }

        [JsonProperty("applink_treatment")]
        public string? ApplinkTreatment { get; set; }

        [JsonProperty("asset_feed_spec")]
        public AdAssetFeedSpec? AssetFeedSpec { get; set; }

        [JsonProperty("authorization_category")]
        public string? AuthorizationCategory { get; set; }

        [JsonProperty("auto_update")]
        public bool? AutoUpdate { get; set; }

        [JsonProperty("body")]
        public string? Body { get; set; }

        [JsonProperty("branded_content")]
        public AdCreativeBrandedContentAds? BrandedContent { get; set; }

        [JsonProperty("branded_content_sponsor_page_id")]
        public string? BrandedContentSponsorPageId { get; set; }

        [JsonProperty("bundle_folder_id")]
        public string? BundleFolderId { get; set; }

        [JsonProperty("call_to_action")]
        public AdCreativeLinkDataCallToAction? CallToAction { get; set; }

        [JsonProperty("call_to_action_type")]
        public CallToActionType? CallToActionType { get; set; }

        [JsonProperty("categorization_criteria")]
        public string? CategorizationCriteria { get; set; }

        [JsonProperty("category_media_source")]
        public string? CategoryMediaSource { get; set; }

        [JsonProperty("collaborative_ads_lsb_image_bank_id")]
        public string? CollaborativeAdsLsbImageBankId { get; set; }

        [JsonProperty("contextual_multi_ads")]
        public AdCreativeContextualMultiAds? ContextualMultiAds { get; set; }

        [JsonProperty("creative_sourcing_spec")]
        public AdCreativeSourcingSpec? CreativeSourcingSpec { get; set; }

        [JsonProperty("degrees_of_freedom_spec")]
        public AdCreativeDegreesOfFreedomSpec? DegreesOfFreedomSpec { get; set; }

        [JsonProperty("destination_set_id")]
        public string? DestinationSetId { get; set; }

        [JsonProperty("destination_spec")]
        public AdCreativeDestinationSpec? DestinationSpec { get; set; }

        [JsonProperty("dynamic_ad_voice")]
        public string? DynamicAdVoice { get; set; }

        [JsonProperty("effective_authorization_category")]
        public string? EffectiveAuthorizationCategory { get; set; }

        [JsonProperty("effective_instagram_media_id")]
        public string? EffectiveInstagramMediaId { get; set; }

        [JsonProperty("effective_object_story_id")]
        public string? EffectiveObjectStoryId { get; set; }

        [JsonProperty("enable_direct_install")]
        public bool? EnableDirectInstall { get; set; }

        [JsonProperty("enable_launch_instant_app")]
        public bool? EnableLaunchInstantApp { get; set; }

        [JsonProperty("facebook_branded_content")]
        public AdCreativeFacebookBrandedContent? FacebookBrandedContent { get; set; }

        [JsonProperty("format_transformation_spec")]
        public List<AdCreativeFormatTransformationSpec>? FormatTransformationSpec { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("image_crops")]
        public AdsImageCrops? ImageCrops { get; set; }

        [JsonProperty("image_hash")]
        public string? ImageHash { get; set; }

        [JsonProperty("image_url")]
        public string? ImageUrl { get; set; }

        [JsonProperty("instagram_branded_content")]
        public AdCreativeInstagramBrandedContent? InstagramBrandedContent { get; set; }

        [JsonProperty("instagram_permalink_url")]
        public string? InstagramPermalinkUrl { get; set; }

        [JsonProperty("instagram_user_id")]
        public string? InstagramUserId { get; set; }

        [JsonProperty("interactive_components_spec")]
        public AdCreativeInteractiveComponentsSpec? InteractiveComponentsSpec { get; set; }

        [JsonProperty("link_deep_link_url")]
        public string? LinkDeepLinkUrl { get; set; }

        [JsonProperty("link_destination_display_url")]
        public string? LinkDestinationDisplayUrl { get; set; }

        [JsonProperty("link_og_id")]
        public string? LinkOgId { get; set; }

        [JsonProperty("link_url")]
        public string? LinkUrl { get; set; }

        [JsonProperty("media_sourcing_spec")]
        public AdCreativeMediaSourcingSpec? MediaSourcingSpec { get; set; }

        [JsonProperty("messenger_sponsored_message")]
        public string? MessengerSponsoredMessage { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("object_id")]
        public string? ObjectId { get; set; }

        [JsonProperty("object_store_url")]
        public string? ObjectStoreUrl { get; set; }

        [JsonProperty("object_story_id")]
        public string? ObjectStoryId { get; set; }

        [JsonProperty("object_story_spec")]
        public AdCreativeObjectStorySpec? ObjectStorySpec { get; set; }

        [JsonProperty("object_type")]
        public ObjectType? ObjectType { get; set; }

        [JsonProperty("object_url")]
        public string? ObjectUrl { get; set; }

        [JsonProperty("omnichannel_link_spec")]
        public AdCreativeOmnichannelLinkSpec? OmnichannelLinkSpec { get; set; }

        [JsonProperty("page_welcome_message")]
        public string? PageWelcomeMessage { get; set; }

        [JsonProperty("photo_album_source_object_story_id")]
        public string? PhotoAlbumSourceObjectStoryId { get; set; }

        [JsonProperty("place_page_set_id")]
        public string? PlacePageSetId { get; set; }

        [JsonProperty("platform_customizations")]
        public AdCreativePlatformCustomization? PlatformCustomizations { get; set; }

        [JsonProperty("playable_asset_id")]
        public string? PlayableAssetId { get; set; }

        [JsonProperty("portrait_customizations")]
        public AdCreativePortraitCustomizations? PortraitCustomizations { get; set; }

        [JsonProperty("product_data")]
        public List<AdCreativeProductData>? ProductData { get; set; }

        [JsonProperty("product_set_id")]
        public string? ProductSetId { get; set; }

        [JsonProperty("recommender_settings")]
        public AdCreativeRecommenderSettings? RecommenderSettings { get; set; }

        [JsonProperty("regional_regulation_disclaimer_spec")]
        public AdCreativeRegionalRegulationDisclaimer? RegionalRegulationDisclaimerSpec { get; set; }

        [JsonProperty("source_facebook_post_id")]
        public string? SourceFacebookPostId { get; set; }

        [JsonProperty("source_instagram_media_id")]
        public string? SourceInstagramMediaId { get; set; }

        [JsonProperty("status")]
        public Status? Status { get; set; }

        [JsonProperty("template_url")]
        public string? TemplateUrl { get; set; }

        [JsonProperty("template_url_spec")]
        public AdCreativeTemplateURLSpec? TemplateUrlSpec { get; set; }

        [JsonProperty("thumbnail_id")]
        public string? ThumbnailId { get; set; }

        [JsonProperty("thumbnail_url")]
        public string? ThumbnailUrl { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("url_tags")]
        public string? UrlTags { get; set; }

        [JsonProperty("use_page_actor_override")]
        public bool? UsePageActorOverride { get; set; }

        [JsonProperty("video_id")]
        public string? VideoId { get; set; }

        public AdCreative()
        {
        }

        public AdCreative(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class CallToActionType
        {
            public const string AddToCart = "ADD_TO_CART";
            public const string ApplyNow = "APPLY_NOW";
            public const string AskAboutServices = "ASK_ABOUT_SERVICES";
            public const string AskForMoreInfo = "ASK_FOR_MORE_INFO";
            public const string AudioCall = "AUDIO_CALL";
            public const string BookAConsultation = "BOOK_A_CONSULTATION";
            public const string BookNow = "BOOK_NOW";
            public const string BookTravel = "BOOK_TRAVEL";
            public const string BrowseShop = "BROWSE_SHOP";
            public const string Buy = "BUY";
            public const string BuyNow = "BUY_NOW";
            public const string BuyTickets = "BUY_TICKETS";
            public const string BuyViaMessage = "BUY_VIA_MESSAGE";
            public const string Call = "CALL";
            public const string CallMe = "CALL_ME";
            public const string CallNow = "CALL_NOW";
            public const string ChatWithUs = "CHAT_WITH_US";
            public const string Confirm = "CONFIRM";
            public const string Contact = "CONTACT";
            public const string ContactUs = "CONTACT_US";
            public const string Donate = "DONATE";
            public const string DonateNow = "DONATE_NOW";
            public const string Download = "DOWNLOAD";
            public const string EventRsvp = "EVENT_RSVP";
            public const string FindAGroup = "FIND_A_GROUP";
            public const string FindOutMore = "FIND_OUT_MORE";
            public const string FindYourGroups = "FIND_YOUR_GROUPS";
            public const string FollowNewsStoryline = "FOLLOW_NEWS_STORYLINE";
            public const string FollowPage = "FOLLOW_PAGE";
            public const string FollowUser = "FOLLOW_USER";
            public const string GetAQuote = "GET_A_QUOTE";
            public const string GetDetails = "GET_DETAILS";
            public const string GetDirections = "GET_DIRECTIONS";
            public const string GetInTouch = "GET_IN_TOUCH";
            public const string GetOffer = "GET_OFFER";
            public const string GetOfferView = "GET_OFFER_VIEW";
            public const string GetPromotions = "GET_PROMOTIONS";
            public const string GetQuote = "GET_QUOTE";
            public const string GetShowtimes = "GET_SHOWTIMES";
            public const string GetStarted = "GET_STARTED";
            public const string InquireNow = "INQUIRE_NOW";
            public const string InstallApp = "INSTALL_APP";
            public const string InstallMobileApp = "INSTALL_MOBILE_APP";
            public const string JoinChannel = "JOIN_CHANNEL";
            public const string LearnMore = "LEARN_MORE";
            public const string LikePage = "LIKE_PAGE";
            public const string ListenMusic = "LISTEN_MUSIC";
            public const string ListenNow = "LISTEN_NOW";
            public const string MakeAnAppointment = "MAKE_AN_APPOINTMENT";
            public const string MessagePage = "MESSAGE_PAGE";
            public const string MobileDownload = "MOBILE_DOWNLOAD";
            public const string NoButton = "NO_BUTTON";
            public const string OpenInstantApp = "OPEN_INSTANT_APP";
            public const string OpenLink = "OPEN_LINK";
            public const string OrderNow = "ORDER_NOW";
            public const string PayToAccess = "PAY_TO_ACCESS";
            public const string PlayGame = "PLAY_GAME";
            public const string PlayGameOnFacebook = "PLAY_GAME_ON_FACEBOOK";
            public const string PurchaseGiftCards = "PURCHASE_GIFT_CARDS";
            public const string RaiseMoney = "RAISE_MONEY";
            public const string RecordNow = "RECORD_NOW";
            public const string ReferFriends = "REFER_FRIENDS";
            public const string RequestTime = "REQUEST_TIME";
            public const string SayThanks = "SAY_THANKS";
            public const string SeeMore = "SEE_MORE";
            public const string SeeShop = "SEE_SHOP";
            public const string SellNow = "SELL_NOW";
            public const string SendAGift = "SEND_A_GIFT";
            public const string SendGiftMoney = "SEND_GIFT_MONEY";
            public const string SendUpdates = "SEND_UPDATES";
            public const string Share = "SHARE";
            public const string ShopNow = "SHOP_NOW";
            public const string ShopWithAi = "SHOP_WITH_AI";
            public const string SignUp = "SIGN_UP";
            public const string SottoSubscribe = "SOTTO_SUBSCRIBE";
            public const string StartOrder = "START_ORDER";
            public const string Subscribe = "SUBSCRIBE";
            public const string SwipeUpProduct = "SWIPE_UP_PRODUCT";
            public const string SwipeUpShop = "SWIPE_UP_SHOP";
            public const string TryDemo = "TRY_DEMO";
            public const string TryOnWithAi = "TRY_ON_WITH_AI";
            public const string UpdateApp = "UPDATE_APP";
            public const string UseApp = "USE_APP";
            public const string UseMobileApp = "USE_MOBILE_APP";
            public const string VideoAnnotation = "VIDEO_ANNOTATION";
            public const string VideoCall = "VIDEO_CALL";
            public const string ViewCart = "VIEW_CART";
            public const string ViewChannel = "VIEW_CHANNEL";
            public const string ViewInCart = "VIEW_IN_CART";
            public const string ViewProduct = "VIEW_PRODUCT";
            public const string VisitPagesFeed = "VISIT_PAGES_FEED";
            public const string VisitWebsite = "VISIT_WEBSITE";
            public const string WatchLiveVideo = "WATCH_LIVE_VIDEO";
            public const string WatchMore = "WATCH_MORE";
            public const string WatchVideo = "WATCH_VIDEO";
            public const string WhatsappMessage = "WHATSAPP_MESSAGE";
            public const string WoodhengeSupport = "WOODHENGE_SUPPORT";
        }

        public class ObjectType
        {
            public const string Application = "APPLICATION";
            public const string Domain = "DOMAIN";
            public const string Event = "EVENT";
            public const string Invalid = "INVALID";
            public const string Offer = "OFFER";
            public const string Page = "PAGE";
            public const string Photo = "PHOTO";
            public const string PostDeleted = "POST_DELETED";
            public const string PrivacyCheckFail = "PRIVACY_CHECK_FAIL";
            public const string Share = "SHARE";
            public const string Status = "STATUS";
            public const string StoreItem = "STORE_ITEM";
            public const string Video = "VIDEO";
        }

        public class Status
        {
            public const string Active = "ACTIVE";
            public const string Deleted = "DELETED";
            public const string InProcess = "IN_PROCESS";
            public const string WithIssues = "WITH_ISSUES";
        }

        public class ApplinkTreatment
        {
            public const string Automatic = "automatic";
            public const string DeeplinkWithAppstoreFallback = "deeplink_with_appstore_fallback";
            public const string DeeplinkWithWebFallback = "deeplink_with_web_fallback";
            public const string WebOnly = "web_only";
        }

        public class AuthorizationCategory
        {
            public const string None = "NONE";
            public const string Political = "POLITICAL";
            public const string PoliticalWithDigitallyCreatedMedia = "POLITICAL_WITH_DIGITALLY_CREATED_MEDIA";
        }

        public class CategorizationCriteria
        {
            public const string Brand = "brand";
            public const string Category = "category";
            public const string ProductType = "product_type";
        }

        public class CategoryMediaSource
        {
            public const string Category = "CATEGORY";
            public const string Mixed = "MIXED";
            public const string ProductsCollage = "PRODUCTS_COLLAGE";
            public const string ProductsSlideshow = "PRODUCTS_SLIDESHOW";
        }

        public class DynamicAdVoice
        {
            public const string Dynamic = "DYNAMIC";
            public const string StoryOwner = "STORY_OWNER";
        }

        public class ExecutionOptions
        {
            public const string ValidateOnly = "validate_only";
        }

        public class Operator
        {
            public const string All = "ALL";
            public const string Any = "ANY";
        }

        public async Task<AdCreative> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "adcreatives";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateAdCreativeAsync(fields, parameters);
        }

        public async Task<AdCreative> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<AdCreative> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<AdCreative>();
        }

    }
}
