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
    public class Business : APINode
    {
        [JsonProperty("block_offline_analytics")]
        public bool? BlockOfflineAnalytics { get; set; }

        [JsonProperty("collaborative_ads_managed_partner_business_info")]
        public ManagedPartnerBusiness? CollaborativeAdsManagedPartnerBusinessInfo { get; set; }

        [JsonProperty("collaborative_ads_managed_partner_eligibility")]
        public BusinessManagedPartnerEligibility? CollaborativeAdsManagedPartnerEligibility { get; set; }

        [JsonProperty("collaborative_ads_partner_premium_options")]
        public BusinessPartnerPremiumOptions? CollaborativeAdsPartnerPremiumOptions { get; set; }

        [JsonProperty("created_by")]
        public Object? CreatedBy { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("extended_updated_time")]
        public string? ExtendedUpdatedTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_hidden")]
        public bool? IsHidden { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("marketing_messages_onboarding_status")]
        public MarketingMessagesOnboardingStatus? MarketingMessagesOnboardingStatus { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("payment_account_id")]
        public string? PaymentAccountId { get; set; }

        [JsonProperty("primary_page")]
        public Page? PrimaryPage { get; set; }

        [JsonProperty("profile_picture_uri")]
        public string? ProfilePictureUri { get; set; }

        [JsonProperty("timezone_id")]
        public long? TimezoneId { get; set; }

        [JsonProperty("two_factor_type")]
        public string? TwoFactorType { get; set; }

        [JsonProperty("updated_by")]
        public Object? UpdatedBy { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("user_access_expire_time")]
        public string? UserAccessExpireTime { get; set; }

        [JsonProperty("verification_status")]
        public VerificationStatus? VerificationStatus { get; set; }

        [JsonProperty("vertical")]
        public string? Vertical { get; set; }

        [JsonProperty("vertical_id")]
        public long? VerticalId { get; set; }

        [JsonProperty("whatsapp_business_manager_messaging_limit")]
        public WhatsappBusinessManagerMessagingLimit? WhatsappBusinessManagerMessagingLimit { get; set; }

        public Business()
        {
        }

        public Business(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class VerificationStatus
        {
            public const string Expired = "expired";
            public const string Failed = "failed";
            public const string Ineligible = "ineligible";
            public const string NotVerified = "not_verified";
            public const string Pending = "pending";
            public const string PendingNeedMoreInfo = "pending_need_more_info";
            public const string PendingSubmission = "pending_submission";
            public const string Rejected = "rejected";
            public const string Revoked = "revoked";
            public const string Verified = "verified";
        }

        public class WhatsappBusinessManagerMessagingLimit
        {
            public const string Tier100k = "TIER_100K";
            public const string Tier10k = "TIER_10K";
            public const string Tier250 = "TIER_250";
            public const string Tier2k = "TIER_2K";
            public const string TierUnlimited = "TIER_UNLIMITED";
            public const string Untiered = "UNTIERED";
        }

        public class TwoFactorType
        {
            public const string AdminRequired = "admin_required";
            public const string AllRequired = "all_required";
            public const string None = "none";
        }

        public class Vertical
        {
            public const string Advertising = "ADVERTISING";
            public const string Automotive = "AUTOMOTIVE";
            public const string ConsumerPackagedGoods = "CONSUMER_PACKAGED_GOODS";
            public const string Ecommerce = "ECOMMERCE";
            public const string Education = "EDUCATION";
            public const string EnergyAndUtilities = "ENERGY_AND_UTILITIES";
            public const string EntertainmentAndMedia = "ENTERTAINMENT_AND_MEDIA";
            public const string FinancialServices = "FINANCIAL_SERVICES";
            public const string Gaming = "GAMING";
            public const string GovernmentAndPolitics = "GOVERNMENT_AND_POLITICS";
            public const string Health = "HEALTH";
            public const string Luxury = "LUXURY";
            public const string Marketing = "MARKETING";
            public const string NonProfit = "NON_PROFIT";
            public const string NotSet = "NOT_SET";
            public const string OrganizationsAndAssociations = "ORGANIZATIONS_AND_ASSOCIATIONS";
            public const string Other = "OTHER";
            public const string ProfessionalServices = "PROFESSIONAL_SERVICES";
            public const string Restaurant = "RESTAURANT";
            public const string Retail = "RETAIL";
            public const string Technology = "TECHNOLOGY";
            public const string Telecom = "TELECOM";
            public const string Travel = "TRAVEL";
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

        public class SurveyBusinessType
        {
            public const string Advertiser = "ADVERTISER";
            public const string Agency = "AGENCY";
            public const string AppDeveloper = "APP_DEVELOPER";
            public const string Publisher = "PUBLISHER";
        }

        public class TimezoneId
        {
            public const string 0 = "0";
            public const string 1 = "1";
            public const string 2 = "2";
            public const string 3 = "3";
            public const string 4 = "4";
            public const string 5 = "5";
            public const string 6 = "6";
            public const string 7 = "7";
            public const string 8 = "8";
            public const string 9 = "9";
            public const string 10 = "10";
            public const string 11 = "11";
            public const string 12 = "12";
            public const string 13 = "13";
            public const string 14 = "14";
            public const string 15 = "15";
            public const string 16 = "16";
            public const string 17 = "17";
            public const string 18 = "18";
            public const string 19 = "19";
            public const string 20 = "20";
            public const string 21 = "21";
            public const string 22 = "22";
            public const string 23 = "23";
            public const string 24 = "24";
            public const string 25 = "25";
            public const string 26 = "26";
            public const string 27 = "27";
            public const string 28 = "28";
            public const string 29 = "29";
            public const string 30 = "30";
            public const string 31 = "31";
            public const string 32 = "32";
            public const string 33 = "33";
            public const string 34 = "34";
            public const string 35 = "35";
            public const string 36 = "36";
            public const string 37 = "37";
            public const string 38 = "38";
            public const string 39 = "39";
            public const string 40 = "40";
            public const string 41 = "41";
            public const string 42 = "42";
            public const string 43 = "43";
            public const string 44 = "44";
            public const string 45 = "45";
            public const string 46 = "46";
            public const string 47 = "47";
            public const string 48 = "48";
            public const string 49 = "49";
            public const string 50 = "50";
            public const string 51 = "51";
            public const string 52 = "52";
            public const string 53 = "53";
            public const string 54 = "54";
            public const string 55 = "55";
            public const string 56 = "56";
            public const string 57 = "57";
            public const string 58 = "58";
            public const string 59 = "59";
            public const string 60 = "60";
            public const string 61 = "61";
            public const string 62 = "62";
            public const string 63 = "63";
            public const string 64 = "64";
            public const string 65 = "65";
            public const string 66 = "66";
            public const string 67 = "67";
            public const string 68 = "68";
            public const string 69 = "69";
            public const string 70 = "70";
            public const string 71 = "71";
            public const string 72 = "72";
            public const string 73 = "73";
            public const string 74 = "74";
            public const string 75 = "75";
            public const string 76 = "76";
            public const string 77 = "77";
            public const string 78 = "78";
            public const string 79 = "79";
            public const string 80 = "80";
            public const string 81 = "81";
            public const string 82 = "82";
            public const string 83 = "83";
            public const string 84 = "84";
            public const string 85 = "85";
            public const string 86 = "86";
            public const string 87 = "87";
            public const string 88 = "88";
            public const string 89 = "89";
            public const string 90 = "90";
            public const string 91 = "91";
            public const string 92 = "92";
            public const string 93 = "93";
            public const string 94 = "94";
            public const string 95 = "95";
            public const string 96 = "96";
            public const string 97 = "97";
            public const string 98 = "98";
            public const string 99 = "99";
            public const string 100 = "100";
            public const string 101 = "101";
            public const string 102 = "102";
            public const string 103 = "103";
            public const string 104 = "104";
            public const string 105 = "105";
            public const string 106 = "106";
            public const string 107 = "107";
            public const string 108 = "108";
            public const string 109 = "109";
            public const string 110 = "110";
            public const string 111 = "111";
            public const string 112 = "112";
            public const string 113 = "113";
            public const string 114 = "114";
            public const string 115 = "115";
            public const string 116 = "116";
            public const string 117 = "117";
            public const string 118 = "118";
            public const string 119 = "119";
            public const string 120 = "120";
            public const string 121 = "121";
            public const string 122 = "122";
            public const string 123 = "123";
            public const string 124 = "124";
            public const string 125 = "125";
            public const string 126 = "126";
            public const string 127 = "127";
            public const string 128 = "128";
            public const string 129 = "129";
            public const string 130 = "130";
            public const string 131 = "131";
            public const string 132 = "132";
            public const string 133 = "133";
            public const string 134 = "134";
            public const string 135 = "135";
            public const string 136 = "136";
            public const string 137 = "137";
            public const string 138 = "138";
            public const string 139 = "139";
            public const string 140 = "140";
            public const string 141 = "141";
            public const string 142 = "142";
            public const string 143 = "143";
            public const string 144 = "144";
            public const string 145 = "145";
            public const string 146 = "146";
            public const string 147 = "147";
            public const string 148 = "148";
            public const string 149 = "149";
            public const string 150 = "150";
            public const string 151 = "151";
            public const string 152 = "152";
            public const string 153 = "153";
            public const string 154 = "154";
            public const string 155 = "155";
            public const string 156 = "156";
            public const string 157 = "157";
            public const string 158 = "158";
            public const string 159 = "159";
            public const string 160 = "160";
            public const string 161 = "161";
            public const string 162 = "162";
            public const string 163 = "163";
            public const string 164 = "164";
            public const string 165 = "165";
            public const string 166 = "166";
            public const string 167 = "167";
            public const string 168 = "168";
            public const string 169 = "169";
            public const string 170 = "170";
            public const string 171 = "171";
            public const string 172 = "172";
            public const string 173 = "173";
            public const string 174 = "174";
            public const string 175 = "175";
            public const string 176 = "176";
            public const string 177 = "177";
            public const string 178 = "178";
            public const string 179 = "179";
            public const string 180 = "180";
            public const string 181 = "181";
            public const string 182 = "182";
            public const string 183 = "183";
            public const string 184 = "184";
            public const string 185 = "185";
            public const string 186 = "186";
            public const string 187 = "187";
            public const string 188 = "188";
            public const string 189 = "189";
            public const string 190 = "190";
            public const string 191 = "191";
            public const string 192 = "192";
            public const string 193 = "193";
            public const string 194 = "194";
            public const string 195 = "195";
            public const string 196 = "196";
            public const string 197 = "197";
            public const string 198 = "198";
            public const string 199 = "199";
            public const string 200 = "200";
            public const string 201 = "201";
            public const string 202 = "202";
            public const string 203 = "203";
            public const string 204 = "204";
            public const string 205 = "205";
            public const string 206 = "206";
            public const string 207 = "207";
            public const string 208 = "208";
            public const string 209 = "209";
            public const string 210 = "210";
            public const string 211 = "211";
            public const string 212 = "212";
            public const string 213 = "213";
            public const string 214 = "214";
            public const string 215 = "215";
            public const string 216 = "216";
            public const string 217 = "217";
            public const string 218 = "218";
            public const string 219 = "219";
            public const string 220 = "220";
            public const string 221 = "221";
            public const string 222 = "222";
            public const string 223 = "223";
            public const string 224 = "224";
            public const string 225 = "225";
            public const string 226 = "226";
            public const string 227 = "227";
            public const string 228 = "228";
            public const string 229 = "229";
            public const string 230 = "230";
            public const string 231 = "231";
            public const string 232 = "232";
            public const string 233 = "233";
            public const string 234 = "234";
            public const string 235 = "235";
            public const string 236 = "236";
            public const string 237 = "237";
            public const string 238 = "238";
            public const string 239 = "239";
            public const string 240 = "240";
            public const string 241 = "241";
            public const string 242 = "242";
            public const string 243 = "243";
            public const string 244 = "244";
            public const string 245 = "245";
            public const string 246 = "246";
            public const string 247 = "247";
            public const string 248 = "248";
            public const string 249 = "249";
            public const string 250 = "250";
            public const string 251 = "251";
            public const string 252 = "252";
            public const string 253 = "253";
            public const string 254 = "254";
            public const string 255 = "255";
            public const string 256 = "256";
            public const string 257 = "257";
            public const string 258 = "258";
            public const string 259 = "259";
            public const string 260 = "260";
            public const string 261 = "261";
            public const string 262 = "262";
            public const string 263 = "263";
            public const string 264 = "264";
            public const string 265 = "265";
            public const string 266 = "266";
            public const string 267 = "267";
            public const string 268 = "268";
            public const string 269 = "269";
            public const string 270 = "270";
            public const string 271 = "271";
            public const string 272 = "272";
            public const string 273 = "273";
            public const string 274 = "274";
            public const string 275 = "275";
            public const string 276 = "276";
            public const string 277 = "277";
            public const string 278 = "278";
            public const string 279 = "279";
            public const string 280 = "280";
            public const string 281 = "281";
            public const string 282 = "282";
            public const string 283 = "283";
            public const string 284 = "284";
            public const string 285 = "285";
            public const string 286 = "286";
            public const string 287 = "287";
            public const string 288 = "288";
            public const string 289 = "289";
            public const string 290 = "290";
            public const string 291 = "291";
            public const string 292 = "292";
            public const string 293 = "293";
            public const string 294 = "294";
            public const string 295 = "295";
            public const string 296 = "296";
            public const string 297 = "297";
            public const string 298 = "298";
            public const string 299 = "299";
            public const string 300 = "300";
            public const string 301 = "301";
            public const string 302 = "302";
            public const string 303 = "303";
            public const string 304 = "304";
            public const string 305 = "305";
            public const string 306 = "306";
            public const string 307 = "307";
            public const string 308 = "308";
            public const string 309 = "309";
            public const string 310 = "310";
            public const string 311 = "311";
            public const string 312 = "312";
            public const string 313 = "313";
            public const string 314 = "314";
            public const string 315 = "315";
            public const string 316 = "316";
            public const string 317 = "317";
            public const string 318 = "318";
            public const string 319 = "319";
            public const string 320 = "320";
            public const string 321 = "321";
            public const string 322 = "322";
            public const string 323 = "323";
            public const string 324 = "324";
            public const string 325 = "325";
            public const string 326 = "326";
            public const string 327 = "327";
            public const string 328 = "328";
            public const string 329 = "329";
            public const string 330 = "330";
            public const string 331 = "331";
            public const string 332 = "332";
            public const string 333 = "333";
            public const string 334 = "334";
            public const string 335 = "335";
            public const string 336 = "336";
            public const string 337 = "337";
            public const string 338 = "338";
            public const string 339 = "339";
            public const string 340 = "340";
            public const string 341 = "341";
            public const string 342 = "342";
            public const string 343 = "343";
            public const string 344 = "344";
            public const string 345 = "345";
            public const string 346 = "346";
            public const string 347 = "347";
            public const string 348 = "348";
            public const string 349 = "349";
            public const string 350 = "350";
            public const string 351 = "351";
            public const string 352 = "352";
            public const string 353 = "353";
            public const string 354 = "354";
            public const string 355 = "355";
            public const string 356 = "356";
            public const string 357 = "357";
            public const string 358 = "358";
            public const string 359 = "359";
            public const string 360 = "360";
            public const string 361 = "361";
            public const string 362 = "362";
            public const string 363 = "363";
            public const string 364 = "364";
            public const string 365 = "365";
            public const string 366 = "366";
            public const string 367 = "367";
            public const string 368 = "368";
            public const string 369 = "369";
            public const string 370 = "370";
            public const string 371 = "371";
            public const string 372 = "372";
            public const string 373 = "373";
            public const string 374 = "374";
            public const string 375 = "375";
            public const string 376 = "376";
            public const string 377 = "377";
            public const string 378 = "378";
            public const string 379 = "379";
            public const string 380 = "380";
            public const string 381 = "381";
            public const string 382 = "382";
            public const string 383 = "383";
            public const string 384 = "384";
            public const string 385 = "385";
            public const string 386 = "386";
            public const string 387 = "387";
            public const string 388 = "388";
            public const string 389 = "389";
            public const string 390 = "390";
            public const string 391 = "391";
            public const string 392 = "392";
            public const string 393 = "393";
            public const string 394 = "394";
            public const string 395 = "395";
            public const string 396 = "396";
            public const string 397 = "397";
            public const string 398 = "398";
            public const string 399 = "399";
            public const string 400 = "400";
            public const string 401 = "401";
            public const string 402 = "402";
            public const string 403 = "403";
            public const string 404 = "404";
            public const string 405 = "405";
            public const string 406 = "406";
            public const string 407 = "407";
            public const string 408 = "408";
            public const string 409 = "409";
            public const string 410 = "410";
            public const string 411 = "411";
            public const string 412 = "412";
            public const string 413 = "413";
            public const string 414 = "414";
            public const string 415 = "415";
            public const string 416 = "416";
            public const string 417 = "417";
            public const string 418 = "418";
            public const string 419 = "419";
            public const string 420 = "420";
            public const string 421 = "421";
            public const string 422 = "422";
            public const string 423 = "423";
            public const string 424 = "424";
            public const string 425 = "425";
            public const string 426 = "426";
            public const string 427 = "427";
            public const string 428 = "428";
            public const string 429 = "429";
            public const string 430 = "430";
            public const string 431 = "431";
            public const string 432 = "432";
            public const string 433 = "433";
            public const string 434 = "434";
            public const string 435 = "435";
            public const string 436 = "436";
            public const string 437 = "437";
            public const string 438 = "438";
            public const string 439 = "439";
            public const string 440 = "440";
            public const string 441 = "441";
            public const string 442 = "442";
            public const string 443 = "443";
            public const string 444 = "444";
            public const string 445 = "445";
            public const string 446 = "446";
            public const string 447 = "447";
            public const string 448 = "448";
            public const string 449 = "449";
            public const string 450 = "450";
            public const string 451 = "451";
            public const string 452 = "452";
            public const string 453 = "453";
            public const string 454 = "454";
            public const string 455 = "455";
            public const string 456 = "456";
            public const string 457 = "457";
            public const string 458 = "458";
            public const string 459 = "459";
            public const string 460 = "460";
            public const string 461 = "461";
            public const string 462 = "462";
            public const string 463 = "463";
            public const string 464 = "464";
            public const string 465 = "465";
            public const string 466 = "466";
            public const string 467 = "467";
            public const string 468 = "468";
            public const string 469 = "469";
            public const string 470 = "470";
            public const string 471 = "471";
            public const string 472 = "472";
            public const string 473 = "473";
            public const string 474 = "474";
            public const string 475 = "475";
            public const string 476 = "476";
            public const string 477 = "477";
            public const string 478 = "478";
            public const string 479 = "479";
            public const string 480 = "480";
        }

        public class PagePermittedTasks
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

        public class BusinessVertical
        {
            public const string AdultProductsAndServices = "ADULT_PRODUCTS_AND_SERVICES";
            public const string AlcoholAndTobacco = "ALCOHOL_AND_TOBACCO";
            public const string AutomotiveDealers = "AUTOMOTIVE_DEALERS";
            public const string BodyPartsFluids = "BODY_PARTS_FLUIDS";
            public const string BusinessAndUtility = "BUSINESS_AND_UTILITY";
            public const string ContentAndApps = "CONTENT_AND_APPS";
            public const string CreatorsAndCelebrities = "CREATORS_AND_CELEBRITIES";
            public const string Dating = "DATING";
            public const string Drugs = "DRUGS";
            public const string EndangeredSpecies = "ENDANGERED_SPECIES";
            public const string Firearms = "FIREARMS";
            public const string FraudulentMisleadingOffensive = "FRAUDULENT_MISLEADING_OFFENSIVE";
            public const string Gambling = "GAMBLING";
            public const string GroceryAndConvenienceStore = "GROCERY_AND_CONVENIENCE_STORE";
            public const string HazardousGoodsAndMaterials = "HAZARDOUS_GOODS_AND_MATERIALS";
            public const string Home = "HOME";
            public const string HomeAndAutoManufacturing = "HOME_AND_AUTO_MANUFACTURING";
            public const string Lifestyle = "LIFESTYLE";
            public const string LiveNonEndangeredSpecies = "LIVE_NON_ENDANGERED_SPECIES";
            public const string LoansDebtCollectionBailBonds = "LOANS_DEBT_COLLECTION_BAIL_BONDS";
            public const string LocalEvents = "LOCAL_EVENTS";
            public const string MedicalHealthcare = "MEDICAL_HEALTHCARE";
            public const string MultilevelMarketing = "MULTILEVEL_MARKETING";
            public const string NonProfitAndReligiousOrgs = "NON_PROFIT_AND_RELIGIOUS_ORGS";
            public const string Professional = "PROFESSIONAL";
            public const string RealVirtualFakeCurrency = "REAL_VIRTUAL_FAKE_CURRENCY";
            public const string Restaurants = "RESTAURANTS";
            public const string Retail = "RETAIL";
            public const string TransportationAndAccommodation = "TRANSPORTATION_AND_ACCOMMODATION";
        }

        public class SubverticalV2
        {
            public const string AccountingAndTax = "ACCOUNTING_AND_TAX";
            public const string ActivitiesAndLeisure = "ACTIVITIES_AND_LEISURE";
            public const string Air = "AIR";
            public const string ApparelAndAccessories = "APPAREL_AND_ACCESSORIES";
            public const string ArtsAndHeritageAndEducation = "ARTS_AND_HERITAGE_AND_EDUCATION";
            public const string ArOrVrGaming = "AR_OR_VR_GAMING";
            public const string AudioStreaming = "AUDIO_STREAMING";
            public const string Auto = "AUTO";
            public const string AutoInsurance = "AUTO_INSURANCE";
            public const string AutoRental = "AUTO_RENTAL";
            public const string Baby = "BABY";
            public const string BallotInitiativeOrReferendum = "BALLOT_INITIATIVE_OR_REFERENDUM";
            public const string Beauty = "BEAUTY";
            public const string BeautyAndFashion = "BEAUTY_AND_FASHION";
            public const string BeerAndWineAndLiquorAndMaltBeverages = "BEER_AND_WINE_AND_LIQUOR_AND_MALT_BEVERAGES";
            public const string Bookstores = "BOOKSTORES";
            public const string BroadcastTelevision = "BROADCAST_TELEVISION";
            public const string BusinessConsultants = "BUSINESS_CONSULTANTS";
            public const string BuyingAgency = "BUYING_AGENCY";
            public const string CableAndSatellite = "CABLE_AND_SATELLITE";
            public const string CableTelevision = "CABLE_TELEVISION";
            public const string CallCenterAndMessagingServices = "CALL_CENTER_AND_MESSAGING_SERVICES";
            public const string CandidateOrPolitician = "CANDIDATE_OR_POLITICIAN";
            public const string Career = "CAREER";
            public const string CareerAndTech = "CAREER_AND_TECH";
            public const string CasualDining = "CASUAL_DINING";
            public const string ChronicConditionsAndMedicalCauses = "CHRONIC_CONDITIONS_AND_MEDICAL_CAUSES";
            public const string CivicInfluencers = "CIVIC_INFLUENCERS";
            public const string ClinicalTrials = "CLINICAL_TRIALS";
            public const string Coffee = "COFFEE";
            public const string ComputerAndSoftwareAndHardware = "COMPUTER_AND_SOFTWARE_AND_HARDWARE";
            public const string ConsoleAndCrossPlatformGaming = "CONSOLE_AND_CROSS_PLATFORM_GAMING";
            public const string Consulting = "CONSULTING";
            public const string ConsumerElectronics = "CONSUMER_ELECTRONICS";
            public const string CounselingAndPsychotherapy = "COUNSELING_AND_PSYCHOTHERAPY";
            public const string CreativeAgency = "CREATIVE_AGENCY";
            public const string CreditAndFinancingAndMortages = "CREDIT_AND_FINANCING_AND_MORTAGES";
            public const string CruisesAndMarine = "CRUISES_AND_MARINE";
            public const string CultureAndLifestyle = "CULTURE_AND_LIFESTYLE";
            public const string DataAnalyticsAndDataManagement = "DATA_ANALYTICS_AND_DATA_MANAGEMENT";
            public const string DatingAndTechnologyApps = "DATING_AND_TECHNOLOGY_APPS";
            public const string DepartmentStore = "DEPARTMENT_STORE";
            public const string DesktopSoftware = "DESKTOP_SOFTWARE";
            public const string DietingAndFitnessPrograms = "DIETING_AND_FITNESS_PROGRAMS";
            public const string DigitalNativeEducationOrTraining = "DIGITAL_NATIVE_EDUCATION_OR_TRAINING";
            public const string DrinkingPlaces = "DRINKING_PLACES";
            public const string EducationResources = "EDUCATION_RESOURCES";
            public const string EdTech = "ED_TECH";
            public const string ElearningAndMassiveOnlineOpenCourses = "ELEARNING_AND_MASSIVE_ONLINE_OPEN_COURSES";
            public const string ElectionCommission = "ELECTION_COMMISSION";
            public const string ElectronicsAndAppliances = "ELECTRONICS_AND_APPLIANCES";
            public const string EngineeringAndDesign = "ENGINEERING_AND_DESIGN";
            public const string EnvironmentAndAnimalWelfare = "ENVIRONMENT_AND_ANIMAL_WELFARE";
            public const string Esports = "ESPORTS";
            public const string Events = "EVENTS";
            public const string FarmingAndRanching = "FARMING_AND_RANCHING";
            public const string FileStorageAndCloudAndDataServices = "FILE_STORAGE_AND_CLOUD_AND_DATA_SERVICES";
            public const string Finance = "FINANCE";
            public const string FinTech = "FIN_TECH";
            public const string FishingAndHuntingAndForestryAndLogging = "FISHING_AND_HUNTING_AND_FORESTRY_AND_LOGGING";
            public const string Fitness = "FITNESS";
            public const string Food = "FOOD";
            public const string Footwear = "FOOTWEAR";
            public const string ForProfitCollegesAndUniversities = "FOR_PROFIT_COLLEGES_AND_UNIVERSITIES";
            public const string FullServiceAgency = "FULL_SERVICE_AGENCY";
            public const string GovernmentControlledEntity = "GOVERNMENT_CONTROLLED_ENTITY";
            public const string GovernmentDepartmentOrAgency = "GOVERNMENT_DEPARTMENT_OR_AGENCY";
            public const string GovernmentOfficial = "GOVERNMENT_OFFICIAL";
            public const string GovernmentOwnedMedia = "GOVERNMENT_OWNED_MEDIA";
            public const string GroceryAndDrugAndConvenience = "GROCERY_AND_DRUG_AND_CONVENIENCE";
            public const string HeadOfState = "HEAD_OF_STATE";
            public const string HealthInsurance = "HEALTH_INSURANCE";
            public const string HealthSystemsAndPractitioners = "HEALTH_SYSTEMS_AND_PRACTITIONERS";
            public const string HealthTech = "HEALTH_TECH";
            public const string HomeAndFurnitureAndOffice = "HOME_AND_FURNITURE_AND_OFFICE";
            public const string HomeImprovement = "HOME_IMPROVEMENT";
            public const string HomeInsurance = "HOME_INSURANCE";
            public const string HomeTech = "HOME_TECH";
            public const string HotelAndAccomodation = "HOTEL_AND_ACCOMODATION";
            public const string HouseholdGoodsDurable = "HOUSEHOLD_GOODS_DURABLE";
            public const string HouseholdGoodsNonDurable = "HOUSEHOLD_GOODS_NON_DURABLE";
            public const string HrAndFinancialManagement = "HR_AND_FINANCIAL_MANAGEMENT";
            public const string HumanitarianOrDisasterRelief = "HUMANITARIAN_OR_DISASTER_RELIEF";
            public const string IndependentExpenditureGroup = "INDEPENDENT_EXPENDITURE_GROUP";
            public const string InsuranceTech = "INSURANCE_TECH";
            public const string InternationalOrganizaton = "INTERNATIONAL_ORGANIZATON";
            public const string InvestmentBankAndBrokerage = "INVESTMENT_BANK_AND_BROKERAGE";
            public const string IssueAdvocacy = "ISSUE_ADVOCACY";
            public const string Legal = "LEGAL";
            public const string LifeInsurance = "LIFE_INSURANCE";
            public const string LogisticsAndTransportationAndFleetManagement = "LOGISTICS_AND_TRANSPORTATION_AND_FLEET_MANAGEMENT";
            public const string Manufacturing = "MANUFACTURING";
            public const string MedicalDevicesAndSuppliesAndEquipment = "MEDICAL_DEVICES_AND_SUPPLIES_AND_EQUIPMENT";
            public const string MedspaAndElectiveSurgeriesAndAlternativeMedicine = "MEDSPA_AND_ELECTIVE_SURGERIES_AND_ALTERNATIVE_MEDICINE";
            public const string MiningAndQuarrying = "MINING_AND_QUARRYING";
            public const string MobileGaming = "MOBILE_GAMING";
            public const string Movies = "MOVIES";
            public const string MuseumsAndParksAndLibraries = "MUSEUMS_AND_PARKS_AND_LIBRARIES";
            public const string Music = "MUSIC";
            public const string NetworkSecurityProducts = "NETWORK_SECURITY_PRODUCTS";
            public const string NewsAndCurrentEvents = "NEWS_AND_CURRENT_EVENTS";
            public const string NonPrescription = "NON_PRESCRIPTION";
            public const string NotForProfitCollegesAndUniversities = "NOT_FOR_PROFIT_COLLEGES_AND_UNIVERSITIES";
            public const string Office = "OFFICE";
            public const string OfficeOrBusinessSupplies = "OFFICE_OR_BUSINESS_SUPPLIES";
            public const string OilAndGasAndConsumableFuel = "OIL_AND_GAS_AND_CONSUMABLE_FUEL";
            public const string OnlineOnlyPublications = "ONLINE_ONLY_PUBLICATIONS";
            public const string PackageOrFreightDelivery = "PACKAGE_OR_FREIGHT_DELIVERY";
            public const string PartyIndependentExpenditureGroupUs = "PARTY_INDEPENDENT_EXPENDITURE_GROUP_US";
            public const string PaymentProcessingAndGatewaySolutions = "PAYMENT_PROCESSING_AND_GATEWAY_SOLUTIONS";
            public const string PcGaming = "PC_GAMING";
            public const string People = "PEOPLE";
            public const string PersonalCare = "PERSONAL_CARE";
            public const string Pet = "PET";
            public const string PhotographyAndFilmingServices = "PHOTOGRAPHY_AND_FILMING_SERVICES";
            public const string Pizza = "PIZZA";
            public const string PlanningAgency = "PLANNING_AGENCY";
            public const string PoliticalPartyOrCommittee = "POLITICAL_PARTY_OR_COMMITTEE";
            public const string Prescription = "PRESCRIPTION";
            public const string ProfessionalAssociations = "PROFESSIONAL_ASSOCIATIONS";
            public const string PropertyAndCasualty = "PROPERTY_AND_CASUALTY";
            public const string QuickService = "QUICK_SERVICE";
            public const string Radio = "RADIO";
            public const string Railroads = "RAILROADS";
            public const string RealEstate = "REAL_ESTATE";
            public const string RealMoneyGaming = "REAL_MONEY_GAMING";
            public const string Recreational = "RECREATIONAL";
            public const string Religious = "RELIGIOUS";
            public const string Reseller = "RESELLER";
            public const string ResidentialAndLongTermCareFacilitiesAndOutpatientCareCenters = "RESIDENTIAL_AND_LONG_TERM_CARE_FACILITIES_AND_OUTPATIENT_CARE_CENTERS";
            public const string RetailAndCreditUnionAndCommercialBank = "RETAIL_AND_CREDIT_UNION_AND_COMMERCIAL_BANK";
            public const string RideSharingOrTaxiServices = "RIDE_SHARING_OR_TAXI_SERVICES";
            public const string SafetyServices = "SAFETY_SERVICES";
            public const string Scholarly = "SCHOLARLY";
            public const string SchoolAndEarlyChildrenEdcation = "SCHOOL_AND_EARLY_CHILDREN_EDCATION";
            public const string SocialMedia = "SOCIAL_MEDIA";
            public const string SoftwareAsAService = "SOFTWARE_AS_A_SERVICE";
            public const string Sporting = "SPORTING";
            public const string SportingAndOutdoor = "SPORTING_AND_OUTDOOR";
            public const string Sports = "SPORTS";
            public const string Superstores = "SUPERSTORES";
            public const string T1AutomotiveManufacturer = "T1_AUTOMOTIVE_MANUFACTURER";
            public const string T1Motorcycle = "T1_MOTORCYCLE";
            public const string T2DealerAssociations = "T2_DEALER_ASSOCIATIONS";
            public const string T3AutoAgency = "T3_AUTO_AGENCY";
            public const string T3AutoResellers = "T3_AUTO_RESELLERS";
            public const string T3DealerGroups = "T3_DEALER_GROUPS";
            public const string T3FranchiseDealer = "T3_FRANCHISE_DEALER";
            public const string T3IndependentDealer = "T3_INDEPENDENT_DEALER";
            public const string T3PartsAndServices = "T3_PARTS_AND_SERVICES";
            public const string T3Portals = "T3_PORTALS";
            public const string TelecommunicationsEquipmentAndAccessories = "TELECOMMUNICATIONS_EQUIPMENT_AND_ACCESSORIES";
            public const string TelephoneServiceProvidersAndCarriers = "TELEPHONE_SERVICE_PROVIDERS_AND_CARRIERS";
            public const string Ticketing = "TICKETING";
            public const string Tobacco = "TOBACCO";
            public const string TourismAndTravelServices = "TOURISM_AND_TRAVEL_SERVICES";
            public const string TourismBoard = "TOURISM_BOARD";
            public const string ToyAndHobby = "TOY_AND_HOBBY";
            public const string TradeSchool = "TRADE_SCHOOL";
            public const string TravelAgenciesAndGuidesAndOtas = "TRAVEL_AGENCIES_AND_GUIDES_AND_OTAS";
            public const string UtilitiesAndEnergyEquipmentAndServices = "UTILITIES_AND_ENERGY_EQUIPMENT_AND_SERVICES";
            public const string VeterinaryClinicsAndServices = "VETERINARY_CLINICS_AND_SERVICES";
            public const string VideoStreaming = "VIDEO_STREAMING";
            public const string VirtualServices = "VIRTUAL_SERVICES";
            public const string VitaminsOrWellness = "VITAMINS_OR_WELLNESS";
            public const string WarehousingAndStorage = "WAREHOUSING_AND_STORAGE";
            public const string WaterAndSoftDrinkAndBaverage = "WATER_AND_SOFT_DRINK_AND_BAVERAGE";
            public const string WebsiteDesignersOrGraphicDesigners = "WEBSITE_DESIGNERS_OR_GRAPHIC_DESIGNERS";
            public const string Wholesale = "WHOLESALE";
            public const string WirelessServices = "WIRELESS_SERVICES";
        }

        public class VerticalV2
        {
            public const string AdvertisingAndMarketing = "ADVERTISING_AND_MARKETING";
            public const string Agriculture = "AGRICULTURE";
            public const string Automotive = "AUTOMOTIVE";
            public const string BankingAndCreditCards = "BANKING_AND_CREDIT_CARDS";
            public const string BusinessToBusiness = "BUSINESS_TO_BUSINESS";
            public const string ConsumerPackagedGoods = "CONSUMER_PACKAGED_GOODS";
            public const string Ecommerce = "ECOMMERCE";
            public const string Education = "EDUCATION";
            public const string EnergyAndNaturalResourcesAndUtilities = "ENERGY_AND_NATURAL_RESOURCES_AND_UTILITIES";
            public const string EntertainmentAndMedia = "ENTERTAINMENT_AND_MEDIA";
            public const string Gaming = "GAMING";
            public const string Government = "GOVERNMENT";
            public const string HealthcareAndPharmaceuticalsAndBiotech = "HEALTHCARE_AND_PHARMACEUTICALS_AND_BIOTECH";
            public const string Insurance = "INSURANCE";
            public const string NonProfit = "NON_PROFIT";
            public const string OrganizationsAndAssociations = "ORGANIZATIONS_AND_ASSOCIATIONS";
            public const string Politics = "POLITICS";
            public const string ProfessionalServices = "PROFESSIONAL_SERVICES";
            public const string Publishing = "PUBLISHING";
            public const string Restaurants = "RESTAURANTS";
            public const string Retail = "RETAIL";
            public const string Technology = "TECHNOLOGY";
            public const string Telecom = "TELECOM";
            public const string Travel = "TRAVEL";
        }

        public class ActionSource
        {
            public const string PhysicalStore = "PHYSICAL_STORE";
            public const string Website = "WEBSITE";
        }

    }
}
