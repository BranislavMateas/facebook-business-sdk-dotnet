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
    public class Page : APINode
    {
        [JsonProperty("about")]
        public string? About { get; set; }

        [JsonProperty("access_token")]
        public string? AccessToken { get; set; }

        [JsonProperty("ad_campaign")]
        public AdSet? AdCampaign { get; set; }

        [JsonProperty("affiliation")]
        public string? Affiliation { get; set; }

        [JsonProperty("app_id")]
        public string? AppId { get; set; }

        [JsonProperty("artists_we_like")]
        public string? ArtistsWeLike { get; set; }

        [JsonProperty("attire")]
        public string? Attire { get; set; }

        [JsonProperty("available_promo_offer_ids")]
        public List<Dictionary<string, List<Dictionary<string, string>>>>? AvailablePromoOfferIds { get; set; }

        [JsonProperty("awards")]
        public string? Awards { get; set; }

        [JsonProperty("band_interests")]
        public string? BandInterests { get; set; }

        [JsonProperty("band_members")]
        public string? BandMembers { get; set; }

        [JsonProperty("best_page")]
        public Page? BestPage { get; set; }

        [JsonProperty("bio")]
        public string? Bio { get; set; }

        [JsonProperty("birthday")]
        public string? Birthday { get; set; }

        [JsonProperty("booking_agent")]
        public string? BookingAgent { get; set; }

        [JsonProperty("breaking_news_usage")]
        public Object? BreakingNewsUsage { get; set; }

        [JsonProperty("built")]
        public string? Built { get; set; }

        [JsonProperty("business")]
        public Object? Business { get; set; }

        [JsonProperty("can_checkin")]
        public bool? CanCheckin { get; set; }

        [JsonProperty("can_post")]
        public bool? CanPost { get; set; }

        [JsonProperty("category")]
        public string? Category { get; set; }

        [JsonProperty("category_list")]
        public List<PageCategory>? CategoryList { get; set; }

        [JsonProperty("checkins")]
        public long? Checkins { get; set; }

        [JsonProperty("company_overview")]
        public string? CompanyOverview { get; set; }

        [JsonProperty("connected_instagram_account")]
        public IGUser? ConnectedInstagramAccount { get; set; }

        [JsonProperty("connected_page_backed_instagram_account")]
        public IGUser? ConnectedPageBackedInstagramAccount { get; set; }

        [JsonProperty("contact_address")]
        public MailingAddress? ContactAddress { get; set; }

        [JsonProperty("copyright_attribution_insights")]
        public CopyrightAttributionInsights? CopyrightAttributionInsights { get; set; }

        [JsonProperty("copyright_whitelisted_ig_partners")]
        public List<string>? CopyrightWhitelistedIgPartners { get; set; }

        [JsonProperty("country_page_likes")]
        public long? CountryPageLikes { get; set; }

        [JsonProperty("cover")]
        public CoverPhoto? Cover { get; set; }

        [JsonProperty("culinary_team")]
        public string? CulinaryTeam { get; set; }

        [JsonProperty("current_location")]
        public string? CurrentLocation { get; set; }

        [JsonProperty("delivery_and_pickup_option_info")]
        public List<string>? DeliveryAndPickupOptionInfo { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("description_html")]
        public string? DescriptionHtml { get; set; }

        [JsonProperty("differently_open_offerings")]
        public List<Dictionary<string, bool>>? DifferentlyOpenOfferings { get; set; }

        [JsonProperty("directed_by")]
        public string? DirectedBy { get; set; }

        [JsonProperty("display_subtext")]
        public string? DisplaySubtext { get; set; }

        [JsonProperty("displayed_message_response_time")]
        public string? DisplayedMessageResponseTime { get; set; }

        [JsonProperty("does_viewer_have_page_permission_link_ig")]
        public bool? DoesViewerHavePagePermissionLinkIg { get; set; }

        [JsonProperty("emails")]
        public List<string>? Emails { get; set; }

        [JsonProperty("engagement")]
        public Engagement? Engagement { get; set; }

        [JsonProperty("fan_count")]
        public long? FanCount { get; set; }

        [JsonProperty("featured_video")]
        public AdVideo? FeaturedVideo { get; set; }

        [JsonProperty("features")]
        public string? Features { get; set; }

        [JsonProperty("followers_count")]
        public long? FollowersCount { get; set; }

        [JsonProperty("food_styles")]
        public List<string>? FoodStyles { get; set; }

        [JsonProperty("founded")]
        public string? Founded { get; set; }

        [JsonProperty("general_info")]
        public string? GeneralInfo { get; set; }

        [JsonProperty("general_manager")]
        public string? GeneralManager { get; set; }

        [JsonProperty("genre")]
        public string? Genre { get; set; }

        [JsonProperty("global_brand_page_name")]
        public string? GlobalBrandPageName { get; set; }

        [JsonProperty("global_brand_root_id")]
        public string? GlobalBrandRootId { get; set; }

        [JsonProperty("has_added_app")]
        public bool? HasAddedApp { get; set; }

        [JsonProperty("has_lead_access")]
        public HasLeadAccess? HasLeadAccess { get; set; }

        [JsonProperty("has_transitioned_to_new_page_experience")]
        public bool? HasTransitionedToNewPageExperience { get; set; }

        [JsonProperty("has_whatsapp_business_number")]
        public bool? HasWhatsappBusinessNumber { get; set; }

        [JsonProperty("has_whatsapp_number")]
        public bool? HasWhatsappNumber { get; set; }

        [JsonProperty("hometown")]
        public string? Hometown { get; set; }

        [JsonProperty("hours")]
        public Dictionary<string, string>? Hours { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("impressum")]
        public string? Impressum { get; set; }

        [JsonProperty("influences")]
        public string? Influences { get; set; }

        [JsonProperty("instagram_business_account")]
        public IGUser? InstagramBusinessAccount { get; set; }

        [JsonProperty("is_always_open")]
        public bool? IsAlwaysOpen { get; set; }

        [JsonProperty("is_calling_eligible")]
        public bool? IsCallingEligible { get; set; }

        [JsonProperty("is_chain")]
        public bool? IsChain { get; set; }

        [JsonProperty("is_community_page")]
        public bool? IsCommunityPage { get; set; }

        [JsonProperty("is_eligible_for_branded_content")]
        public bool? IsEligibleForBrandedContent { get; set; }

        [JsonProperty("is_eligible_for_disable_connect_ig_btn_for_non_page_admin_am_web")]
        public bool? IsEligibleForDisableConnectIgBtnForNonPageAdminAmWeb { get; set; }

        [JsonProperty("is_messenger_bot_get_started_enabled")]
        public bool? IsMessengerBotGetStartedEnabled { get; set; }

        [JsonProperty("is_messenger_platform_bot")]
        public bool? IsMessengerPlatformBot { get; set; }

        [JsonProperty("is_owned")]
        public bool? IsOwned { get; set; }

        [JsonProperty("is_permanently_closed")]
        public bool? IsPermanentlyClosed { get; set; }

        [JsonProperty("is_published")]
        public bool? IsPublished { get; set; }

        [JsonProperty("is_unclaimed")]
        public bool? IsUnclaimed { get; set; }

        [JsonProperty("is_verified")]
        public bool? IsVerified { get; set; }

        [JsonProperty("is_webhooks_subscribed")]
        public bool? IsWebhooksSubscribed { get; set; }

        [JsonProperty("keywords")]
        public Object? Keywords { get; set; }

        [JsonProperty("leadgen_tos_acceptance_time")]
        public string? LeadgenTosAcceptanceTime { get; set; }

        [JsonProperty("leadgen_tos_accepted")]
        public bool? LeadgenTosAccepted { get; set; }

        [JsonProperty("leadgen_tos_accepting_user")]
        public User? LeadgenTosAcceptingUser { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("location")]
        public Location? Location { get; set; }

        [JsonProperty("members")]
        public string? Members { get; set; }

        [JsonProperty("merchant_id")]
        public string? MerchantId { get; set; }

        [JsonProperty("merchant_review_status")]
        public string? MerchantReviewStatus { get; set; }

        [JsonProperty("messaging_feature_status")]
        public MessagingFeatureStatus? MessagingFeatureStatus { get; set; }

        [JsonProperty("messenger_ads_default_icebreakers")]
        public List<string>? MessengerAdsDefaultIcebreakers { get; set; }

        [JsonProperty("messenger_ads_default_quick_replies")]
        public List<string>? MessengerAdsDefaultQuickReplies { get; set; }

        [JsonProperty("messenger_ads_quick_replies_type")]
        public string? MessengerAdsQuickRepliesType { get; set; }

        [JsonProperty("mini_shop_storefront")]
        public Shop? MiniShopStorefront { get; set; }

        [JsonProperty("mission")]
        public string? Mission { get; set; }

        [JsonProperty("mpg")]
        public string? Mpg { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("name_with_location_descriptor")]
        public string? NameWithLocationDescriptor { get; set; }

        [JsonProperty("network")]
        public string? Network { get; set; }

        [JsonProperty("new_like_count")]
        public long? NewLikeCount { get; set; }

        [JsonProperty("offer_eligible")]
        public bool? OfferEligible { get; set; }

        [JsonProperty("overall_star_rating")]
        public double? OverallStarRating { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("page_token")]
        public string? PageToken { get; set; }

        [JsonProperty("parent_page")]
        public Page? ParentPage { get; set; }

        [JsonProperty("parking")]
        public PageParking? Parking { get; set; }

        [JsonProperty("payment_options")]
        public PagePaymentOptions? PaymentOptions { get; set; }

        [JsonProperty("personal_info")]
        public string? PersonalInfo { get; set; }

        [JsonProperty("personal_interests")]
        public string? PersonalInterests { get; set; }

        [JsonProperty("pharma_safety_info")]
        public string? PharmaSafetyInfo { get; set; }

        [JsonProperty("phone")]
        public string? Phone { get; set; }

        [JsonProperty("pickup_options")]
        public List<string>? PickupOptions { get; set; }

        [JsonProperty("place_type")]
        public string? PlaceType { get; set; }

        [JsonProperty("plot_outline")]
        public string? PlotOutline { get; set; }

        [JsonProperty("preferred_audience")]
        public Targeting? PreferredAudience { get; set; }

        [JsonProperty("press_contact")]
        public string? PressContact { get; set; }

        [JsonProperty("price_range")]
        public string? PriceRange { get; set; }

        [JsonProperty("privacy_info_url")]
        public string? PrivacyInfoUrl { get; set; }

        [JsonProperty("produced_by")]
        public string? ProducedBy { get; set; }

        [JsonProperty("products")]
        public string? Products { get; set; }

        [JsonProperty("promotion_eligible")]
        public bool? PromotionEligible { get; set; }

        [JsonProperty("promotion_ineligible_reason")]
        public string? PromotionIneligibleReason { get; set; }

        [JsonProperty("public_transit")]
        public string? PublicTransit { get; set; }

        [JsonProperty("rating_count")]
        public long? RatingCount { get; set; }

        [JsonProperty("recipient")]
        public string? Recipient { get; set; }

        [JsonProperty("record_label")]
        public string? RecordLabel { get; set; }

        [JsonProperty("release_date")]
        public string? ReleaseDate { get; set; }

        [JsonProperty("restaurant_services")]
        public PageRestaurantServices? RestaurantServices { get; set; }

        [JsonProperty("restaurant_specialties")]
        public PageRestaurantSpecialties? RestaurantSpecialties { get; set; }

        [JsonProperty("schedule")]
        public string? Schedule { get; set; }

        [JsonProperty("screenplay_by")]
        public string? ScreenplayBy { get; set; }

        [JsonProperty("season")]
        public string? Season { get; set; }

        [JsonProperty("single_line_address")]
        public string? SingleLineAddress { get; set; }

        [JsonProperty("starring")]
        public string? Starring { get; set; }

        [JsonProperty("start_info")]
        public PageStartInfo? StartInfo { get; set; }

        [JsonProperty("store_code")]
        public string? StoreCode { get; set; }

        [JsonProperty("store_location_descriptor")]
        public string? StoreLocationDescriptor { get; set; }

        [JsonProperty("store_number")]
        public long? StoreNumber { get; set; }

        [JsonProperty("studio")]
        public string? Studio { get; set; }

        [JsonProperty("supports_donate_button_in_live_video")]
        public bool? SupportsDonateButtonInLiveVideo { get; set; }

        [JsonProperty("talking_about_count")]
        public long? TalkingAboutCount { get; set; }

        [JsonProperty("temporary_status")]
        public string? TemporaryStatus { get; set; }

        [JsonProperty("unread_message_count")]
        public long? UnreadMessageCount { get; set; }

        [JsonProperty("unread_notif_count")]
        public long? UnreadNotifCount { get; set; }

        [JsonProperty("unseen_message_count")]
        public long? UnseenMessageCount { get; set; }

        [JsonProperty("user_access_expire_time")]
        public string? UserAccessExpireTime { get; set; }

        [JsonProperty("username")]
        public string? Username { get; set; }

        [JsonProperty("verification_status")]
        public string? VerificationStatus { get; set; }

        [JsonProperty("voip_info")]
        public VoipInfo? VoipInfo { get; set; }

        [JsonProperty("website")]
        public string? Website { get; set; }

        [JsonProperty("were_here_count")]
        public long? WereHereCount { get; set; }

        [JsonProperty("whatsapp_number")]
        public string? WhatsappNumber { get; set; }

        [JsonProperty("written_by")]
        public string? WrittenBy { get; set; }

        public Page()
        {
        }

        public Page(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Attire
        {
            public const string Casual = "Casual";
            public const string Dressy = "Dressy";
            public const string Unspecified = "Unspecified";
        }

        public class FoodStyles
        {
            public const string Afghani = "Afghani";
            public const string AmericanNew = "American (New)";
            public const string AmericanTraditional = "American (Traditional)";
            public const string AsianFusion = "Asian Fusion";
            public const string Barbeque = "Barbeque";
            public const string Brazilian = "Brazilian";
            public const string Breakfast = "Breakfast";
            public const string British = "British";
            public const string Brunch = "Brunch";
            public const string Buffets = "Buffets";
            public const string Burgers = "Burgers";
            public const string Burmese = "Burmese";
            public const string CajunCreole = "Cajun&#x2F;Creole";
            public const string Caribbean = "Caribbean";
            public const string Chinese = "Chinese";
            public const string Creperies = "Creperies";
            public const string Cuban = "Cuban";
            public const string Delis = "Delis";
            public const string Diners = "Diners";
            public const string Ethiopian = "Ethiopian";
            public const string FastFood = "Fast Food";
            public const string Filipino = "Filipino";
            public const string Fondue = "Fondue";
            public const string FoodStands = "Food Stands";
            public const string French = "French";
            public const string German = "German";
            public const string GreekAndMediterranean = "Greek and Mediterranean";
            public const string Hawaiian = "Hawaiian";
            public const string HimalayanNepalese = "Himalayan&#x2F;Nepalese";
            public const string HotDogs = "Hot Dogs";
            public const string IndianPakistani = "Indian&#x2F;Pakistani";
            public const string Irish = "Irish";
            public const string Italian = "Italian";
            public const string Japanese = "Japanese";
            public const string Korean = "Korean";
            public const string LatinAmerican = "Latin American";
            public const string Mexican = "Mexican";
            public const string MiddleEastern = "Middle Eastern";
            public const string Moroccan = "Moroccan";
            public const string Pizza = "Pizza";
            public const string Russian = "Russian";
            public const string Sandwiches = "Sandwiches";
            public const string Seafood = "Seafood";
            public const string Singaporean = "Singaporean";
            public const string SoulFood = "Soul Food";
            public const string Southern = "Southern";
            public const string SpanishBasque = "Spanish&#x2F;Basque";
            public const string Steakhouses = "Steakhouses";
            public const string SushiBars = "Sushi Bars";
            public const string Taiwanese = "Taiwanese";
            public const string TapasBars = "Tapas Bars";
            public const string TexMex = "Tex-Mex";
            public const string Thai = "Thai";
            public const string Turkish = "Turkish";
            public const string Vegan = "Vegan";
            public const string Vegetarian = "Vegetarian";
            public const string Vietnamese = "Vietnamese";
        }

        public class GenAiProvenanceType
        {
            public const string C2pa = "C2PA";
            public const string C2paMetadataEdited = "C2PA_METADATA_EDITED";
            public const string Explicit = "EXPLICIT";
            public const string ExplicitAnimate = "EXPLICIT_ANIMATE";
            public const string ExplicitImagine = "EXPLICIT_IMAGINE";
            public const string ExplicitImagineMe = "EXPLICIT_IMAGINE_ME";
            public const string ExplicitRestyle = "EXPLICIT_RESTYLE";
            public const string InvisibleWatermark = "INVISIBLE_WATERMARK";
            public const string Iptc = "IPTC";
            public const string IptcMetadataEdited = "IPTC_METADATA_EDITED";
        }

        public class PickupOptions
        {
            public const string Curbside = "CURBSIDE";
            public const string InStore = "IN_STORE";
            public const string Other = "OTHER";
        }

        public class TemporaryStatus
        {
            public const string DifferentlyOpen = "DIFFERENTLY_OPEN";
            public const string NoData = "NO_DATA";
            public const string OperatingAsUsual = "OPERATING_AS_USUAL";
            public const string TemporarilyClosed = "TEMPORARILY_CLOSED";
        }

        public class PermittedTasks
        {
            public const string Advertise = "ADVERTISE";
            public const string Analyze = "ANALYZE";
            public const string CashierRole = "CASHIER_ROLE";
            public const string CreateContent = "CREATE_CONTENT";
            public const string GlobalStructureManagement = "GLOBAL_STRUCTURE_MANAGEMENT";
            public const string Manage = "MANAGE";
            public const string ManageJobs = "MANAGE_JOBS";
            public const string ManageLeads = "MANAGE_LEADS";
            public const string Messaging = "MESSAGING";
            public const string Moderate = "MODERATE";
            public const string ModerateCommunity = "MODERATE_COMMUNITY";
            public const string PagesMessaging = "PAGES_MESSAGING";
            public const string PagesMessagingSubscriptions = "PAGES_MESSAGING_SUBSCRIPTIONS";
            public const string ProfilePlusAdvertise = "PROFILE_PLUS_ADVERTISE";
            public const string ProfilePlusAnalyze = "PROFILE_PLUS_ANALYZE";
            public const string ProfilePlusCreateContent = "PROFILE_PLUS_CREATE_CONTENT";
            public const string ProfilePlusFacebookAccess = "PROFILE_PLUS_FACEBOOK_ACCESS";
            public const string ProfilePlusFullControl = "PROFILE_PLUS_FULL_CONTROL";
            public const string ProfilePlusGlobalStructureManagement = "PROFILE_PLUS_GLOBAL_STRUCTURE_MANAGEMENT";
            public const string ProfilePlusManage = "PROFILE_PLUS_MANAGE";
            public const string ProfilePlusManageLeads = "PROFILE_PLUS_MANAGE_LEADS";
            public const string ProfilePlusMessaging = "PROFILE_PLUS_MESSAGING";
            public const string ProfilePlusModerate = "PROFILE_PLUS_MODERATE";
            public const string ProfilePlusModerateDelegateCommunity = "PROFILE_PLUS_MODERATE_DELEGATE_COMMUNITY";
            public const string ProfilePlusRevenue = "PROFILE_PLUS_REVENUE";
            public const string ReadPageMailboxes = "READ_PAGE_MAILBOXES";
            public const string ViewMonetizationInsights = "VIEW_MONETIZATION_INSIGHTS";
        }

        public class Tasks
        {
            public const string Advertise = "ADVERTISE";
            public const string Analyze = "ANALYZE";
            public const string CashierRole = "CASHIER_ROLE";
            public const string CreateContent = "CREATE_CONTENT";
            public const string GlobalStructureManagement = "GLOBAL_STRUCTURE_MANAGEMENT";
            public const string Manage = "MANAGE";
            public const string ManageJobs = "MANAGE_JOBS";
            public const string ManageLeads = "MANAGE_LEADS";
            public const string Messaging = "MESSAGING";
            public const string Moderate = "MODERATE";
            public const string ModerateCommunity = "MODERATE_COMMUNITY";
            public const string PagesMessaging = "PAGES_MESSAGING";
            public const string PagesMessagingSubscriptions = "PAGES_MESSAGING_SUBSCRIPTIONS";
            public const string ProfilePlusAdvertise = "PROFILE_PLUS_ADVERTISE";
            public const string ProfilePlusAnalyze = "PROFILE_PLUS_ANALYZE";
            public const string ProfilePlusCreateContent = "PROFILE_PLUS_CREATE_CONTENT";
            public const string ProfilePlusFacebookAccess = "PROFILE_PLUS_FACEBOOK_ACCESS";
            public const string ProfilePlusFullControl = "PROFILE_PLUS_FULL_CONTROL";
            public const string ProfilePlusGlobalStructureManagement = "PROFILE_PLUS_GLOBAL_STRUCTURE_MANAGEMENT";
            public const string ProfilePlusManage = "PROFILE_PLUS_MANAGE";
            public const string ProfilePlusManageLeads = "PROFILE_PLUS_MANAGE_LEADS";
            public const string ProfilePlusMessaging = "PROFILE_PLUS_MESSAGING";
            public const string ProfilePlusModerate = "PROFILE_PLUS_MODERATE";
            public const string ProfilePlusModerateDelegateCommunity = "PROFILE_PLUS_MODERATE_DELEGATE_COMMUNITY";
            public const string ProfilePlusRevenue = "PROFILE_PLUS_REVENUE";
            public const string ReadPageMailboxes = "READ_PAGE_MAILBOXES";
            public const string ViewMonetizationInsights = "VIEW_MONETIZATION_INSIGHTS";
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

        public class Formatting
        {
            public const string Markdown = "MARKDOWN";
            public const string Plaintext = "PLAINTEXT";
        }

        public class PlaceAttachmentSetting
        {
            public const string 1 = "1";
            public const string 2 = "2";
        }

        public class PostSurfacesBlacklist
        {
            public const string 1 = "1";
            public const string 2 = "2";
            public const string 3 = "3";
            public const string 4 = "4";
            public const string 5 = "5";
        }

        public class PostingToRedspace
        {
            public const string Disabled = "disabled";
            public const string Enabled = "enabled";
        }

        public class TargetSurface
        {
            public const string Story = "STORY";
            public const string Timeline = "TIMELINE";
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

        public class RecommendationAction
        {
            public const string AcceptClosed = "ACCEPT_CLOSED";
            public const string AcceptNew = "ACCEPT_NEW";
            public const string RejectClosed = "REJECT_CLOSED";
            public const string RejectNew = "REJECT_NEW";
        }

        public class Category
        {
            public const string Utility = "UTILITY";
        }

        public class MessagingType
        {
            public const string MessageTag = "MESSAGE_TAG";
            public const string Response = "RESPONSE";
            public const string Update = "UPDATE";
            public const string Utility = "UTILITY";
        }

        public class NotificationType
        {
            public const string NoPush = "NO_PUSH";
            public const string Regular = "REGULAR";
            public const string SilentPush = "SILENT_PUSH";
        }

        public class SenderAction
        {
            public const string MarkSeen = "MARK_SEEN";
            public const string React = "REACT";
            public const string TypingOff = "TYPING_OFF";
            public const string TypingOn = "TYPING_ON";
            public const string Unreact = "UNREACT";
        }

        public class SuggestionAction
        {
            public const string Accept = "ACCEPT";
            public const string Dismiss = "DISMISS";
            public const string Impression = "IMPRESSION";
        }

        public class Platform
        {
            public const string Instagram = "INSTAGRAM";
            public const string Messenger = "MESSENGER";
        }

        public class Actions
        {
            public const string BanUser = "BAN_USER";
            public const string BlockUser = "BLOCK_USER";
            public const string MoveToSpam = "MOVE_TO_SPAM";
            public const string UnbanUser = "UNBAN_USER";
            public const string UnblockUser = "UNBLOCK_USER";
        }

        public class Model
        {
            public const string Arabic = "ARABIC";
            public const string Chinese = "CHINESE";
            public const string Croatian = "CROATIAN";
            public const string Custom = "CUSTOM";
            public const string Danish = "DANISH";
            public const string Dutch = "DUTCH";
            public const string English = "ENGLISH";
            public const string FrenchStandard = "FRENCH_STANDARD";
            public const string Georgian = "GEORGIAN";
            public const string GermanStandard = "GERMAN_STANDARD";
            public const string Greek = "GREEK";
            public const string Hebrew = "HEBREW";
            public const string Hungarian = "HUNGARIAN";
            public const string Irish = "IRISH";
            public const string ItalianStandard = "ITALIAN_STANDARD";
            public const string Korean = "KOREAN";
            public const string NorwegianBokmal = "NORWEGIAN_BOKMAL";
            public const string Polish = "POLISH";
            public const string Portuguese = "PORTUGUESE";
            public const string Romanian = "ROMANIAN";
            public const string Spanish = "SPANISH";
            public const string Swedish = "SWEDISH";
            public const string Vietnamese = "VIETNAMESE";
        }

        public class DeveloperAction
        {
            public const string EnableFollowupMessage = "ENABLE_FOLLOWUP_MESSAGE";
        }

        public class SubscribedFields
        {
            public const string Affiliation = "affiliation";
            public const string Attire = "attire";
            public const string Awards = "awards";
            public const string Bio = "bio";
            public const string Birthday = "birthday";
            public const string BusinessIntegrity = "business_integrity";
            public const string CallPermissionReply = "call_permission_reply";
            public const string CallSettingsUpdate = "call_settings_update";
            public const string Calls = "calls";
            public const string Category = "category";
            public const string Checkins = "checkins";
            public const string CommentPollResponse = "comment_poll_response";
            public const string CompanyOverview = "company_overview";
            public const string Conversations = "conversations";
            public const string CulinaryTeam = "culinary_team";
            public const string CurrentLocation = "current_location";
            public const string Description = "description";
            public const string Email = "email";
            public const string FeatureAccessList = "feature_access_list";
            public const string Feed = "feed";
            public const string Follow = "follow";
            public const string Founded = "founded";
            public const string GeneralInfo = "general_info";
            public const string GeneralManager = "general_manager";
            public const string GroupFeed = "group_feed";
            public const string Hometown = "hometown";
            public const string Hours = "hours";
            public const string InboxLabels = "inbox_labels";
            public const string InvalidTopicPlaceholder = "invalid_topic_placeholder";
            public const string InvoiceAccessBankSlipEvents = "invoice_access_bank_slip_events";
            public const string InvoiceAccessInvoiceChange = "invoice_access_invoice_change";
            public const string InvoiceAccessInvoiceDraftChange = "invoice_access_invoice_draft_change";
            public const string InvoiceAccessOnboardingStatusActive = "invoice_access_onboarding_status_active";
            public const string Leadgen = "leadgen";
            public const string LeadgenFat = "leadgen_fat";
            public const string LiveVideos = "live_videos";
            public const string LocalDelivery = "local_delivery";
            public const string Location = "location";
            public const string MarketingMessageDeliveryFailed = "marketing_message_delivery_failed";
            public const string MarketingMessageEchoes = "marketing_message_echoes";
            public const string MarketingMessagesSubscriberUploadStatus = "marketing_messages_subscriber_upload_status";
            public const string McomInvoiceChange = "mcom_invoice_change";
            public const string Members = "members";
            public const string Mention = "mention";
            public const string MerchantReview = "merchant_review";
            public const string MessageContext = "message_context";
            public const string MessageDeliveries = "message_deliveries";
            public const string MessageEchoes = "message_echoes";
            public const string MessageEdits = "message_edits";
            public const string MessageMention = "message_mention";
            public const string MessageReactions = "message_reactions";
            public const string MessageReads = "message_reads";
            public const string MessageTemplateStatusUpdate = "message_template_status_update";
            public const string Messages = "messages";
            public const string MessagingAccountLinking = "messaging_account_linking";
            public const string MessagingAppointments = "messaging_appointments";
            public const string MessagingCheckoutUpdates = "messaging_checkout_updates";
            public const string MessagingCustomerInformation = "messaging_customer_information";
            public const string MessagingDirectSends = "messaging_direct_sends";
            public const string MessagingFbloginAccountLinking = "messaging_fblogin_account_linking";
            public const string MessagingFeedback = "messaging_feedback";
            public const string MessagingGamePlays = "messaging_game_plays";
            public const string MessagingHandovers = "messaging_handovers";
            public const string MessagingInThreadLeadFormSubmit = "messaging_in_thread_lead_form_submit";
            public const string MessagingIntegrity = "messaging_integrity";
            public const string MessagingOptins = "messaging_optins";
            public const string MessagingOptouts = "messaging_optouts";
            public const string MessagingPayments = "messaging_payments";
            public const string MessagingPolicyEnforcement = "messaging_policy_enforcement";
            public const string MessagingPostbacks = "messaging_postbacks";
            public const string MessagingPreCheckouts = "messaging_pre_checkouts";
            public const string MessagingReferrals = "messaging_referrals";
            public const string Mission = "mission";
            public const string Name = "name";
            public const string PageAboutStory = "page_about_story";
            public const string PageChangeProposal = "page_change_proposal";
            public const string PageUpcomingChange = "page_upcoming_change";
            public const string Parking = "parking";
            public const string PaymentOptions = "payment_options";
            public const string PaymentRequestUpdate = "payment_request_update";
            public const string PersonalInfo = "personal_info";
            public const string PersonalInterests = "personal_interests";
            public const string Phone = "phone";
            public const string Picture = "picture";
            public const string PriceRange = "price_range";
            public const string ProductReview = "product_review";
            public const string Products = "products";
            public const string PublicTransit = "public_transit";
            public const string PublisherSubscriptions = "publisher_subscriptions";
            public const string Ratings = "ratings";
            public const string Registration = "registration";
            public const string ResponseFeedback = "response_feedback";
            public const string SendCart = "send_cart";
            public const string Standby = "standby";
            public const string StoryPollResponse = "story_poll_response";
            public const string StoryShare = "story_share";
            public const string UserAction = "user_action";
            public const string VideoTextQuestionResponses = "video_text_question_responses";
            public const string Videos = "videos";
            public const string Website = "website";
        }

        public class Action
        {
            public const string Accept = "ACCEPT";
            public const string Connect = "CONNECT";
            public const string MediaUpdate = "MEDIA_UPDATE";
            public const string Reject = "REJECT";
            public const string Terminate = "TERMINATE";
        }

        public class Params
        {
            public const string PersistentMenu = "PERSISTENT_MENU";
        }

        public class Fields
        {
            public const string AccountLinkingUrl = "ACCOUNT_LINKING_URL";
            public const string Commands = "COMMANDS";
            public const string Description = "DESCRIPTION";
            public const string GetStarted = "GET_STARTED";
            public const string Greeting = "GREETING";
            public const string HomeUrl = "HOME_URL";
            public const string IceBreakers = "ICE_BREAKERS";
            public const string PersistentMenu = "PERSISTENT_MENU";
            public const string Platform = "PLATFORM";
            public const string SubjectToNewEuPrivacyRules = "SUBJECT_TO_NEW_EU_PRIVACY_RULES";
            public const string Title = "TITLE";
            public const string WhitelistedDomains = "WHITELISTED_DOMAINS";
        }

        public class UploadPhase
        {
            public const string Finish = "FINISH";
            public const string Start = "START";
        }

        public class VideoState
        {
            public const string Draft = "DRAFT";
            public const string Published = "PUBLISHED";
            public const string Scheduled = "SCHEDULED";
        }

        public class EligiblePlatforms
        {
            public const string Instagram = "INSTAGRAM";
            public const string Messenger = "MESSENGER";
            public const string Whatsapp = "WHATSAPP";
        }

        public async Task<Page> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<Page> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<Page>();
        }

    }
}
