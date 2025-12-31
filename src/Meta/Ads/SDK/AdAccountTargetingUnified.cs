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
    public class AdAccountTargetingUnified : APINode
    {
        [JsonProperty("audience_size_lower_bound")]
        public long? AudienceSizeLowerBound { get; set; }

        [JsonProperty("audience_size_upper_bound")]
        public long? AudienceSizeUpperBound { get; set; }

        [JsonProperty("conversion_lift")]
        public double? ConversionLift { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("img")]
        public string? Img { get; set; }

        [JsonProperty("info")]
        public string? Info { get; set; }

        [JsonProperty("info_title")]
        public string? InfoTitle { get; set; }

        [JsonProperty("is_recommendation")]
        public bool? IsRecommendation { get; set; }

        [JsonProperty("key")]
        public string? Key { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("parent")]
        public string? Parent { get; set; }

        [JsonProperty("partner")]
        public string? Partner { get; set; }

        [JsonProperty("path")]
        public List<string>? Path { get; set; }

        [JsonProperty("performance_rating")]
        public long? PerformanceRating { get; set; }

        [JsonProperty("raw_name")]
        public string? RawName { get; set; }

        [JsonProperty("recommendation_model")]
        public string? RecommendationModel { get; set; }

        [JsonProperty("search_interest_id")]
        public string? SearchInterestId { get; set; }

        [JsonProperty("source")]
        public string? Source { get; set; }

        [JsonProperty("spend")]
        public double? Spend { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("valid")]
        public bool? Valid { get; set; }

        public AdAccountTargetingUnified()
        {
        }

        public class LimitType
        {
            public const string Behaviors = "behaviors";
            public const string CollegeYears = "college_years";
            public const string EducationMajors = "education_majors";
            public const string EducationSchools = "education_schools";
            public const string EducationStatuses = "education_statuses";
            public const string EthnicAffinity = "ethnic_affinity";
            public const string FamilyStatuses = "family_statuses";
            public const string Generation = "generation";
            public const string HomeOwnership = "home_ownership";
            public const string HomeType = "home_type";
            public const string HomeValue = "home_value";
            public const string HouseholdComposition = "household_composition";
            public const string Income = "income";
            public const string Industries = "industries";
            public const string InterestedIn = "interested_in";
            public const string Interests = "interests";
            public const string LifeEvents = "life_events";
            public const string LocationCategories = "location_categories";
            public const string Moms = "moms";
            public const string NetWorth = "net_worth";
            public const string OfficeType = "office_type";
            public const string Politics = "politics";
            public const string RelationshipStatuses = "relationship_statuses";
            public const string UserAdclusters = "user_adclusters";
            public const string WorkEmployers = "work_employers";
            public const string WorkPositions = "work_positions";
        }

        public class RegulatedCategories
        {
            public const string Credit = "CREDIT";
            public const string Employment = "EMPLOYMENT";
            public const string FinancialProductsServices = "FINANCIAL_PRODUCTS_SERVICES";
            public const string Housing = "HOUSING";
            public const string IssuesElectionsPolitics = "ISSUES_ELECTIONS_POLITICS";
            public const string None = "NONE";
            public const string OnlineGamblingAndGaming = "ONLINE_GAMBLING_AND_GAMING";
        }

        public class RegulatedCountries
        {
            public const string Ac = "AC";
            public const string Ad = "AD";
            public const string Ae = "AE";
            public const string Af = "AF";
            public const string Ag = "AG";
            public const string Ai = "AI";
            public const string Al = "AL";
            public const string Am = "AM";
            public const string An = "AN";
            public const string Ao = "AO";
            public const string Aq = "AQ";
            public const string Ar = "AR";
            public const string As = "AS";
            public const string At = "AT";
            public const string Au = "AU";
            public const string Aw = "AW";
            public const string Ax = "AX";
            public const string Az = "AZ";
            public const string Ba = "BA";
            public const string Bb = "BB";
            public const string Bd = "BD";
            public const string Be = "BE";
            public const string Bf = "BF";
            public const string Bg = "BG";
            public const string Bh = "BH";
            public const string Bi = "BI";
            public const string Bj = "BJ";
            public const string Bl = "BL";
            public const string Bm = "BM";
            public const string Bn = "BN";
            public const string Bo = "BO";
            public const string Bq = "BQ";
            public const string Br = "BR";
            public const string Bs = "BS";
            public const string Bt = "BT";
            public const string Bv = "BV";
            public const string Bw = "BW";
            public const string By = "BY";
            public const string Bz = "BZ";
            public const string Ca = "CA";
            public const string Cc = "CC";
            public const string Cd = "CD";
            public const string Cf = "CF";
            public const string Cg = "CG";
            public const string Ch = "CH";
            public const string Ci = "CI";
            public const string Ck = "CK";
            public const string Cl = "CL";
            public const string Cm = "CM";
            public const string Cn = "CN";
            public const string Co = "CO";
            public const string Cr = "CR";
            public const string Cu = "CU";
            public const string Cv = "CV";
            public const string Cw = "CW";
            public const string Cx = "CX";
            public const string Cy = "CY";
            public const string Cz = "CZ";
            public const string De = "DE";
            public const string Dj = "DJ";
            public const string Dk = "DK";
            public const string Dm = "DM";
            public const string Do = "DO";
            public const string Dz = "DZ";
            public const string Ec = "EC";
            public const string Ee = "EE";
            public const string Eg = "EG";
            public const string Eh = "EH";
            public const string Er = "ER";
            public const string Es = "ES";
            public const string Et = "ET";
            public const string Fi = "FI";
            public const string Fj = "FJ";
            public const string Fk = "FK";
            public const string Fm = "FM";
            public const string Fo = "FO";
            public const string Fr = "FR";
            public const string Ga = "GA";
            public const string Gb = "GB";
            public const string Gd = "GD";
            public const string Ge = "GE";
            public const string Gf = "GF";
            public const string Gg = "GG";
            public const string Gh = "GH";
            public const string Gi = "GI";
            public const string Gl = "GL";
            public const string Gm = "GM";
            public const string Gn = "GN";
            public const string Gp = "GP";
            public const string Gq = "GQ";
            public const string Gr = "GR";
            public const string Gs = "GS";
            public const string Gt = "GT";
            public const string Gu = "GU";
            public const string Gw = "GW";
            public const string Gy = "GY";
            public const string Hk = "HK";
            public const string Hm = "HM";
            public const string Hn = "HN";
            public const string Hr = "HR";
            public const string Ht = "HT";
            public const string Hu = "HU";
            public const string Id = "ID";
            public const string Ie = "IE";
            public const string Il = "IL";
            public const string Im = "IM";
            public const string In = "IN";
            public const string Io = "IO";
            public const string Iq = "IQ";
            public const string Ir = "IR";
            public const string Is = "IS";
            public const string It = "IT";
            public const string Je = "JE";
            public const string Jm = "JM";
            public const string Jo = "JO";
            public const string Jp = "JP";
            public const string Ke = "KE";
            public const string Kg = "KG";
            public const string Kh = "KH";
            public const string Ki = "KI";
            public const string Km = "KM";
            public const string Kn = "KN";
            public const string Kp = "KP";
            public const string Kr = "KR";
            public const string Kw = "KW";
            public const string Ky = "KY";
            public const string Kz = "KZ";
            public const string La = "LA";
            public const string Lb = "LB";
            public const string Lc = "LC";
            public const string Li = "LI";
            public const string Lk = "LK";
            public const string Lr = "LR";
            public const string Ls = "LS";
            public const string Lt = "LT";
            public const string Lu = "LU";
            public const string Lv = "LV";
            public const string Ly = "LY";
            public const string Ma = "MA";
            public const string Mc = "MC";
            public const string Md = "MD";
            public const string Me = "ME";
            public const string Mf = "MF";
            public const string Mg = "MG";
            public const string Mh = "MH";
            public const string Mk = "MK";
            public const string Ml = "ML";
            public const string Mm = "MM";
            public const string Mn = "MN";
            public const string Mo = "MO";
            public const string Mp = "MP";
            public const string Mq = "MQ";
            public const string Mr = "MR";
            public const string Ms = "MS";
            public const string Mt = "MT";
            public const string Mu = "MU";
            public const string Mv = "MV";
            public const string Mw = "MW";
            public const string Mx = "MX";
            public const string My = "MY";
            public const string Mz = "MZ";
            public const string Na = "NA";
            public const string Nc = "NC";
            public const string Ne = "NE";
            public const string Nf = "NF";
            public const string Ng = "NG";
            public const string Ni = "NI";
            public const string Nl = "NL";
            public const string No = "NO";
            public const string Np = "NP";
            public const string Nr = "NR";
            public const string Nu = "NU";
            public const string Nz = "NZ";
            public const string Om = "OM";
            public const string Pa = "PA";
            public const string Pe = "PE";
            public const string Pf = "PF";
            public const string Pg = "PG";
            public const string Ph = "PH";
            public const string Pk = "PK";
            public const string Pl = "PL";
            public const string Pm = "PM";
            public const string Pn = "PN";
            public const string Pr = "PR";
            public const string Ps = "PS";
            public const string Pt = "PT";
            public const string Pw = "PW";
            public const string Py = "PY";
            public const string Qa = "QA";
            public const string Re = "RE";
            public const string Ro = "RO";
            public const string Rs = "RS";
            public const string Ru = "RU";
            public const string Rw = "RW";
            public const string Sa = "SA";
            public const string Sb = "SB";
            public const string Sc = "SC";
            public const string Sd = "SD";
            public const string Se = "SE";
            public const string Sg = "SG";
            public const string Sh = "SH";
            public const string Si = "SI";
            public const string Sj = "SJ";
            public const string Sk = "SK";
            public const string Sl = "SL";
            public const string Sm = "SM";
            public const string Sn = "SN";
            public const string So = "SO";
            public const string Sr = "SR";
            public const string Ss = "SS";
            public const string St = "ST";
            public const string Sv = "SV";
            public const string Sx = "SX";
            public const string Sy = "SY";
            public const string Sz = "SZ";
            public const string Tc = "TC";
            public const string Td = "TD";
            public const string Tf = "TF";
            public const string Tg = "TG";
            public const string Th = "TH";
            public const string Tj = "TJ";
            public const string Tk = "TK";
            public const string Tl = "TL";
            public const string Tm = "TM";
            public const string Tn = "TN";
            public const string To = "TO";
            public const string Tr = "TR";
            public const string Tt = "TT";
            public const string Tv = "TV";
            public const string Tw = "TW";
            public const string Tz = "TZ";
            public const string Ua = "UA";
            public const string Ug = "UG";
            public const string Um = "UM";
            public const string Us = "US";
            public const string Uy = "UY";
            public const string Uz = "UZ";
            public const string Va = "VA";
            public const string Vc = "VC";
            public const string Ve = "VE";
            public const string Vg = "VG";
            public const string Vi = "VI";
            public const string Vn = "VN";
            public const string Vu = "VU";
            public const string Wf = "WF";
            public const string Ws = "WS";
            public const string Xk = "XK";
            public const string Ye = "YE";
            public const string Yt = "YT";
            public const string Za = "ZA";
            public const string Zm = "ZM";
            public const string Zw = "ZW";
        }

        public class WhitelistedTypes
        {
            public const string AdgroupId = "adgroup_id";
            public const string AgeMax = "age_max";
            public const string AgeMin = "age_min";
            public const string AgeRange = "age_range";
            public const string AlternateAutoTargetingOption = "alternate_auto_targeting_option";
            public const string AppInstallState = "app_install_state";
            public const string AudienceNetworkPositions = "audience_network_positions";
            public const string Behaviors = "behaviors";
            public const string BrandSafetyContentFilterLevels = "brand_safety_content_filter_levels";
            public const string BrandSafetyContentSeverityLevels = "brand_safety_content_severity_levels";
            public const string CafeCaContractionTargetingSignal = "cafe_ca_contraction_targeting_signal";
            public const string CafeCaExpansionTargetingSignal = "cafe_ca_expansion_targeting_signal";
            public const string CatalogBasedTargeting = "catalog_based_targeting";
            public const string Cities = "cities";
            public const string CityKeys = "city_keys";
            public const string CollegeYears = "college_years";
            public const string ConjunctiveUserAdclusters = "conjunctive_user_adclusters";
            public const string Connections = "connections";
            public const string ContextualTargetingCategories = "contextual_targeting_categories";
            public const string Countries = "countries";
            public const string Country = "country";
            public const string CountryGroups = "country_groups";
            public const string CustomAudiences = "custom_audiences";
            public const string DevicePlatforms = "device_platforms";
            public const string DirectInstallDevices = "direct_install_devices";
            public const string DtConsolidationState = "dt_consolidation_state";
            public const string DynamicAudienceIds = "dynamic_audience_ids";
            public const string EducationMajors = "education_majors";
            public const string EducationSchools = "education_schools";
            public const string EducationStatuses = "education_statuses";
            public const string EffectiveAudienceNetworkPositions = "effective_audience_network_positions";
            public const string EffectiveDevicePlatforms = "effective_device_platforms";
            public const string EffectiveFacebookPositions = "effective_facebook_positions";
            public const string EffectiveInstagramPositions = "effective_instagram_positions";
            public const string EffectiveMessengerPositions = "effective_messenger_positions";
            public const string EffectiveOculusPositions = "effective_oculus_positions";
            public const string EffectivePublisherPlatforms = "effective_publisher_platforms";
            public const string EffectiveThreadsPositions = "effective_threads_positions";
            public const string EffectiveWhatsappPositions = "effective_whatsapp_positions";
            public const string EngagementSpecs = "engagement_specs";
            public const string EthnicAffinity = "ethnic_affinity";
            public const string ExcludePreviousDays = "exclude_previous_days";
            public const string ExcludeReachedSince = "exclude_reached_since";
            public const string ExcludedBrandSafetyContentTypes = "excluded_brand_safety_content_types";
            public const string ExcludedConnections = "excluded_connections";
            public const string ExcludedCustomAudiences = "excluded_custom_audiences";
            public const string ExcludedDynamicAudienceIds = "excluded_dynamic_audience_ids";
            public const string ExcludedEngagementSpecs = "excluded_engagement_specs";
            public const string ExcludedGeoLocations = "excluded_geo_locations";
            public const string ExcludedMobileDeviceModel = "excluded_mobile_device_model";
            public const string ExcludedProductAudienceSpecs = "excluded_product_audience_specs";
            public const string ExcludedPublisherCategories = "excluded_publisher_categories";
            public const string ExcludedPublisherListIds = "excluded_publisher_list_ids";
            public const string ExcludedUserAdclusters = "excluded_user_adclusters";
            public const string ExcludedUserDevice = "excluded_user_device";
            public const string Exclusions = "exclusions";
            public const string ExpandedImplicitCustomAudiences = "expanded_implicit_custom_audiences";
            public const string FacebookPositions = "facebook_positions";
            public const string FamilyStatuses = "family_statuses";
            public const string FbDealId = "fb_deal_id";
            public const string FlexibleSpec = "flexible_spec";
            public const string FollowProfiles = "follow_profiles";
            public const string FollowProfilesNegative = "follow_profiles_negative";
            public const string Format = "format";
            public const string FriendsOfConnections = "friends_of_connections";
            public const string Gatekeepers = "gatekeepers";
            public const string Genders = "genders";
            public const string Generation = "generation";
            public const string GeoLocations = "geo_locations";
            public const string HomeOwnership = "home_ownership";
            public const string HomeType = "home_type";
            public const string HomeValue = "home_value";
            public const string HouseholdComposition = "household_composition";
            public const string HouseholdIncome = "household_income";
            public const string Id = "id";
            public const string Income = "income";
            public const string Industries = "industries";
            public const string InstagramHashtags = "instagram_hashtags";
            public const string InstagramPositions = "instagram_positions";
            public const string InstallStateApplication = "install_state_application";
            public const string InstreamVideoSkippableExcluded = "instream_video_skippable_excluded";
            public const string InstreamVideoSponsorshipPlacements = "instream_video_sponsorship_placements";
            public const string InterestDefaultsSource = "interest_defaults_source";
            public const string InterestedIn = "interested_in";
            public const string Interests = "interests";
            public const string IsInstagramDestinationAd = "is_instagram_destination_ad";
            public const string IsWhatsappDestinationAd = "is_whatsapp_destination_ad";
            public const string Keywords = "keywords";
            public const string LifeEvents = "life_events";
            public const string Locales = "locales";
            public const string LocationCategories = "location_categories";
            public const string LocationClusterIds = "location_cluster_ids";
            public const string LocationExpansion = "location_expansion";
            public const string MarketingMessageChannels = "marketing_message_channels";
            public const string MarketplaceProductCategories = "marketplace_product_categories";
            public const string MessengerPositions = "messenger_positions";
            public const string MobileDeviceModel = "mobile_device_model";
            public const string Moms = "moms";
            public const string NetWorth = "net_worth";
            public const string OculusPositions = "oculus_positions";
            public const string OfficeType = "office_type";
            public const string PageTypes = "page_types";
            public const string PlacePageSetIds = "place_page_set_ids";
            public const string PoliticalViews = "political_views";
            public const string Politics = "politics";
            public const string ProductAudienceSpecs = "product_audience_specs";
            public const string ProspectingAudience = "prospecting_audience";
            public const string PublisherPlatforms = "publisher_platforms";
            public const string Radius = "radius";
            public const string RegionKeys = "region_keys";
            public const string Regions = "regions";
            public const string RelationshipStatuses = "relationship_statuses";
            public const string RtbFlag = "rtb_flag";
            public const string SiteCategory = "site_category";
            public const string SubscriberUniverse = "subscriber_universe";
            public const string TafeCaMitigationStrategy = "tafe_ca_mitigation_strategy";
            public const string TargetingAutomation = "targeting_automation";
            public const string TargetingOptimization = "targeting_optimization";
            public const string TargetingRelaxationTypes = "targeting_relaxation_types";
            public const string ThreadsPositions = "threads_positions";
            public const string Timezones = "timezones";
            public const string Topic = "topic";
            public const string Trending = "trending";
            public const string UserAdclusters = "user_adclusters";
            public const string UserAgeUnknown = "user_age_unknown";
            public const string UserDevice = "user_device";
            public const string UserEvent = "user_event";
            public const string UserOs = "user_os";
            public const string UserPageThreads = "user_page_threads";
            public const string UserPageThreadsExcluded = "user_page_threads_excluded";
            public const string WhatsappPositions = "whatsapp_positions";
            public const string WirelessCarrier = "wireless_carrier";
            public const string WorkEmployers = "work_employers";
            public const string WorkPositions = "work_positions";
            public const string Zips = "zips";
        }

        public class AppStore
        {
            public const string AllAppStoresForAndroidAndIos = "all_app_stores_for_android_and_ios";
            public const string AmazonAppStore = "amazon_app_store";
            public const string ApkMirror = "apk_mirror";
            public const string ApkMonk = "apk_monk";
            public const string ApkPure = "apk_pure";
            public const string AptoideA1Store = "aptoide_a1_store";
            public const string BemobiMobileStore = "bemobi_mobile_store";
            public const string DigitalTurbineStore = "digital_turbine_store";
            public const string DoesNotExist = "does_not_exist";
            public const string FbAndroidStore = "fb_android_store";
            public const string FbCanvas = "fb_canvas";
            public const string FbGameroom = "fb_gameroom";
            public const string GalaxyStore = "galaxy_store";
            public const string GooglePlay = "google_play";
            public const string InstantGame = "instant_game";
            public const string Itunes = "itunes";
            public const string ItunesIpad = "itunes_ipad";
            public const string NeonAndroidStore = "neon_android_store";
            public const string None = "none";
            public const string OculusAppStore = "oculus_app_store";
            public const string Oppo = "oppo";
            public const string RokuChannelStore = "roku_channel_store";
            public const string Uptodown = "uptodown";
            public const string Vivo = "vivo";
            public const string Windows10Store = "windows_10_store";
            public const string WindowsStore = "windows_store";
            public const string Xiaomi = "xiaomi";
        }

        public class Objective
        {
            public const string AppInstalls = "APP_INSTALLS";
            public const string BrandAwareness = "BRAND_AWARENESS";
            public const string Conversions = "CONVERSIONS";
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
        }

        public class Mode
        {
            public const string BestPerforming = "best_performing";
            public const string RecentlyUsed = "recently_used";
            public const string Related = "related";
            public const string Suggestions = "suggestions";
        }

    }
}
