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
    public class ProductItem : APINode
    {
        [JsonProperty("additional_image_cdn_urls")]
        public List<List<Dictionary<string, string>>>? AdditionalImageCdnUrls { get; set; }

        [JsonProperty("additional_image_urls")]
        public List<string>? AdditionalImageUrls { get; set; }

        [JsonProperty("additional_variant_attributes")]
        public List<Dictionary<string, string>>? AdditionalVariantAttributes { get; set; }

        [JsonProperty("age_group")]
        public AgeGroup? AgeGroup { get; set; }

        [JsonProperty("applinks")]
        public CatalogItemAppLinks? Applinks { get; set; }

        [JsonProperty("availability")]
        public Availability? Availability { get; set; }

        [JsonProperty("brand")]
        public string? Brand { get; set; }

        [JsonProperty("bundle_items")]
        public List<string>? BundleItems { get; set; }

        [JsonProperty("bundle_retailer_ids")]
        public List<string>? BundleRetailerIds { get; set; }

        [JsonProperty("capabilities_disabled_by_user")]
        public List<string>? CapabilitiesDisabledByUser { get; set; }

        [JsonProperty("capability_to_review_status")]
        public List<Dictionary<string, ProductItem_capability_to_review_status>>? CapabilityToReviewStatus { get; set; }

        [JsonProperty("category")]
        public string? Category { get; set; }

        [JsonProperty("category_specific_fields")]
        public CatalogSubVerticalList? CategorySpecificFields { get; set; }

        [JsonProperty("color")]
        public string? Color { get; set; }

        [JsonProperty("commerce_insights")]
        public ProductItemCommerceInsights? CommerceInsights { get; set; }

        [JsonProperty("condition")]
        public Condition? Condition { get; set; }

        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("custom_data")]
        public List<Dictionary<string, string>>? CustomData { get; set; }

        [JsonProperty("custom_label_0")]
        public string? CustomLabel0 { get; set; }

        [JsonProperty("custom_label_1")]
        public string? CustomLabel1 { get; set; }

        [JsonProperty("custom_label_2")]
        public string? CustomLabel2 { get; set; }

        [JsonProperty("custom_label_3")]
        public string? CustomLabel3 { get; set; }

        [JsonProperty("custom_label_4")]
        public string? CustomLabel4 { get; set; }

        [JsonProperty("custom_number_0")]
        public string? CustomNumber0 { get; set; }

        [JsonProperty("custom_number_1")]
        public string? CustomNumber1 { get; set; }

        [JsonProperty("custom_number_2")]
        public string? CustomNumber2 { get; set; }

        [JsonProperty("custom_number_3")]
        public string? CustomNumber3 { get; set; }

        [JsonProperty("custom_number_4")]
        public string? CustomNumber4 { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("errors")]
        public List<ProductItemError>? Errors { get; set; }

        [JsonProperty("expiration_date")]
        public string? ExpirationDate { get; set; }

        [JsonProperty("fb_product_category")]
        public string? FbProductCategory { get; set; }

        [JsonProperty("gender")]
        public Gender? Gender { get; set; }

        [JsonProperty("generated_background_images")]
        public List<AIGeneratedProductImage>? GeneratedBackgroundImages { get; set; }

        [JsonProperty("generated_background_images_ad_usage")]
        public bool? GeneratedBackgroundImagesAdUsage { get; set; }

        [JsonProperty("gtin")]
        public string? Gtin { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("image_cdn_urls")]
        public List<Dictionary<string, string>>? ImageCdnUrls { get; set; }

        [JsonProperty("image_fetch_status")]
        public ImageFetchStatus? ImageFetchStatus { get; set; }

        [JsonProperty("image_url")]
        public string? ImageUrl { get; set; }

        [JsonProperty("images")]
        public List<string>? Images { get; set; }

        [JsonProperty("importer_address")]
        public ProductItemImporterAddress? ImporterAddress { get; set; }

        [JsonProperty("importer_name")]
        public string? ImporterName { get; set; }

        [JsonProperty("invalidation_errors")]
        public List<ProductItemInvalidationError>? InvalidationErrors { get; set; }

        [JsonProperty("inventory")]
        public long? Inventory { get; set; }

        [JsonProperty("is_bundle_hero")]
        public bool? IsBundleHero { get; set; }

        [JsonProperty("live_special_price")]
        public string? LiveSpecialPrice { get; set; }

        [JsonProperty("manufacturer_info")]
        public string? ManufacturerInfo { get; set; }

        [JsonProperty("manufacturer_part_number")]
        public string? ManufacturerPartNumber { get; set; }

        [JsonProperty("marked_for_product_launch")]
        public string? MarkedForProductLaunch { get; set; }

        [JsonProperty("material")]
        public string? Material { get; set; }

        [JsonProperty("mobile_link")]
        public string? MobileLink { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("ordering_index")]
        public long? OrderingIndex { get; set; }

        [JsonProperty("origin_country")]
        public string? OriginCountry { get; set; }

        [JsonProperty("parent_product_id")]
        public string? ParentProductId { get; set; }

        [JsonProperty("pattern")]
        public string? Pattern { get; set; }

        [JsonProperty("post_conversion_signal_based_enforcement_appeal_eligibility")]
        public bool? PostConversionSignalBasedEnforcementAppealEligibility { get; set; }

        [JsonProperty("price")]
        public string? Price { get; set; }

        [JsonProperty("product_catalog")]
        public ProductCatalog? ProductCatalog { get; set; }

        [JsonProperty("product_feed")]
        public ProductFeed? ProductFeed { get; set; }

        [JsonProperty("product_group")]
        public ProductGroup? ProductGroup { get; set; }

        [JsonProperty("product_local_info")]
        public ProductItemLocalInfo? ProductLocalInfo { get; set; }

        [JsonProperty("product_relationship")]
        public string? ProductRelationship { get; set; }

        [JsonProperty("product_type")]
        public string? ProductType { get; set; }

        [JsonProperty("quantity_to_sell_on_facebook")]
        public long? QuantityToSellOnFacebook { get; set; }

        [JsonProperty("retailer_id")]
        public string? RetailerId { get; set; }

        [JsonProperty("retailer_product_group_id")]
        public string? RetailerProductGroupId { get; set; }

        [JsonProperty("review_rejection_reasons")]
        public List<string>? ReviewRejectionReasons { get; set; }

        [JsonProperty("review_status")]
        public ReviewStatus? ReviewStatus { get; set; }

        [JsonProperty("rich_text_description")]
        public string? RichTextDescription { get; set; }

        [JsonProperty("sale_price")]
        public string? SalePrice { get; set; }

        [JsonProperty("sale_price_end_date")]
        public string? SalePriceEndDate { get; set; }

        [JsonProperty("sale_price_start_date")]
        public string? SalePriceStartDate { get; set; }

        [JsonProperty("shipping_weight_unit")]
        public ShippingWeightUnit? ShippingWeightUnit { get; set; }

        [JsonProperty("shipping_weight_value")]
        public double? ShippingWeightValue { get; set; }

        [JsonProperty("short_description")]
        public string? ShortDescription { get; set; }

        [JsonProperty("size")]
        public string? Size { get; set; }

        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        [JsonProperty("status")]
        public Status? Status { get; set; }

        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("vendor_id")]
        public string? VendorId { get; set; }

        [JsonProperty("video_fetch_status")]
        public VideoFetchStatus? VideoFetchStatus { get; set; }

        [JsonProperty("videos")]
        public List<ProductItemVideoData>? Videos { get; set; }

        [JsonProperty("visibility")]
        public Visibility? Visibility { get; set; }

        [JsonProperty("wa_compliance_category")]
        public string? WaComplianceCategory { get; set; }

        public ProductItem()
        {
        }

        public ProductItem(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class AgeGroup
        {
            public const string Adult = "adult";
            public const string AllAges = "all ages";
            public const string Infant = "infant";
            public const string Kids = "kids";
            public const string Newborn = "newborn";
            public const string Teen = "teen";
            public const string Toddler = "toddler";
        }

        public class Availability
        {
            public const string AvailableForOrder = "available for order";
            public const string Discontinued = "discontinued";
            public const string InStock = "in stock";
            public const string MarkAsSold = "mark_as_sold";
            public const string OutOfStock = "out of stock";
            public const string Pending = "pending";
            public const string Preorder = "preorder";
        }

        public class CapabilityToReviewStatus
        {
            public const string Approved = "APPROVED";
            public const string NoReview = "NO_REVIEW";
            public const string Outdated = "OUTDATED";
            public const string Pending = "PENDING";
            public const string Rejected = "REJECTED";
        }

        public class Condition
        {
            public const string Cpo = "cpo";
            public const string New = "new";
            public const string OpenBoxNew = "open_box_new";
            public const string Refurbished = "refurbished";
            public const string Used = "used";
            public const string UsedFair = "used_fair";
            public const string UsedGood = "used_good";
            public const string UsedLikeNew = "used_like_new";
        }

        public class Gender
        {
            public const string Female = "female";
            public const string Male = "male";
            public const string Unisex = "unisex";
        }

        public class ImageFetchStatus
        {
            public const string DirectUpload = "DIRECT_UPLOAD";
            public const string Fetched = "FETCHED";
            public const string FetchFailed = "FETCH_FAILED";
            public const string NoStatus = "NO_STATUS";
            public const string Outdated = "OUTDATED";
            public const string PartialFetch = "PARTIAL_FETCH";
        }

        public class ReviewStatus
        {
            public const string Approved = "approved";
            public const string Outdated = "outdated";
            public const string Pending = "pending";
            public const string Rejected = "rejected";
        }

        public class ShippingWeightUnit
        {
            public const string G = "g";
            public const string Kg = "kg";
            public const string Lb = "lb";
            public const string Oz = "oz";
        }

        public class Status
        {
            public const string Published = "PUBLISHED";
            public const string Staging = "STAGING";
        }

        public class VideoFetchStatus
        {
            public const string DirectUpload = "DIRECT_UPLOAD";
            public const string Fetched = "FETCHED";
            public const string FetchFailed = "FETCH_FAILED";
            public const string NoStatus = "NO_STATUS";
            public const string Outdated = "OUTDATED";
            public const string PartialFetch = "PARTIAL_FETCH";
        }

        public class Visibility
        {
            public const string Published = "published";
            public const string Staging = "staging";
        }

        public class CommerceTaxCategory
        {
            public const string FbAnimal = "FB_ANIMAL";
            public const string FbAnimalSupp = "FB_ANIMAL_SUPP";
            public const string FbAprl = "FB_APRL";
            public const string FbAprlAccessories = "FB_APRL_ACCESSORIES";
            public const string FbAprlAthlUnif = "FB_APRL_ATHL_UNIF";
            public const string FbAprlCases = "FB_APRL_CASES";
            public const string FbAprlClothing = "FB_APRL_CLOTHING";
            public const string FbAprlCostume = "FB_APRL_COSTUME";
            public const string FbAprlCstm = "FB_APRL_CSTM";
            public const string FbAprlFormal = "FB_APRL_FORMAL";
            public const string FbAprlHandbag = "FB_APRL_HANDBAG";
            public const string FbAprlJewelry = "FB_APRL_JEWELRY";
            public const string FbAprlShoe = "FB_APRL_SHOE";
            public const string FbAprlShoeAcc = "FB_APRL_SHOE_ACC";
            public const string FbAprlSwim = "FB_APRL_SWIM";
            public const string FbAprlSwimChil = "FB_APRL_SWIM_CHIL";
            public const string FbAprlSwimCvr = "FB_APRL_SWIM_CVR";
            public const string FbArts = "FB_ARTS";
            public const string FbArtsHobby = "FB_ARTS_HOBBY";
            public const string FbArtsParty = "FB_ARTS_PARTY";
            public const string FbArtsPartyGiftCard = "FB_ARTS_PARTY_GIFT_CARD";
            public const string FbArtsTicket = "FB_ARTS_TICKET";
            public const string FbBaby = "FB_BABY";
            public const string FbBabyBath = "FB_BABY_BATH";
            public const string FbBabyBlanket = "FB_BABY_BLANKET";
            public const string FbBabyDiaper = "FB_BABY_DIAPER";
            public const string FbBabyGiftSet = "FB_BABY_GIFT_SET";
            public const string FbBabyHealth = "FB_BABY_HEALTH";
            public const string FbBabyNursing = "FB_BABY_NURSING";
            public const string FbBabyPottyTrn = "FB_BABY_POTTY_TRN";
            public const string FbBabySafe = "FB_BABY_SAFE";
            public const string FbBabyToys = "FB_BABY_TOYS";
            public const string FbBabyTransport = "FB_BABY_TRANSPORT";
            public const string FbBabyTransportAcc = "FB_BABY_TRANSPORT_ACC";
            public const string FbBags = "FB_BAGS";
            public const string FbBagsBkpk = "FB_BAGS_BKPK";
            public const string FbBagsBoxes = "FB_BAGS_BOXES";
            public const string FbBagsBrfcs = "FB_BAGS_BRFCS";
            public const string FbBagsCsmtBag = "FB_BAGS_CSMT_BAG";
            public const string FbBagsDffl = "FB_BAGS_DFFL";
            public const string FbBagsDipr = "FB_BAGS_DIPR";
            public const string FbBagsFnny = "FB_BAGS_FNNY";
            public const string FbBagsGrmt = "FB_BAGS_GRMT";
            public const string FbBagsLugg = "FB_BAGS_LUGG";
            public const string FbBagsLugAcc = "FB_BAGS_LUG_ACC";
            public const string FbBagsMsgr = "FB_BAGS_MSGR";
            public const string FbBagsTote = "FB_BAGS_TOTE";
            public const string FbBagsTrnCas = "FB_BAGS_TRN_CAS";
            public const string FbBldg = "FB_BLDG";
            public const string FbBldgAcc = "FB_BLDG_ACC";
            public const string FbBldgCnsmb = "FB_BLDG_CNSMB";
            public const string FbBldgFence = "FB_BLDG_FENCE";
            public const string FbBldgFuelTnk = "FB_BLDG_FUEL_TNK";
            public const string FbBldgHtVnt = "FB_BLDG_HT_VNT";
            public const string FbBldgLock = "FB_BLDG_LOCK";
            public const string FbBldgMatrl = "FB_BLDG_MATRL";
            public const string FbBldgPlmb = "FB_BLDG_PLMB";
            public const string FbBldgPump = "FB_BLDG_PUMP";
            public const string FbBldgPwrs = "FB_BLDG_PWRS";
            public const string FbBldgStrTank = "FB_BLDG_STR_TANK";
            public const string FbBldgSEng = "FB_BLDG_S_ENG";
            public const string FbBldgTlAcc = "FB_BLDG_TL_ACC";
            public const string FbBldgTool = "FB_BLDG_TOOL";
            public const string FbBusind = "FB_BUSIND";
            public const string FbBusindAdvertising = "FB_BUSIND_ADVERTISING";
            public const string FbBusindAgriculture = "FB_BUSIND_AGRICULTURE";
            public const string FbBusindAutomation = "FB_BUSIND_AUTOMATION";
            public const string FbBusindHeavyMach = "FB_BUSIND_HEAVY_MACH";
            public const string FbBusindLab = "FB_BUSIND_LAB";
            public const string FbBusindMedical = "FB_BUSIND_MEDICAL";
            public const string FbBusindRetail = "FB_BUSIND_RETAIL";
            public const string FbBusindSanitaryCt = "FB_BUSIND_SANITARY_CT";
            public const string FbBusindSign = "FB_BUSIND_SIGN";
            public const string FbBusindStorage = "FB_BUSIND_STORAGE";
            public const string FbBusindStorageAcc = "FB_BUSIND_STORAGE_ACC";
            public const string FbBusindWorkGear = "FB_BUSIND_WORK_GEAR";
            public const string FbCameraAcc = "FB_CAMERA_ACC";
            public const string FbCameraCamera = "FB_CAMERA_CAMERA";
            public const string FbCameraOptic = "FB_CAMERA_OPTIC";
            public const string FbCameraOptics = "FB_CAMERA_OPTICS";
            public const string FbCameraPhoto = "FB_CAMERA_PHOTO";
            public const string FbElec = "FB_ELEC";
            public const string FbElecAcc = "FB_ELEC_ACC";
            public const string FbElecArcdade = "FB_ELEC_ARCDADE";
            public const string FbElecAudio = "FB_ELEC_AUDIO";
            public const string FbElecCircuit = "FB_ELEC_CIRCUIT";
            public const string FbElecComm = "FB_ELEC_COMM";
            public const string FbElecComputer = "FB_ELEC_COMPUTER";
            public const string FbElecGpsAcc = "FB_ELEC_GPS_ACC";
            public const string FbElecGpsNav = "FB_ELEC_GPS_NAV";
            public const string FbElecGpsTrk = "FB_ELEC_GPS_TRK";
            public const string FbElecMarine = "FB_ELEC_MARINE";
            public const string FbElecNetwork = "FB_ELEC_NETWORK";
            public const string FbElecPart = "FB_ELEC_PART";
            public const string FbElecPrint = "FB_ELEC_PRINT";
            public const string FbElecRadar = "FB_ELEC_RADAR";
            public const string FbElecSftwr = "FB_ELEC_SFTWR";
            public const string FbElecSpeedRdr = "FB_ELEC_SPEED_RDR";
            public const string FbElecTelevision = "FB_ELEC_TELEVISION";
            public const string FbElecToll = "FB_ELEC_TOLL";
            public const string FbElecVideo = "FB_ELEC_VIDEO";
            public const string FbElecVidGmAcc = "FB_ELEC_VID_GM_ACC";
            public const string FbElecVidGmCnsl = "FB_ELEC_VID_GM_CNSL";
            public const string FbFood = "FB_FOOD";
            public const string FbFurn = "FB_FURN";
            public const string FbFurnBaby = "FB_FURN_BABY";
            public const string FbFurnBench = "FB_FURN_BENCH";
            public const string FbFurnCart = "FB_FURN_CART";
            public const string FbFurnChair = "FB_FURN_CHAIR";
            public const string FbFurnChairAcc = "FB_FURN_CHAIR_ACC";
            public const string FbFurnDivide = "FB_FURN_DIVIDE";
            public const string FbFurnDivideAcc = "FB_FURN_DIVIDE_ACC";
            public const string FbFurnEntCtr = "FB_FURN_ENT_CTR";
            public const string FbFurnFutn = "FB_FURN_FUTN";
            public const string FbFurnFutnPad = "FB_FURN_FUTN_PAD";
            public const string FbFurnOffice = "FB_FURN_OFFICE";
            public const string FbFurnOfficeAcc = "FB_FURN_OFFICE_ACC";
            public const string FbFurnOtto = "FB_FURN_OTTO";
            public const string FbFurnOutdoor = "FB_FURN_OUTDOOR";
            public const string FbFurnOutdoorAcc = "FB_FURN_OUTDOOR_ACC";
            public const string FbFurnSets = "FB_FURN_SETS";
            public const string FbFurnShelveAcc = "FB_FURN_SHELVE_ACC";
            public const string FbFurnShlf = "FB_FURN_SHLF";
            public const string FbFurnSofa = "FB_FURN_SOFA";
            public const string FbFurnSofaAcc = "FB_FURN_SOFA_ACC";
            public const string FbFurnStorage = "FB_FURN_STORAGE";
            public const string FbFurnTabl = "FB_FURN_TABL";
            public const string FbFurnTablAcc = "FB_FURN_TABL_ACC";
            public const string FbGenericTaxable = "FB_GENERIC_TAXABLE";
            public const string FbHlth = "FB_HLTH";
            public const string FbHlthHlth = "FB_HLTH_HLTH";
            public const string FbHlthJwlCr = "FB_HLTH_JWL_CR";
            public const string FbHlthLilpBlm = "FB_HLTH_LILP_BLM";
            public const string FbHlthLtnSpf = "FB_HLTH_LTN_SPF";
            public const string FbHlthPrslCr = "FB_HLTH_PRSL_CR";
            public const string FbHlthSknCr = "FB_HLTH_SKN_CR";
            public const string FbHmgn = "FB_HMGN";
            public const string FbHmgnBath = "FB_HMGN_BATH";
            public const string FbHmgnDcor = "FB_HMGN_DCOR";
            public const string FbHmgnEmgy = "FB_HMGN_EMGY";
            public const string FbHmgnFplc = "FB_HMGN_FPLC";
            public const string FbHmgnFplcAcc = "FB_HMGN_FPLC_ACC";
            public const string FbHmgnGsSft = "FB_HMGN_GS_SFT";
            public const string FbHmgnHsAcc = "FB_HMGN_HS_ACC";
            public const string FbHmgnHsApp = "FB_HMGN_HS_APP";
            public const string FbHmgnHsSpl = "FB_HMGN_HS_SPL";
            public const string FbHmgnKtcn = "FB_HMGN_KTCN";
            public const string FbHmgnLawn = "FB_HMGN_LAWN";
            public const string FbHmgnLght = "FB_HMGN_LGHT";
            public const string FbHmgnLinn = "FB_HMGN_LINN";
            public const string FbHmgnLtAcc = "FB_HMGN_LT_ACC";
            public const string FbHmgnOtdr = "FB_HMGN_OTDR";
            public const string FbHmgnPool = "FB_HMGN_POOL";
            public const string FbHmgnScty = "FB_HMGN_SCTY";
            public const string FbHmgnSmkAcc = "FB_HMGN_SMK_ACC";
            public const string FbHmgnUmbr = "FB_HMGN_UMBR";
            public const string FbHmgnUmbrAcc = "FB_HMGN_UMBR_ACC";
            public const string FbMdia = "FB_MDIA";
            public const string FbMdiaBook = "FB_MDIA_BOOK";
            public const string FbMdiaDvds = "FB_MDIA_DVDS";
            public const string FbMdiaMag = "FB_MDIA_MAG";
            public const string FbMdiaManl = "FB_MDIA_MANL";
            public const string FbMdiaMusc = "FB_MDIA_MUSC";
            public const string FbMdiaPrjPln = "FB_MDIA_PRJ_PLN";
            public const string FbMdiaShtMus = "FB_MDIA_SHT_MUS";
            public const string FbOffc = "FB_OFFC";
            public const string FbOffcBkac = "FB_OFFC_BKAC";
            public const string FbOffcCrts = "FB_OFFC_CRTS";
            public const string FbOffcDskp = "FB_OFFC_DSKP";
            public const string FbOffcEqip = "FB_OFFC_EQIP";
            public const string FbOffcFlng = "FB_OFFC_FLNG";
            public const string FbOffcGnrl = "FB_OFFC_GNRL";
            public const string FbOffcInstm = "FB_OFFC_INSTM";
            public const string FbOffcLpDsk = "FB_OFFC_LP_DSK";
            public const string FbOffcMats = "FB_OFFC_MATS";
            public const string FbOffcNmPlt = "FB_OFFC_NM_PLT";
            public const string FbOffcPprHndl = "FB_OFFC_PPR_HNDL";
            public const string FbOffcPrsntSpl = "FB_OFFC_PRSNT_SPL";
            public const string FbOffcSealr = "FB_OFFC_SEALR";
            public const string FbOffcShipSpl = "FB_OFFC_SHIP_SPL";
            public const string FbRlgn = "FB_RLGN";
            public const string FbRlgnCmny = "FB_RLGN_CMNY";
            public const string FbRlgnItem = "FB_RLGN_ITEM";
            public const string FbRlgnWedd = "FB_RLGN_WEDD";
            public const string FbSftwr = "FB_SFTWR";
            public const string FbSfwrCmptr = "FB_SFWR_CMPTR";
            public const string FbSfwrDgtlGd = "FB_SFWR_DGTL_GD";
            public const string FbSfwrGame = "FB_SFWR_GAME";
            public const string FbShipping = "FB_SHIPPING";
            public const string FbSpor = "FB_SPOR";
            public const string FbSportAthl = "FB_SPORT_ATHL";
            public const string FbSportAthlClth = "FB_SPORT_ATHL_CLTH";
            public const string FbSportAthlShoe = "FB_SPORT_ATHL_SHOE";
            public const string FbSportAthlSprt = "FB_SPORT_ATHL_SPRT";
            public const string FbSportExrcs = "FB_SPORT_EXRCS";
            public const string FbSportIndrGm = "FB_SPORT_INDR_GM";
            public const string FbSportOtdrGm = "FB_SPORT_OTDR_GM";
            public const string FbToys = "FB_TOYS";
            public const string FbToysEqip = "FB_TOYS_EQIP";
            public const string FbToysGame = "FB_TOYS_GAME";
            public const string FbToysPzzl = "FB_TOYS_PZZL";
            public const string FbToysTmrs = "FB_TOYS_TMRS";
            public const string FbToysToys = "FB_TOYS_TOYS";
            public const string FbVehi = "FB_VEHI";
            public const string FbVehiPart = "FB_VEHI_PART";
        }

        public class ErrorPriority
        {
            public const string High = "HIGH";
            public const string Low = "LOW";
            public const string Medium = "MEDIUM";
        }

        public class ErrorType
        {
            public const string AddressBlocklistedInMarket = "ADDRESS_BLOCKLISTED_IN_MARKET";
            public const string AggregatedLocalizationIssues = "AGGREGATED_LOCALIZATION_ISSUES";
            public const string AppHasNoAemSetup = "APP_HAS_NO_AEM_SETUP";
            public const string ArDeletedDueToUpdate = "AR_DELETED_DUE_TO_UPDATE";
            public const string ArPolicyViolated = "AR_POLICY_VIOLATED";
            public const string Available = "AVAILABLE";
            public const string BadQualityImage = "BAD_QUALITY_IMAGE";
            public const string BigCatalogWithAllItemsInStock = "BIG_CATALOG_WITH_ALL_ITEMS_IN_STOCK";
            public const string BizMsgAiAgentDisabledByUser = "BIZ_MSG_AI_AGENT_DISABLED_BY_USER";
            public const string BizMsgGenAiPolicyViolated = "BIZ_MSG_GEN_AI_POLICY_VIOLATED";
            public const string CannotEditSubscriptionProducts = "CANNOT_EDIT_SUBSCRIPTION_PRODUCTS";
            public const string CatalogNotConnectedToEventSource = "CATALOG_NOT_CONNECTED_TO_EVENT_SOURCE";
            public const string CheckoutDisabledByUser = "CHECKOUT_DISABLED_BY_USER";
            public const string CommerceAccountLegalAddressInvalid = "COMMERCE_ACCOUNT_LEGAL_ADDRESS_INVALID";
            public const string CommerceAccountNotLegallyCompliant = "COMMERCE_ACCOUNT_NOT_LEGALLY_COMPLIANT";
            public const string CrawledAvailabilityMismatch = "CRAWLED_AVAILABILITY_MISMATCH";
            public const string DaDisabledByUser = "DA_DISABLED_BY_USER";
            public const string DaPolicyViolation = "DA_POLICY_VIOLATION";
            public const string DeletedItem = "DELETED_ITEM";
            public const string DigitalGoodsNotAvailableForCheckout = "DIGITAL_GOODS_NOT_AVAILABLE_FOR_CHECKOUT";
            public const string DuplicateImages = "DUPLICATE_IMAGES";
            public const string DuplicateTitleAndDescription = "DUPLICATE_TITLE_AND_DESCRIPTION";
            public const string EmptyAvailability = "EMPTY_AVAILABILITY";
            public const string EmptyCondition = "EMPTY_CONDITION";
            public const string EmptyDescription = "EMPTY_DESCRIPTION";
            public const string EmptyImageUrl = "EMPTY_IMAGE_URL";
            public const string EmptyPrice = "EMPTY_PRICE";
            public const string EmptyProductUrl = "EMPTY_PRODUCT_URL";
            public const string EmptySellerDescription = "EMPTY_SELLER_DESCRIPTION";
            public const string EmptyTitle = "EMPTY_TITLE";
            public const string ExternalMerchantIdMismatch = "EXTERNAL_MERCHANT_ID_MISMATCH";
            public const string GenericInvalidField = "GENERIC_INVALID_FIELD";
            public const string GroupsDisabledByUser = "GROUPS_DISABLED_BY_USER";
            public const string HiddenUntilProductLaunch = "HIDDEN_UNTIL_PRODUCT_LAUNCH";
            public const string IllegalProductCategory = "ILLEGAL_PRODUCT_CATEGORY";
            public const string ImageFetchFailed = "IMAGE_FETCH_FAILED";
            public const string ImageFetchFailedBadGateway = "IMAGE_FETCH_FAILED_BAD_GATEWAY";
            public const string ImageFetchFailedFileSizeExceeded = "IMAGE_FETCH_FAILED_FILE_SIZE_EXCEEDED";
            public const string ImageFetchFailedForbidden = "IMAGE_FETCH_FAILED_FORBIDDEN";
            public const string ImageFetchFailedLinkBroken = "IMAGE_FETCH_FAILED_LINK_BROKEN";
            public const string ImageFetchFailedTimedOut = "IMAGE_FETCH_FAILED_TIMED_OUT";
            public const string ImageResolutionLow = "IMAGE_RESOLUTION_LOW";
            public const string InactiveShopifyProduct = "INACTIVE_SHOPIFY_PRODUCT";
            public const string InvalidCommerceTaxCategory = "INVALID_COMMERCE_TAX_CATEGORY";
            public const string InvalidConsolidatedLocalityInformation = "INVALID_CONSOLIDATED_LOCALITY_INFORMATION";
            public const string InvalidContentId = "INVALID_CONTENT_ID";
            public const string InvalidDealerCommunicationParameters = "INVALID_DEALER_COMMUNICATION_PARAMETERS";
            public const string InvalidDmaCodes = "INVALID_DMA_CODES";
            public const string InvalidFbPageId = "INVALID_FB_PAGE_ID";
            public const string InvalidImages = "INVALID_IMAGES";
            public const string InvalidMonetizerReturnPolicy = "INVALID_MONETIZER_RETURN_POLICY";
            public const string InvalidOfferDisclaimerUrl = "INVALID_OFFER_DISCLAIMER_URL";
            public const string InvalidOfferEndDate = "INVALID_OFFER_END_DATE";
            public const string InvalidPreOrderParams = "INVALID_PRE_ORDER_PARAMS";
            public const string InvalidRangeForAreaSize = "INVALID_RANGE_FOR_AREA_SIZE";
            public const string InvalidRangeForBuiltUpAreaSize = "INVALID_RANGE_FOR_BUILT_UP_AREA_SIZE";
            public const string InvalidRangeForNumOfBaths = "INVALID_RANGE_FOR_NUM_OF_BATHS";
            public const string InvalidRangeForNumOfBeds = "INVALID_RANGE_FOR_NUM_OF_BEDS";
            public const string InvalidRangeForNumOfRooms = "INVALID_RANGE_FOR_NUM_OF_ROOMS";
            public const string InvalidRangeForParkingSpaces = "INVALID_RANGE_FOR_PARKING_SPACES";
            public const string InvalidShelterPageId = "INVALID_SHELTER_PAGE_ID";
            public const string InvalidShippingProfileParams = "INVALID_SHIPPING_PROFILE_PARAMS";
            public const string InvalidSubscriptionDisableParams = "INVALID_SUBSCRIPTION_DISABLE_PARAMS";
            public const string InvalidSubscriptionEnableParams = "INVALID_SUBSCRIPTION_ENABLE_PARAMS";
            public const string InvalidSubscriptionParams = "INVALID_SUBSCRIPTION_PARAMS";
            public const string InvalidTaxExtensionState = "INVALID_TAX_EXTENSION_STATE";
            public const string InvalidVehicleState = "INVALID_VEHICLE_STATE";
            public const string InvalidVirtualTourUrlDomain = "INVALID_VIRTUAL_TOUR_URL_DOMAIN";
            public const string InventoryZeroAvailabilityInStock = "INVENTORY_ZERO_AVAILABILITY_IN_STOCK";
            public const string InAnotherProductLaunch = "IN_ANOTHER_PRODUCT_LAUNCH";
            public const string ItemGroupNotSpecified = "ITEM_GROUP_NOT_SPECIFIED";
            public const string ItemNotShippableForScaShop = "ITEM_NOT_SHIPPABLE_FOR_SCA_SHOP";
            public const string ItemOverrideEmptyAvailability = "ITEM_OVERRIDE_EMPTY_AVAILABILITY";
            public const string ItemOverrideEmptyPrice = "ITEM_OVERRIDE_EMPTY_PRICE";
            public const string ItemOverrideNotVisible = "ITEM_OVERRIDE_NOT_VISIBLE";
            public const string ItemPriceNotPositive = "ITEM_PRICE_NOT_POSITIVE";
            public const string ItemStaleOutOfStock = "ITEM_STALE_OUT_OF_STOCK";
            public const string MarketplaceDisabledByUser = "MARKETPLACE_DISABLED_BY_USER";
            public const string MarketplacePartnerAuctionNoBidCloseTime = "MARKETPLACE_PARTNER_AUCTION_NO_BID_CLOSE_TIME";
            public const string MarketplacePartnerCurrencyNotValid = "MARKETPLACE_PARTNER_CURRENCY_NOT_VALID";
            public const string MarketplacePartnerDistributionDisabled = "MARKETPLACE_PARTNER_DISTRIBUTION_DISABLED";
            public const string MarketplacePartnerListingCountryNotMatchCatalog = "MARKETPLACE_PARTNER_LISTING_COUNTRY_NOT_MATCH_CATALOG";
            public const string MarketplacePartnerListingLimitExceeded = "MARKETPLACE_PARTNER_LISTING_LIMIT_EXCEEDED";
            public const string MarketplacePartnerMissingLatlong = "MARKETPLACE_PARTNER_MISSING_LATLONG";
            public const string MarketplacePartnerMissingShippingCost = "MARKETPLACE_PARTNER_MISSING_SHIPPING_COST";
            public const string MarketplacePartnerNotLocalItem = "MARKETPLACE_PARTNER_NOT_LOCAL_ITEM";
            public const string MarketplacePartnerNotShippedItem = "MARKETPLACE_PARTNER_NOT_SHIPPED_ITEM";
            public const string MarketplacePartnerPolicyViolation = "MARKETPLACE_PARTNER_POLICY_VIOLATION";
            public const string MarketplacePartnerRuleListingLimitExceeded = "MARKETPLACE_PARTNER_RULE_LISTING_LIMIT_EXCEEDED";
            public const string MarketplacePartnerSellerBanned = "MARKETPLACE_PARTNER_SELLER_BANNED";
            public const string MarketplacePartnerSellerNotValid = "MARKETPLACE_PARTNER_SELLER_NOT_VALID";
            public const string MiniShopsDisabledByUser = "MINI_SHOPS_DISABLED_BY_USER";
            public const string MissingCheckout = "MISSING_CHECKOUT";
            public const string MissingCheckoutCurrency = "MISSING_CHECKOUT_CURRENCY";
            public const string MissingColor = "MISSING_COLOR";
            public const string MissingCountryOverrideInShippingProfile = "MISSING_COUNTRY_OVERRIDE_IN_SHIPPING_PROFILE";
            public const string MissingEvent = "MISSING_EVENT";
            public const string MissingIndiaComplianceFields = "MISSING_INDIA_COMPLIANCE_FIELDS";
            public const string MissingShippingProfile = "MISSING_SHIPPING_PROFILE";
            public const string MissingSize = "MISSING_SIZE";
            public const string MissingTaxCategory = "MISSING_TAX_CATEGORY";
            public const string NegativeCommunityFeedback = "NEGATIVE_COMMUNITY_FEEDBACK";
            public const string NegativePrice = "NEGATIVE_PRICE";
            public const string NotEnoughImages = "NOT_ENOUGH_IMAGES";
            public const string NotEnoughUniqueProducts = "NOT_ENOUGH_UNIQUE_PRODUCTS";
            public const string NoContentId = "NO_CONTENT_ID";
            public const string OverlayDisclaimerExceededMaxLength = "OVERLAY_DISCLAIMER_EXCEEDED_MAX_LENGTH";
            public const string PartOfProductLaunch = "PART_OF_PRODUCT_LAUNCH";
            public const string PassingMultipleContentIds = "PASSING_MULTIPLE_CONTENT_IDS";
            public const string ProductDominantCurrencyMismatch = "PRODUCT_DOMINANT_CURRENCY_MISMATCH";
            public const string ProductExpired = "PRODUCT_EXPIRED";
            public const string ProductItemHiddenFromAllShops = "PRODUCT_ITEM_HIDDEN_FROM_ALL_SHOPS";
            public const string ProductItemInvalidPartnerTokens = "PRODUCT_ITEM_INVALID_PARTNER_TOKENS";
            public const string ProductItemNotIncludedInAnyShop = "PRODUCT_ITEM_NOT_INCLUDED_IN_ANY_SHOP";
            public const string ProductItemNotVisible = "PRODUCT_ITEM_NOT_VISIBLE";
            public const string ProductNotApproved = "PRODUCT_NOT_APPROVED";
            public const string ProductNotDominantCurrency = "PRODUCT_NOT_DOMINANT_CURRENCY";
            public const string ProductOutOfStock = "PRODUCT_OUT_OF_STOCK";
            public const string ProductUrlEqualsDomain = "PRODUCT_URL_EQUALS_DOMAIN";
            public const string PropertyPriceCurrencyNotSupported = "PROPERTY_PRICE_CURRENCY_NOT_SUPPORTED";
            public const string PropertyPriceTooHigh = "PROPERTY_PRICE_TOO_HIGH";
            public const string PropertyPriceTooLow = "PROPERTY_PRICE_TOO_LOW";
            public const string PropertyUnitPriceCurrencyMismatchItemPriceCurrency = "PROPERTY_UNIT_PRICE_CURRENCY_MISMATCH_ITEM_PRICE_CURRENCY";
            public const string PropertyValueContainsHtmlTags = "PROPERTY_VALUE_CONTAINS_HTML_TAGS";
            public const string PropertyValueDescriptionContainsOffPlatformLink = "PROPERTY_VALUE_DESCRIPTION_CONTAINS_OFF_PLATFORM_LINK";
            public const string PropertyValueFormat = "PROPERTY_VALUE_FORMAT";
            public const string PropertyValueMissing = "PROPERTY_VALUE_MISSING";
            public const string PropertyValueMissingWarning = "PROPERTY_VALUE_MISSING_WARNING";
            public const string PropertyValueNonPositive = "PROPERTY_VALUE_NON_POSITIVE";
            public const string PropertyValueStringExceedsLength = "PROPERTY_VALUE_STRING_EXCEEDS_LENGTH";
            public const string PropertyValueStringTooShort = "PROPERTY_VALUE_STRING_TOO_SHORT";
            public const string PropertyValueUppercase = "PROPERTY_VALUE_UPPERCASE";
            public const string PropertyValueUppercaseWarning = "PROPERTY_VALUE_UPPERCASE_WARNING";
            public const string PurchaseRateBelowAddtocart = "PURCHASE_RATE_BELOW_ADDTOCART";
            public const string PurchaseRateBelowViewcontent = "PURCHASE_RATE_BELOW_VIEWCONTENT";
            public const string QualityDuplicatedDescription = "QUALITY_DUPLICATED_DESCRIPTION";
            public const string QualityItemLinkBroken = "QUALITY_ITEM_LINK_BROKEN";
            public const string QualityItemLinkRedirecting = "QUALITY_ITEM_LINK_REDIRECTING";
            public const string RetailerIdNotProvided = "RETAILER_ID_NOT_PROVIDED";
            public const string RetailerIdUsedByGroup = "RETAILER_ID_USED_BY_GROUP";
            public const string ShopifyInvalidRetailerId = "SHOPIFY_INVALID_RETAILER_ID";
            public const string ShopifyItemMissingShippingProfile = "SHOPIFY_ITEM_MISSING_SHIPPING_PROFILE";
            public const string ShopsPolicyViolation = "SHOPS_POLICY_VIOLATION";
            public const string SubscriptionInfoNotEnabledForFeed = "SUBSCRIPTION_INFO_NOT_ENABLED_FOR_FEED";
            public const string TaxCategoryNotSupportedInUk = "TAX_CATEGORY_NOT_SUPPORTED_IN_UK";
            public const string UniqueProductIdentifierMissing = "UNIQUE_PRODUCT_IDENTIFIER_MISSING";
            public const string UnmatchedEvents = "UNMATCHED_EVENTS";
            public const string UnsupportedProductCategory = "UNSUPPORTED_PRODUCT_CATEGORY";
            public const string VariantAttributeIssue = "VARIANT_ATTRIBUTE_ISSUE";
            public const string VideoFetchFailed = "VIDEO_FETCH_FAILED";
            public const string VideoFetchFailedBadGateway = "VIDEO_FETCH_FAILED_BAD_GATEWAY";
            public const string VideoFetchFailedFileSizeExceeded = "VIDEO_FETCH_FAILED_FILE_SIZE_EXCEEDED";
            public const string VideoFetchFailedForbidden = "VIDEO_FETCH_FAILED_FORBIDDEN";
            public const string VideoFetchFailedLinkBroken = "VIDEO_FETCH_FAILED_LINK_BROKEN";
            public const string VideoFetchFailedTimedOut = "VIDEO_FETCH_FAILED_TIMED_OUT";
            public const string VideoIssueGeneric = "VIDEO_ISSUE_GENERIC";
            public const string VideoNotDownloadable = "VIDEO_NOT_DOWNLOADABLE";
            public const string WhatsappDisabledByUser = "WHATSAPP_DISABLED_BY_USER";
            public const string WhatsappMarketingMessageDisabledByUser = "WHATSAPP_MARKETING_MESSAGE_DISABLED_BY_USER";
            public const string WhatsappMarketingMessagePolicyViolation = "WHATSAPP_MARKETING_MESSAGE_POLICY_VIOLATION";
            public const string WhatsappPolicyViolation = "WHATSAPP_POLICY_VIOLATION";
        }

        public class MarkedForProductLaunch
        {
            public const string Default = "default";
            public const string Marked = "marked";
            public const string NotMarked = "not_marked";
        }

        public class OriginCountry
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

        public class WaComplianceCategory
        {
            public const string CountryOriginExempt = "COUNTRY_ORIGIN_EXEMPT";
            public const string Default = "DEFAULT";
        }

        public async Task<ProductItem> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "products";
            return await ((ProductCatalog)APINode.FromId(parentId, typeof(ProductCatalog), this.Context)).CreateProductAsync(fields, parameters);
        }

        public async Task<ProductItem> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<ProductItem> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<ProductItem>();
        }

    }
}
