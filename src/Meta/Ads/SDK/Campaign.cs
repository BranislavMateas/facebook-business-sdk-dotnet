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
    public class Campaign : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("adlabels")]
        public List<AdLabel>? Adlabels { get; set; }

        [JsonProperty("advantage_state_info")]
        public AdCampaignGroupAdvantageState? AdvantageStateInfo { get; set; }

        [JsonProperty("bid_strategy")]
        public BidStrategy? BidStrategy { get; set; }

        [JsonProperty("boosted_object_id")]
        public string? BoostedObjectId { get; set; }

        [JsonProperty("brand_lift_studies")]
        public List<AdStudy>? BrandLiftStudies { get; set; }

        [JsonProperty("budget_rebalance_flag")]
        public bool? BudgetRebalanceFlag { get; set; }

        [JsonProperty("budget_remaining")]
        public string? BudgetRemaining { get; set; }

        [JsonProperty("buying_type")]
        public string? BuyingType { get; set; }

        [JsonProperty("campaign_group_active_time")]
        public string? CampaignGroupActiveTime { get; set; }

        [JsonProperty("can_create_brand_lift_study")]
        public bool? CanCreateBrandLiftStudy { get; set; }

        [JsonProperty("can_use_spend_cap")]
        public bool? CanUseSpendCap { get; set; }

        [JsonProperty("configured_status")]
        public ConfiguredStatus? ConfiguredStatus { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("daily_budget")]
        public string? DailyBudget { get; set; }

        [JsonProperty("effective_status")]
        public EffectiveStatus? EffectiveStatus { get; set; }

        [JsonProperty("has_secondary_skadnetwork_reporting")]
        public bool? HasSecondarySkadnetworkReporting { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_adset_budget_sharing_enabled")]
        public bool? IsAdsetBudgetSharingEnabled { get; set; }

        [JsonProperty("is_budget_schedule_enabled")]
        public bool? IsBudgetScheduleEnabled { get; set; }

        [JsonProperty("is_direct_send_campaign")]
        public bool? IsDirectSendCampaign { get; set; }

        [JsonProperty("is_message_campaign")]
        public bool? IsMessageCampaign { get; set; }

        [JsonProperty("is_skadnetwork_attribution")]
        public bool? IsSkadnetworkAttribution { get; set; }

        [JsonProperty("issues_info")]
        public List<AdCampaignIssuesInfo>? IssuesInfo { get; set; }

        [JsonProperty("last_budget_toggling_time")]
        public string? LastBudgetTogglingTime { get; set; }

        [JsonProperty("lifetime_budget")]
        public string? LifetimeBudget { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("objective")]
        public string? Objective { get; set; }

        [JsonProperty("pacing_type")]
        public List<string>? PacingType { get; set; }

        [JsonProperty("primary_attribution")]
        public string? PrimaryAttribution { get; set; }

        [JsonProperty("promoted_object")]
        public AdPromotedObject? PromotedObject { get; set; }

        [JsonProperty("recommendations")]
        public List<AdRecommendation>? Recommendations { get; set; }

        [JsonProperty("smart_promotion_type")]
        public string? SmartPromotionType { get; set; }

        [JsonProperty("source_campaign")]
        public Campaign? SourceCampaign { get; set; }

        [JsonProperty("source_campaign_id")]
        public string? SourceCampaignId { get; set; }

        [JsonProperty("source_recommendation_type")]
        public string? SourceRecommendationType { get; set; }

        [JsonProperty("special_ad_categories")]
        public List<string>? SpecialAdCategories { get; set; }

        [JsonProperty("special_ad_category")]
        public string? SpecialAdCategory { get; set; }

        [JsonProperty("special_ad_category_country")]
        public List<string>? SpecialAdCategoryCountry { get; set; }

        [JsonProperty("spend_cap")]
        public string? SpendCap { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        [JsonProperty("status")]
        public Status? Status { get; set; }

        [JsonProperty("stop_time")]
        public string? StopTime { get; set; }

        [JsonProperty("topline_id")]
        public string? ToplineId { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        public Campaign()
        {
        }

        public Campaign(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class BidStrategy
        {
            public const string CostCap = "COST_CAP";
            public const string LowestCostWithoutCap = "LOWEST_COST_WITHOUT_CAP";
            public const string LowestCostWithBidCap = "LOWEST_COST_WITH_BID_CAP";
            public const string LowestCostWithMinRoas = "LOWEST_COST_WITH_MIN_ROAS";
        }

        public class ConfiguredStatus
        {
            public const string Active = "ACTIVE";
            public const string Archived = "ARCHIVED";
            public const string Deleted = "DELETED";
            public const string Paused = "PAUSED";
        }

        public class EffectiveStatus
        {
            public const string Active = "ACTIVE";
            public const string Archived = "ARCHIVED";
            public const string Deleted = "DELETED";
            public const string InProcess = "IN_PROCESS";
            public const string Paused = "PAUSED";
            public const string WithIssues = "WITH_ISSUES";
        }

        public class Status
        {
            public const string Active = "ACTIVE";
            public const string Archived = "ARCHIVED";
            public const string Deleted = "DELETED";
            public const string Paused = "PAUSED";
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

        public class ExecutionOptions
        {
            public const string IncludeRecommendations = "include_recommendations";
            public const string ValidateOnly = "validate_only";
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

        public class SmartPromotionType
        {
            public const string GuidedCreation = "GUIDED_CREATION";
            public const string SmartAppPromotion = "SMART_APP_PROMOTION";
        }

        public class SpecialAdCategories
        {
            public const string Credit = "CREDIT";
            public const string Employment = "EMPLOYMENT";
            public const string FinancialProductsServices = "FINANCIAL_PRODUCTS_SERVICES";
            public const string Housing = "HOUSING";
            public const string IssuesElectionsPolitics = "ISSUES_ELECTIONS_POLITICS";
            public const string None = "NONE";
            public const string OnlineGamblingAndGaming = "ONLINE_GAMBLING_AND_GAMING";
        }

        public class SpecialAdCategoryCountry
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

        public class Operator
        {
            public const string All = "ALL";
            public const string Any = "ANY";
        }

        public class SpecialAdCategory
        {
            public const string Credit = "CREDIT";
            public const string Employment = "EMPLOYMENT";
            public const string FinancialProductsServices = "FINANCIAL_PRODUCTS_SERVICES";
            public const string Housing = "HOUSING";
            public const string IssuesElectionsPolitics = "ISSUES_ELECTIONS_POLITICS";
            public const string None = "NONE";
            public const string OnlineGamblingAndGaming = "ONLINE_GAMBLING_AND_GAMING";
        }

        public class StatusOption
        {
            public const string Active = "ACTIVE";
            public const string InheritedFromSource = "INHERITED_FROM_SOURCE";
            public const string Paused = "PAUSED";
        }

        public async Task<Campaign> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "campaigns";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateCampaignAsync(fields, parameters);
        }

        public async Task<Campaign> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<Campaign> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<Campaign>();
        }

    }
}
