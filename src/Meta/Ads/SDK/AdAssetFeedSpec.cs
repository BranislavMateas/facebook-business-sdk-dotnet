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
    public class AdAssetFeedSpec : APINode
    {
        [JsonProperty("ad_formats")]
        public List<string>? AdFormats { get; set; }

        [JsonProperty("additional_data")]
        public AdAssetFeedAdditionalData? AdditionalData { get; set; }

        [JsonProperty("app_product_page_id")]
        public string? AppProductPageId { get; set; }

        [JsonProperty("asset_customization_rules")]
        public List<AdAssetFeedSpecAssetCustomizationRule>? AssetCustomizationRules { get; set; }

        [JsonProperty("audios")]
        public List<Object>? Audios { get; set; }

        [JsonProperty("autotranslate")]
        public List<string>? Autotranslate { get; set; }

        [JsonProperty("bodies")]
        public List<AdAssetFeedSpecBody>? Bodies { get; set; }

        [JsonProperty("call_ads_configuration")]
        public Object? CallAdsConfiguration { get; set; }

        [JsonProperty("call_to_action_types")]
        public List<CallToActionTypes>? CallToActionTypes { get; set; }

        [JsonProperty("call_to_actions")]
        public List<AdAssetFeedSpecCallToAction>? CallToActions { get; set; }

        [JsonProperty("captions")]
        public List<AdAssetFeedSpecCaption>? Captions { get; set; }

        [JsonProperty("carousels")]
        public List<AdAssetFeedSpecCarousel>? Carousels { get; set; }

        [JsonProperty("ctwa_consent_data")]
        public List<Object>? CtwaConsentData { get; set; }

        [JsonProperty("descriptions")]
        public List<AdAssetFeedSpecDescription>? Descriptions { get; set; }

        [JsonProperty("events")]
        public List<AdAssetFeedSpecEvents>? Events { get; set; }

        [JsonProperty("groups")]
        public List<AdAssetFeedSpecGroupRule>? Groups { get; set; }

        [JsonProperty("images")]
        public List<AdAssetFeedSpecImage>? Images { get; set; }

        [JsonProperty("link_urls")]
        public List<AdAssetFeedSpecLinkURL>? LinkUrls { get; set; }

        [JsonProperty("message_extensions")]
        public List<AdAssetMessageExtensions>? MessageExtensions { get; set; }

        [JsonProperty("onsite_destinations")]
        public List<AdAssetOnsiteDestinations>? OnsiteDestinations { get; set; }

        [JsonProperty("optimization_type")]
        public string? OptimizationType { get; set; }

        [JsonProperty("promotional_metadata")]
        public Object? PromotionalMetadata { get; set; }

        [JsonProperty("reasons_to_shop")]
        public bool? ReasonsToShop { get; set; }

        [JsonProperty("shops_bundle")]
        public bool? ShopsBundle { get; set; }

        [JsonProperty("titles")]
        public List<AdAssetFeedSpecTitle>? Titles { get; set; }

        [JsonProperty("translations")]
        public List<Object>? Translations { get; set; }

        [JsonProperty("upcoming_events")]
        public List<Object>? UpcomingEvents { get; set; }

        [JsonProperty("videos")]
        public List<AdAssetFeedSpecVideo>? Videos { get; set; }

        public AdAssetFeedSpec()
        {
        }

        public class CallToActionTypes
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

    }
}
