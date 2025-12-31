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
    public class ManagedPartnerBusiness : APINode
    {
        [JsonProperty("ad_account")]
        public AdAccount? AdAccount { get; set; }

        [JsonProperty("catalog_segment")]
        public ProductCatalog? CatalogSegment { get; set; }

        [JsonProperty("extended_credit")]
        public ManagedPartnerExtendedCredit? ExtendedCredit { get; set; }

        [JsonProperty("page")]
        public Page? Page { get; set; }

        [JsonProperty("seller_business_info")]
        public Object? SellerBusinessInfo { get; set; }

        [JsonProperty("seller_business_status")]
        public string? SellerBusinessStatus { get; set; }

        [JsonProperty("template")]
        public List<Object>? Template { get; set; }

        public ManagedPartnerBusiness()
        {
        }

        public class PartitionType
        {
            public const string Auth = "AUTH";
            public const string Fixed = "FIXED";
            public const string FixedWithoutPartition = "FIXED_WITHOUT_PARTITION";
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

        public async Task<ManagedPartnerBusiness> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "managed_partner_businesses";
            return await ((Business)APINode.FromId(parentId, typeof(Business), this.Context)).CreateManagedPartnerBusinessAsync(fields, parameters);
        }

    }
}
