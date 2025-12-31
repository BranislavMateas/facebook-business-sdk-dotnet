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
    public class Application : APINode
    {
        [JsonProperty("aam_rules")]
        public string? AamRules { get; set; }

        [JsonProperty("an_ad_space_limit")]
        public long? AnAdSpaceLimit { get; set; }

        [JsonProperty("an_platforms")]
        public List<string>? AnPlatforms { get; set; }

        [JsonProperty("android_key_hash")]
        public List<string>? AndroidKeyHash { get; set; }

        [JsonProperty("android_sdk_error_categories")]
        public List<Object>? AndroidSdkErrorCategories { get; set; }

        [JsonProperty("app_domains")]
        public List<string>? AppDomains { get; set; }

        [JsonProperty("app_events_config")]
        public Object? AppEventsConfig { get; set; }

        [JsonProperty("app_events_feature_bitmask")]
        public long? AppEventsFeatureBitmask { get; set; }

        [JsonProperty("app_events_session_timeout")]
        public long? AppEventsSessionTimeout { get; set; }

        [JsonProperty("app_install_tracked")]
        public bool? AppInstallTracked { get; set; }

        [JsonProperty("app_name")]
        public string? AppName { get; set; }

        [JsonProperty("app_signals_binding_ios")]
        public List<Object>? AppSignalsBindingIos { get; set; }

        [JsonProperty("app_type")]
        public long? AppType { get; set; }

        [JsonProperty("auth_dialog_data_help_url")]
        public string? AuthDialogDataHelpUrl { get; set; }

        [JsonProperty("auth_dialog_headline")]
        public string? AuthDialogHeadline { get; set; }

        [JsonProperty("auth_dialog_perms_explanation")]
        public string? AuthDialogPermsExplanation { get; set; }

        [JsonProperty("auth_referral_default_activity_privacy")]
        public string? AuthReferralDefaultActivityPrivacy { get; set; }

        [JsonProperty("auth_referral_enabled")]
        public long? AuthReferralEnabled { get; set; }

        [JsonProperty("auth_referral_extended_perms")]
        public List<string>? AuthReferralExtendedPerms { get; set; }

        [JsonProperty("auth_referral_friend_perms")]
        public List<string>? AuthReferralFriendPerms { get; set; }

        [JsonProperty("auth_referral_response_type")]
        public string? AuthReferralResponseType { get; set; }

        [JsonProperty("auth_referral_user_perms")]
        public List<string>? AuthReferralUserPerms { get; set; }

        [JsonProperty("auto_event_mapping_android")]
        public List<Object>? AutoEventMappingAndroid { get; set; }

        [JsonProperty("auto_event_mapping_ios")]
        public List<Object>? AutoEventMappingIos { get; set; }

        [JsonProperty("auto_event_setup_enabled")]
        public bool? AutoEventSetupEnabled { get; set; }

        [JsonProperty("auto_log_app_events_default")]
        public bool? AutoLogAppEventsDefault { get; set; }

        [JsonProperty("auto_log_app_events_enabled")]
        public bool? AutoLogAppEventsEnabled { get; set; }

        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("canvas_fluid_height")]
        public bool? CanvasFluidHeight { get; set; }

        [JsonProperty("canvas_fluid_width")]
        public long? CanvasFluidWidth { get; set; }

        [JsonProperty("canvas_url")]
        public string? CanvasUrl { get; set; }

        [JsonProperty("category")]
        public string? Category { get; set; }

        [JsonProperty("client_config")]
        public Dictionary<string, object>? ClientConfig { get; set; }

        [JsonProperty("company")]
        public string? Company { get; set; }

        [JsonProperty("configured_ios_sso")]
        public bool? ConfiguredIosSso { get; set; }

        [JsonProperty("contact_email")]
        public string? ContactEmail { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("creator_uid")]
        public string? CreatorUid { get; set; }

        [JsonProperty("daily_active_users")]
        public string? DailyActiveUsers { get; set; }

        [JsonProperty("daily_active_users_rank")]
        public long? DailyActiveUsersRank { get; set; }

        [JsonProperty("deauth_callback_url")]
        public string? DeauthCallbackUrl { get; set; }

        [JsonProperty("default_share_mode")]
        public string? DefaultShareMode { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("enigma_config")]
        public Object? EnigmaConfig { get; set; }

        [JsonProperty("financial_id")]
        public string? FinancialId { get; set; }

        [JsonProperty("gdpv4_chrome_custom_tabs_enabled")]
        public bool? Gdpv4ChromeCustomTabsEnabled { get; set; }

        [JsonProperty("gdpv4_enabled")]
        public bool? Gdpv4Enabled { get; set; }

        [JsonProperty("gdpv4_nux_content")]
        public string? Gdpv4NuxContent { get; set; }

        [JsonProperty("gdpv4_nux_enabled")]
        public bool? Gdpv4NuxEnabled { get; set; }

        [JsonProperty("has_messenger_product")]
        public bool? HasMessengerProduct { get; set; }

        [JsonProperty("hosting_url")]
        public string? HostingUrl { get; set; }

        [JsonProperty("icon_url")]
        public string? IconUrl { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ios_bundle_id")]
        public List<string>? IosBundleId { get; set; }

        [JsonProperty("ios_sdk_dialog_flows")]
        public Object? IosSdkDialogFlows { get; set; }

        [JsonProperty("ios_sdk_error_categories")]
        public List<Object>? IosSdkErrorCategories { get; set; }

        [JsonProperty("ios_sfvc_attr")]
        public bool? IosSfvcAttr { get; set; }

        [JsonProperty("ios_supports_native_proxy_auth_flow")]
        public bool? IosSupportsNativeProxyAuthFlow { get; set; }

        [JsonProperty("ios_supports_system_auth")]
        public bool? IosSupportsSystemAuth { get; set; }

        [JsonProperty("ipad_app_store_id")]
        public string? IpadAppStoreId { get; set; }

        [JsonProperty("iphone_app_store_id")]
        public string? IphoneAppStoreId { get; set; }

        [JsonProperty("latest_sdk_version")]
        public Object? LatestSdkVersion { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("logging_token")]
        public string? LoggingToken { get; set; }

        [JsonProperty("logo_url")]
        public string? LogoUrl { get; set; }

        [JsonProperty("migrations")]
        public Dictionary<string, bool>? Migrations { get; set; }

        [JsonProperty("mobile_profile_section_url")]
        public string? MobileProfileSectionUrl { get; set; }

        [JsonProperty("mobile_web_url")]
        public string? MobileWebUrl { get; set; }

        [JsonProperty("monthly_active_users")]
        public string? MonthlyActiveUsers { get; set; }

        [JsonProperty("monthly_active_users_rank")]
        public long? MonthlyActiveUsersRank { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("namespace")]
        public string? Namespace { get; set; }

        [JsonProperty("object_store_urls")]
        public Object? ObjectStoreUrls { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("page_tab_default_name")]
        public string? PageTabDefaultName { get; set; }

        [JsonProperty("page_tab_url")]
        public string? PageTabUrl { get; set; }

        [JsonProperty("photo_url")]
        public string? PhotoUrl { get; set; }

        [JsonProperty("privacy_policy_url")]
        public string? PrivacyPolicyUrl { get; set; }

        [JsonProperty("profile_section_url")]
        public string? ProfileSectionUrl { get; set; }

        [JsonProperty("property_id")]
        public string? PropertyId { get; set; }

        [JsonProperty("protected_mode_rules")]
        public Object? ProtectedModeRules { get; set; }

        [JsonProperty("real_time_mode_devices")]
        public List<string>? RealTimeModeDevices { get; set; }

        [JsonProperty("restrictions")]
        public Object? Restrictions { get; set; }

        [JsonProperty("restrictive_data_filter_params")]
        public string? RestrictiveDataFilterParams { get; set; }

        [JsonProperty("restrictive_data_filter_rules")]
        public string? RestrictiveDataFilterRules { get; set; }

        [JsonProperty("sdk_update_message")]
        public string? SdkUpdateMessage { get; set; }

        [JsonProperty("seamless_login")]
        public long? SeamlessLogin { get; set; }

        [JsonProperty("secure_canvas_url")]
        public string? SecureCanvasUrl { get; set; }

        [JsonProperty("secure_page_tab_url")]
        public string? SecurePageTabUrl { get; set; }

        [JsonProperty("server_ip_whitelist")]
        public string? ServerIpWhitelist { get; set; }

        [JsonProperty("smart_login_bookmark_icon_url")]
        public string? SmartLoginBookmarkIconUrl { get; set; }

        [JsonProperty("smart_login_menu_icon_url")]
        public string? SmartLoginMenuIconUrl { get; set; }

        [JsonProperty("social_discovery")]
        public long? SocialDiscovery { get; set; }

        [JsonProperty("subcategory")]
        public string? Subcategory { get; set; }

        [JsonProperty("suggested_events_setting")]
        public string? SuggestedEventsSetting { get; set; }

        [JsonProperty("supported_platforms")]
        public List<SupportedPlatforms>? SupportedPlatforms { get; set; }

        [JsonProperty("supports_apprequests_fast_app_switch")]
        public Object? SupportsApprequestsFastAppSwitch { get; set; }

        [JsonProperty("supports_attribution")]
        public bool? SupportsAttribution { get; set; }

        [JsonProperty("supports_implicit_sdk_logging")]
        public bool? SupportsImplicitSdkLogging { get; set; }

        [JsonProperty("suppress_native_ios_gdp")]
        public bool? SuppressNativeIosGdp { get; set; }

        [JsonProperty("terms_of_service_url")]
        public string? TermsOfServiceUrl { get; set; }

        [JsonProperty("url_scheme_suffix")]
        public string? UrlSchemeSuffix { get; set; }

        [JsonProperty("user_support_email")]
        public string? UserSupportEmail { get; set; }

        [JsonProperty("user_support_url")]
        public string? UserSupportUrl { get; set; }

        [JsonProperty("website_url")]
        public string? WebsiteUrl { get; set; }

        [JsonProperty("weekly_active_users")]
        public string? WeeklyActiveUsers { get; set; }

        public Application()
        {
        }

        public Application(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class SupportedPlatforms
        {
            public const string Amazon = "AMAZON";
            public const string Android = "ANDROID";
            public const string Canvas = "CANVAS";
            public const string Gameroom = "GAMEROOM";
            public const string InstantGame = "INSTANT_GAME";
            public const string Ipad = "IPAD";
            public const string Iphone = "IPHONE";
            public const string MobileWeb = "MOBILE_WEB";
            public const string Oculus = "OCULUS";
            public const string Samsung = "SAMSUNG";
            public const string SupplementaryImages = "SUPPLEMENTARY_IMAGES";
            public const string Web = "WEB";
            public const string Windows = "WINDOWS";
            public const string Xiaomi = "XIAOMI";
        }

        public class AnPlatforms
        {
            public const string Android = "ANDROID";
            public const string Desktop = "DESKTOP";
            public const string Galaxy = "GALAXY";
            public const string InstantArticles = "INSTANT_ARTICLES";
            public const string Ios = "IOS";
            public const string MobileWeb = "MOBILE_WEB";
            public const string Oculus = "OCULUS";
            public const string Unknown = "UNKNOWN";
            public const string Xiaomi = "XIAOMI";
        }

        public class Platform
        {
            public const string Android = "ANDROID";
            public const string Ios = "IOS";
        }

        public class RequestType
        {
            public const string AppIndexing = "APP_INDEXING";
            public const string ButtonSampling = "BUTTON_SAMPLING";
            public const string Plugin = "PLUGIN";
        }

        public class MutationMethod
        {
            public const string Add = "ADD";
            public const string Delete = "DELETE";
            public const string Replace = "REPLACE";
        }

        public class PostMethod
        {
            public const string Codeless = "CODELESS";
            public const string Eymt = "EYMT";
        }

        public class OwnerPermissions
        {
            public const string Develop = "DEVELOP";
            public const string Manage = "MANAGE";
            public const string ManageExtensions = "MANAGE_EXTENSIONS";
            public const string ManagePhone = "MANAGE_PHONE";
            public const string ManagePhoneAssets = "MANAGE_PHONE_ASSETS";
            public const string ManageTemplates = "MANAGE_TEMPLATES";
            public const string Messaging = "MESSAGING";
            public const string ViewCost = "VIEW_COST";
            public const string ViewPhoneAssets = "VIEW_PHONE_ASSETS";
            public const string ViewTemplates = "VIEW_TEMPLATES";
        }

        public class PartnerPermissions
        {
            public const string Develop = "DEVELOP";
            public const string Manage = "MANAGE";
            public const string ManageExtensions = "MANAGE_EXTENSIONS";
            public const string ManagePhone = "MANAGE_PHONE";
            public const string ManagePhoneAssets = "MANAGE_PHONE_ASSETS";
            public const string ManageTemplates = "MANAGE_TEMPLATES";
            public const string Messaging = "MESSAGING";
            public const string ViewCost = "VIEW_COST";
            public const string ViewPhoneAssets = "VIEW_PHONE_ASSETS";
            public const string ViewTemplates = "VIEW_TEMPLATES";
        }

        public class Type
        {
            public const string TestUsers = "test-users";
        }

        public class Event
        {
            public const string CustomAppEvents = "CUSTOM_APP_EVENTS";
            public const string DeferredAppLink = "DEFERRED_APP_LINK";
            public const string MobileAppInstall = "MOBILE_APP_INSTALL";
        }

        public class UserIdType
        {
            public const string InstantGamesPlayerId = "INSTANT_GAMES_PLAYER_ID";
        }

        public class Status
        {
            public const string Live = "live";
            public const string Unapproved = "unapproved";
        }

        public class SessionType
        {
            public const string Attachment = "attachment";
        }

        public class Role
        {
            public const string Owner = "OWNER";
            public const string Partner = "PARTNER";
        }

        public async Task<Application> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "adnetwork_applications";
            return await ((Business)APINode.FromId(parentId, typeof(Business), this.Context)).CreateAdNetworkApplicationAsync(fields, parameters);
        }

    }
}
