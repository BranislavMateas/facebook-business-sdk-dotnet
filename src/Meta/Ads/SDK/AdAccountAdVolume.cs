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
    public class AdAccountAdVolume : APINode
    {
        [JsonProperty("actor_id")]
        public string? ActorId { get; set; }

        [JsonProperty("actor_name")]
        public string? ActorName { get; set; }

        [JsonProperty("ad_limit_scope_business")]
        public Business? AdLimitScopeBusiness { get; set; }

        [JsonProperty("ad_limit_scope_business_manager_id")]
        public string? AdLimitScopeBusinessManagerId { get; set; }

        [JsonProperty("ad_limit_set_by_page_admin")]
        public long? AdLimitSetByPageAdmin { get; set; }

        [JsonProperty("ads_running_or_in_review_count")]
        public long? AdsRunningOrInReviewCount { get; set; }

        [JsonProperty("ads_running_or_in_review_count_subject_to_limit_set_by_page")]
        public long? AdsRunningOrInReviewCountSubjectToLimitSetByPage { get; set; }

        [JsonProperty("current_account_ads_running_or_in_review_count")]
        public long? CurrentAccountAdsRunningOrInReviewCount { get; set; }

        [JsonProperty("future_limit_activation_date")]
        public string? FutureLimitActivationDate { get; set; }

        [JsonProperty("future_limit_on_ads_running_or_in_review")]
        public long? FutureLimitOnAdsRunningOrInReview { get; set; }

        [JsonProperty("limit_on_ads_running_or_in_review")]
        public long? LimitOnAdsRunningOrInReview { get; set; }

        [JsonProperty("recommendations")]
        public List<Object>? Recommendations { get; set; }

        public AdAccountAdVolume()
        {
        }

        public class RecommendationType
        {
            public const string AacCreationPackage = "AAC_CREATION_PACKAGE";
            public const string AbTest = "AB_TEST";
            public const string AccountError = "ACCOUNT_ERROR";
            public const string AccountNeedsCredit = "ACCOUNT_NEEDS_CREDIT";
            public const string AccountSpendLimit = "ACCOUNT_SPEND_LIMIT";
            public const string AccountSpendLimitDuplication = "ACCOUNT_SPEND_LIMIT_DUPLICATION";
            public const string AcoToggle = "ACO_TOGGLE";
            public const string AdsetBudgetSharing = "ADSET_BUDGET_SHARING";
            public const string AdsReporting = "ADS_REPORTING";
            public const string AdsStatus = "ADS_STATUS";
            public const string AdvancedCampaignBudget = "ADVANCED_CAMPAIGN_BUDGET";
            public const string AdvantageAppCampaign = "ADVANTAGE_APP_CAMPAIGN";
            public const string AdvantageCampaignBudgetDuplication = "ADVANTAGE_CAMPAIGN_BUDGET_DUPLICATION";
            public const string AdvantageCustomAudience = "ADVANTAGE_CUSTOM_AUDIENCE";
            public const string AdvantageCustomAudienceDuplication = "ADVANTAGE_CUSTOM_AUDIENCE_DUPLICATION";
            public const string AdvantageCustomAudienceUpsell = "ADVANTAGE_CUSTOM_AUDIENCE_UPSELL";
            public const string AdvantageDetailedTargeting = "ADVANTAGE_DETAILED_TARGETING";
            public const string AdvantageLookalikeAudience = "ADVANTAGE_LOOKALIKE_AUDIENCE";
            public const string AdvantageLookalikeDuplication = "ADVANTAGE_LOOKALIKE_DUPLICATION";
            public const string AdvantagePlusAppCampaign = "ADVANTAGE_PLUS_APP_CAMPAIGN";
            public const string AdvantagePlusAppCampaignPrecreate = "ADVANTAGE_PLUS_APP_CAMPAIGN_PRECREATE";
            public const string AdvantagePlusAudience = "ADVANTAGE_PLUS_AUDIENCE";
            public const string AdvantagePlusAudienceDuplication = "ADVANTAGE_PLUS_AUDIENCE_DUPLICATION";
            public const string AdvantagePlusAudienceFriction = "ADVANTAGE_PLUS_AUDIENCE_FRICTION";
            public const string AdvantagePlusAudienceToggle = "ADVANTAGE_PLUS_AUDIENCE_TOGGLE";
            public const string AdvantagePlusAudienceV2 = "ADVANTAGE_PLUS_AUDIENCE_V2";
            public const string AdvantagePlusCampaignBudget = "ADVANTAGE_PLUS_CAMPAIGN_BUDGET";
            public const string AdvantagePlusCatalogAds = "ADVANTAGE_PLUS_CATALOG_ADS";
            public const string AdvantagePlusCatalogAdsV2 = "ADVANTAGE_PLUS_CATALOG_ADS_V2";
            public const string AdvantagePlusCreative = "ADVANTAGE_PLUS_CREATIVE";
            public const string AdvantagePlusCreativeCatalog = "ADVANTAGE_PLUS_CREATIVE_CATALOG";
            public const string AdvantagePlusCreativeSe = "ADVANTAGE_PLUS_CREATIVE_SE";
            public const string AdvantagePlusLeadCampaign = "ADVANTAGE_PLUS_LEAD_CAMPAIGN";
            public const string AdvantagePlusPlacementsDuplication = "ADVANTAGE_PLUS_PLACEMENTS_DUPLICATION";
            public const string AdvantagePlusPlacementsFriction = "ADVANTAGE_PLUS_PLACEMENTS_FRICTION";
            public const string AdvantagePlusPlacementsV2Duplication = "ADVANTAGE_PLUS_PLACEMENTS_V2_DUPLICATION";
            public const string AdvantageShoppingCampaign = "ADVANTAGE_SHOPPING_CAMPAIGN";
            public const string AdvantageShoppingCampaignFragmentation = "ADVANTAGE_SHOPPING_CAMPAIGN_FRAGMENTATION";
            public const string AdAccountPlacementControlsUpsell = "AD_ACCOUNT_PLACEMENT_CONTROLS_UPSELL";
            public const string AdLiftRecallGoal = "AD_LIFT_RECALL_GOAL";
            public const string AdLiftRecallGoalPrecreate = "AD_LIFT_RECALL_GOAL_PRECREATE";
            public const string AdLiftRecallOptimizationGoal = "AD_LIFT_RECALL_OPTIMIZATION_GOAL";
            public const string AdObjective = "AD_OBJECTIVE";
            public const string AdSetBudgetSharingGuidance = "AD_SET_BUDGET_SHARING_GUIDANCE";
            public const string AemV2Ineligible = "AEM_V2_INELIGIBLE";
            public const string AggregatedBidLimited = "AGGREGATED_BID_LIMITED";
            public const string AggregatedBudgetLimited = "AGGREGATED_BUDGET_LIMITED";
            public const string AggregatedCostLimited = "AGGREGATED_COST_LIMITED";
            public const string AiGeneratedIcebreakers = "AI_GENERATED_ICEBREAKERS";
            public const string AmaUpsell = "AMA_UPSELL";
            public const string ApluscAddOverlays = "APLUSC_ADD_OVERLAYS";
            public const string ApluscBizAiAgent = "APLUSC_BIZ_AI_AGENT";
            public const string ApluscDynamicDescription = "APLUSC_DYNAMIC_DESCRIPTION";
            public const string ApluscFlexibleMedia = "APLUSC_FLEXIBLE_MEDIA";
            public const string ApluscImageBackgroundGeneration = "APLUSC_IMAGE_BACKGROUND_GENERATION";
            public const string ApluscMusic = "APLUSC_MUSIC";
            public const string ApluscRelevantComments = "APLUSC_RELEVANT_COMMENTS";
            public const string ApluscStandardEnhancementsBundle = "APLUSC_STANDARD_ENHANCEMENTS_BUNDLE";
            public const string ApluscTextImprovements = "APLUSC_TEXT_IMPROVEMENTS";
            public const string ApluscVideoExpansion = "APLUSC_VIDEO_EXPANSION";
            public const string ApluscVisualTouchups = "APLUSC_VISUAL_TOUCHUPS";
            public const string AplusCCatalogDuplication = "APLUS_C_CATALOG_DUPLICATION";
            public const string AppAemV2InstallationPromotion = "APP_AEM_V2_INSTALLATION_PROMOTION";
            public const string AppEngagedViewConversionsDuplication = "APP_ENGAGED_VIEW_CONVERSIONS_DUPLICATION";
            public const string AscAutomation = "ASC_AUTOMATION";
            public const string AscBudgetOptimization = "ASC_BUDGET_OPTIMIZATION";
            public const string AscCreationPackage = "ASC_CREATION_PACKAGE";
            public const string AscFragmentationV2 = "ASC_FRAGMENTATION_V2";
            public const string AscPrecreate = "ASC_PRECREATE";
            public const string AspectRatio = "ASPECT_RATIO";
            public const string Atleast6Placements = "ATLEAST_6_PLACEMENTS";
            public const string AuctionOverlap = "AUCTION_OVERLAP";
            public const string AuctionOverlapConsolidation = "AUCTION_OVERLAP_CONSOLIDATION";
            public const string AudienceExpansion = "AUDIENCE_EXPANSION";
            public const string AudienceExpansionGeoradius = "AUDIENCE_EXPANSION_GEORADIUS";
            public const string AudienceExpansionLookalike = "AUDIENCE_EXPANSION_LOOKALIKE";
            public const string AudienceExpansionRetargeting = "AUDIENCE_EXPANSION_RETARGETING";
            public const string AudienceLearningLimited = "AUDIENCE_LEARNING_LIMITED";
            public const string AutobidToManualBid = "AUTOBID_TO_MANUAL_BID";
            public const string AutoflowOptIn = "AUTOFLOW_OPT_IN";
            public const string AutoflowOptInFallbackDuplicationFlow = "AUTOFLOW_OPT_IN_FALLBACK_DUPLICATION_FLOW";
            public const string AutoflowOptInV2 = "AUTOFLOW_OPT_IN_V2";
            public const string AutomaticPlacements = "AUTOMATIC_PLACEMENTS";
            public const string AutomaticPlacementsV2 = "AUTOMATIC_PLACEMENTS_V2";
            public const string AutomaticPlacementsV3 = "AUTOMATIC_PLACEMENTS_V3";
            public const string AutomaticPlacementsV4 = "AUTOMATIC_PLACEMENTS_V4";
            public const string AutoBid = "AUTO_BID";
            public const string AutoCatSelectionEnhancement = "AUTO_CAT_SELECTION_ENHANCEMENT";
            public const string B2pMessagingUpsell = "B2P_MESSAGING_UPSELL";
            public const string BackgroundGeneration = "BACKGROUND_GENERATION";
            public const string BidLimitedSensitive = "BID_LIMITED_SENSITIVE";
            public const string BidLimitedStarving = "BID_LIMITED_STARVING";
            public const string BlendedAds = "BLENDED_ADS";
            public const string BlendedAdsDuplication = "BLENDED_ADS_DUPLICATION";
            public const string BlendedAdsForShopsAdsDuplication = "BLENDED_ADS_FOR_SHOPS_ADS_DUPLICATION";
            public const string BpbaaWithCapiUpsell = "BPBAA_WITH_CAPI_UPSELL";
            public const string BroadgeoAmUpsellGuidance = "BROADGEO_AM_UPSELL_GUIDANCE";
            public const string BroadTargeting = "BROAD_TARGETING";
            public const string BudgetAmortization = "BUDGET_AMORTIZATION";
            public const string BudgetLimited = "BUDGET_LIMITED";
            public const string BudgetReallocation = "BUDGET_REALLOCATION";
            public const string BudgetSeasonalGuidance = "BUDGET_SEASONAL_GUIDANCE";
            public const string BusinessAiAgentUpsell = "BUSINESS_AI_AGENT_UPSELL";
            public const string CallAdsDaypartingL3Recommendation = "CALL_ADS_DAYPARTING_L3_RECOMMENDATION";
            public const string CampaignConsolidationWithFlex = "CAMPAIGN_CONSOLIDATION_WITH_FLEX";
            public const string CampaignGuidanceNavigatorReelsTips = "CAMPAIGN_GUIDANCE_NAVIGATOR_REELS_TIPS";
            public const string CampaignSpendLimit = "CAMPAIGN_SPEND_LIMIT";
            public const string Capi = "CAPI";
            public const string CapiCrmFunnel = "CAPI_CRM_FUNNEL";
            public const string CapiCrmGuidance = "CAPI_CRM_GUIDANCE";
            public const string CapiCrmGuidanceV2 = "CAPI_CRM_GUIDANCE_V2";
            public const string CapiCrmSetup = "CAPI_CRM_SETUP";
            public const string CapiEventCoverage = "CAPI_EVENT_COVERAGE";
            public const string CapiPenetration = "CAPI_PENETRATION";
            public const string CapiPerformanceMatchKey = "CAPI_PERFORMANCE_MATCH_KEY";
            public const string CapiPerformanceMatchKeyV2 = "CAPI_PERFORMANCE_MATCH_KEY_V2";
            public const string CashRewardsOptIn = "CASH_REWARDS_OPT_IN";
            public const string CatalogDynamicMedia = "CATALOG_DYNAMIC_MEDIA";
            public const string CatalogMatchRate = "CATALOG_MATCH_RATE";
            public const string CommerceShopsAdsDuplication = "COMMERCE_SHOPS_ADS_DUPLICATION";
            public const string ConnectedSources = "CONNECTED_SOURCES";
            public const string ConnectedSourcesDuplication = "CONNECTED_SOURCES_DUPLICATION";
            public const string ConnectFacebookPageToInstagram = "CONNECT_FACEBOOK_PAGE_TO_INSTAGRAM";
            public const string ConnectFacebookPageToWhatsapp = "CONNECT_FACEBOOK_PAGE_TO_WHATSAPP";
            public const string ConversionLeadsOptimization = "CONVERSION_LEADS_OPTIMIZATION";
            public const string ConversionLeadsOptimizationDuplication = "CONVERSION_LEADS_OPTIMIZATION_DUPLICATION";
            public const string ConversionLeadsOptimizationIntegrated = "CONVERSION_LEADS_OPTIMIZATION_INTEGRATED";
            public const string ConversionLeadsOptimizationV2 = "CONVERSION_LEADS_OPTIMIZATION_V2";
            public const string ConversionLeadAds = "CONVERSION_LEAD_ADS";
            public const string CostGoal = "COST_GOAL";
            public const string CostGoalBudgetLimited = "COST_GOAL_BUDGET_LIMITED";
            public const string CostGoalCpaLimited = "COST_GOAL_CPA_LIMITED";
            public const string CostPerResult = "COST_PER_RESULT";
            public const string CreationPackageUpgradeToAsc = "CREATION_PACKAGE_UPGRADE_TO_ASC";
            public const string CreationPackageUpgradeToCtx = "CREATION_PACKAGE_UPGRADE_TO_CTX";
            public const string CreationPackageUpgradeToTla = "CREATION_PACKAGE_UPGRADE_TO_TLA";
            public const string CreationPackageUpgradeToTmc = "CREATION_PACKAGE_UPGRADE_TO_TMC";
            public const string CreativeBadge = "CREATIVE_BADGE";
            public const string CreativeDiversity = "CREATIVE_DIVERSITY";
            public const string CreativeFatigue = "CREATIVE_FATIGUE";
            public const string CreativeFatigueDuplication = "CREATIVE_FATIGUE_DUPLICATION";
            public const string CreativeFatigueHourly = "CREATIVE_FATIGUE_HOURLY";
            public const string CreativeLimited = "CREATIVE_LIMITED";
            public const string CreativeLimitedDuplication = "CREATIVE_LIMITED_DUPLICATION";
            public const string CreativeLimitedHourly = "CREATIVE_LIMITED_HOURLY";
            public const string CreatorAdsPaConversion = "CREATOR_ADS_PA_CONVERSION";
            public const string Cta = "CTA";
            public const string CtdLeadsOptimization = "CTD_LEADS_OPTIMIZATION";
            public const string CtdPurchaseOptimization = "CTD_PURCHASE_OPTIMIZATION";
            public const string CtmAdObjectiveGrowth = "CTM_AD_OBJECTIVE_GROWTH";
            public const string CtmLeadsOptimizationUpsell = "CTM_LEADS_OPTIMIZATION_UPSELL";
            public const string CtmLoOdaxPhase2 = "CTM_LO_ODAX_PHASE_2";
            public const string CtmPoOdaxPhase2 = "CTM_PO_ODAX_PHASE_2";
            public const string CtmVoOdaxPhase2 = "CTM_VO_ODAX_PHASE_2";
            public const string CtxBudgetOptimization = "CTX_BUDGET_OPTIMIZATION";
            public const string CtxCreationPackage = "CTX_CREATION_PACKAGE";
            public const string CtxCreationPackageV2 = "CTX_CREATION_PACKAGE_V2";
            public const string CtxCreativeLowOutcomeWarning = "CTX_CREATIVE_LOW_OUTCOME_WARNING";
            public const string CtxCtaUpgradeInDuplication = "CTX_CTA_UPGRADE_IN_DUPLICATION";
            public const string CtxCtmpoUpgrade = "CTX_CTMPO_UPGRADE";
            public const string CtxCtwaloUpgrade = "CTX_CTWALO_UPGRADE";
            public const string CtxCtwapoUpgrade = "CTX_CTWAPO_UPGRADE";
            public const string CtxGuidance = "CTX_GUIDANCE";
            public const string CtxHvs = "CTX_HVS";
            public const string CtxHvsV2 = "CTX_HVS_V2";
            public const string CtxMultiMessageDestination = "CTX_MULTI_MESSAGE_DESTINATION";
            public const string CtxPrecreate = "CTX_PRECREATE";
            public const string CtxProductExtensionDuplication = "CTX_PRODUCT_EXTENSION_DUPLICATION";
            public const string CtxSabrCbo = "CTX_SABR_CBO";
            public const string CtxSabrNonCbo = "CTX_SABR_NON_CBO";
            public const string CtxSmartDefaulting = "CTX_SMART_DEFAULTING";
            public const string CtxValueOptimizationCtmPoToVo = "CTX_VALUE_OPTIMIZATION_CTM_PO_TO_VO";
            public const string CtxZoCbo = "CTX_ZO_CBO";
            public const string CtxZoNonCbo = "CTX_ZO_NON_CBO";
            public const string CustomAudienceRelaxation = "CUSTOM_AUDIENCE_RELAXATION";
            public const string DaAdvantagePlusCreativeInfoLabels = "DA_ADVANTAGE_PLUS_CREATIVE_INFO_LABELS";
            public const string DaDuplicationProductTags = "DA_DUPLICATION_PRODUCT_TAGS";
            public const string DeadLink = "DEAD_LINK";
            public const string DefragmentationAcb = "DEFRAGMENTATION_ACB";
            public const string DefragmentationAcbDuplication = "DEFRAGMENTATION_ACB_DUPLICATION";
            public const string DefragmentationUsingValueRulesTestV2 = "DEFRAGMENTATION_USING_VALUE_RULES_TEST_V2";
            public const string DeliveryDependentCreativeLimited = "DELIVERY_DEPENDENT_CREATIVE_LIMITED";
            public const string DeliveryError = "DELIVERY_ERROR";
            public const string DeliveryErrorV2 = "DELIVERY_ERROR_V2";
            public const string DeliveryWarning = "DELIVERY_WARNING";
            public const string DynamicAdvantageCampaignBudget = "DYNAMIC_ADVANTAGE_CAMPAIGN_BUDGET";
            public const string EcosystemBidReduceL1Cardinality = "ECOSYSTEM_BID_REDUCE_L1_CARDINALITY";
            public const string EmailCaptureUpsellGuidance = "EMAIL_CAPTURE_UPSELL_GUIDANCE";
            public const string EnableWhatsAppAdsDataSharing = "ENABLE_WHATS_APP_ADS_DATA_SHARING";
            public const string EngagedViewConversionsCreation = "ENGAGED_VIEW_CONVERSIONS_CREATION";
            public const string EvcAppDuplicationUpgrade = "EVC_APP_DUPLICATION_UPGRADE";
            public const string EvcWebDuplicationUpgrade = "EVC_WEB_DUPLICATION_UPGRADE";
            public const string F2ConversionLocation = "F2_CONVERSION_LOCATION";
            public const string Fragmentation = "FRAGMENTATION";
            public const string FragmentationResolutionUpdate = "FRAGMENTATION_RESOLUTION_UPDATE";
            public const string FragmentationV2 = "FRAGMENTATION_V2";
            public const string FragmentationV3 = "FRAGMENTATION_V3";
            public const string FragmentationV4 = "FRAGMENTATION_V4";
            public const string GenerativeUncropDuplication = "GENERATIVE_UNCROP_DUPLICATION";
            public const string GenAiMvp = "GEN_AI_MVP";
            public const string GesTest = "GES_TEST";
            public const string GuidanceCenterCodeGen = "GUIDANCE_CENTER_CODE_GEN";
            public const string HeuristicDefaultDuration = "HEURISTIC_DEFAULT_DURATION";
            public const string HighCost = "HIGH_COST";
            public const string HistoricalBenchmark = "HISTORICAL_BENCHMARK";
            public const string IaaRoasOptimization = "IAA_ROAS_OPTIMIZATION";
            public const string IgMultiAds = "IG_MULTI_ADS";
            public const string IgSurfacesManualPlacements = "IG_SURFACES_MANUAL_PLACEMENTS";
            public const string IncrementalAttribution = "INCREMENTAL_ATTRIBUTION";
            public const string InstantFormsLeads = "INSTANT_FORMS_LEADS";
            public const string InAppAdImpressionRoasAndroid = "IN_APP_AD_IMPRESSION_ROAS_ANDROID";
            public const string LandingPageView = "LANDING_PAGE_VIEW";
            public const string LandingPageViewOptimizationGoal = "LANDING_PAGE_VIEW_OPTIMIZATION_GOAL";
            public const string LandingPageViewOptimizationGoalV2 = "LANDING_PAGE_VIEW_OPTIMIZATION_GOAL_V2";
            public const string LandingPageViewPrecreate = "LANDING_PAGE_VIEW_PRECREATE";
            public const string LeadAdsDfcaLookalikeAdoption = "LEAD_ADS_DFCA_LOOKALIKE_ADOPTION";
            public const string LeadAdsGuidance = "LEAD_ADS_GUIDANCE";
            public const string LearningLimited = "LEARNING_LIMITED";
            public const string LearningPauseFriction = "LEARNING_PAUSE_FRICTION";
            public const string LearningPhaseBudgetEdits = "LEARNING_PHASE_BUDGET_EDITS";
            public const string LiveVideoAds = "LIVE_VIDEO_ADS";
            public const string LowBudgetUtilization = "LOW_BUDGET_UTILIZATION";
            public const string LowOutcome = "LOW_OUTCOME";
            public const string MarketingMessages = "MARKETING_MESSAGES";
            public const string MerlinGuidance = "MERLIN_GUIDANCE";
            public const string MessagingEvents = "MESSAGING_EVENTS";
            public const string MessagingEventsPrecreate = "MESSAGING_EVENTS_PRECREATE";
            public const string MessagingPartners = "MESSAGING_PARTNERS";
            public const string MessagingPartnersPrecreate = "MESSAGING_PARTNERS_PRECREATE";
            public const string MessagingPartnersV2 = "MESSAGING_PARTNERS_V2";
            public const string MetaVerifiedAdsPerformanceGuidance = "META_VERIFIED_ADS_PERFORMANCE_GUIDANCE";
            public const string MissingOrInvalidParameters = "MISSING_OR_INVALID_PARAMETERS";
            public const string MixedFormats = "MIXED_FORMATS";
            public const string MixedFormatsV2 = "MIXED_FORMATS_V2";
            public const string MixedFormatsV3 = "MIXED_FORMATS_V3";
            public const string MixedPaCombineAdsets = "MIXED_PA_COMBINE_ADSETS";
            public const string MmtCarouselToVideo = "MMT_CAROUSEL_TO_VIDEO";
            public const string MobileFirstCreative = "MOBILE_FIRST_CREATIVE";
            public const string MobileFirstVideo = "MOBILE_FIRST_VIDEO";
            public const string MrAemv2subKconsolidation = "MR_AEMV2SUB_KCONSOLIDATION";
            public const string MultiAdvertiserAds = "MULTI_ADVERTISER_ADS";
            public const string MultiText = "MULTI_TEXT";
            public const string Music = "MUSIC";
            public const string MusicV2 = "MUSIC_V2";
            public const string NarrowWebsiteCustomAudience = "NARROW_WEBSITE_CUSTOM_AUDIENCE";
            public const string NotApplicable = "NOT_APPLICABLE";
            public const string NoDeliveryStatus = "NO_DELIVERY_STATUS";
            public const string OffsiteConversion = "OFFSITE_CONVERSION";
            public const string OffsiteConversionAr = "OFFSITE_CONVERSION_AR";
            public const string OffsiteConversionBasedOnSignals = "OFFSITE_CONVERSION_BASED_ON_SIGNALS";
            public const string OffsiteConversionLeadsOptimization = "OFFSITE_CONVERSION_LEADS_OPTIMIZATION";
            public const string OffsiteConversionV2 = "OFFSITE_CONVERSION_V2";
            public const string OmniOptimization = "OMNI_OPTIMIZATION";
            public const string OptimalBau = "OPTIMAL_BAU";
            public const string OutcomeForecasterBudgetRecommendation = "OUTCOME_FORECASTER_BUDGET_RECOMMENDATION";
            public const string OutcomeForecasterShadowLogging = "OUTCOME_FORECASTER_SHADOW_LOGGING";
            public const string PartnershipAds = "PARTNERSHIP_ADS";
            public const string PartnershipAdsDynamicHeader = "PARTNERSHIP_ADS_DYNAMIC_HEADER";
            public const string PaymentMethod = "PAYMENT_METHOD";
            public const string PerformantCreativeReelsOptIn = "PERFORMANT_CREATIVE_REELS_OPT_IN";
            public const string PerformantCreativeReelsOptInV2 = "PERFORMANT_CREATIVE_REELS_OPT_IN_V2";
            public const string PfrL1InlineMmt = "PFR_L1_INLINE_MMT";
            public const string PixellessLpvOptimizationGoal = "PIXELLESS_LPV_OPTIMIZATION_GOAL";
            public const string PixelOptimizationAam = "PIXEL_OPTIMIZATION_AAM";
            public const string PixelOptimizationAamPrecreate = "PIXEL_OPTIMIZATION_AAM_PRECREATE";
            public const string PixelOptimizationHie = "PIXEL_OPTIMIZATION_HIE";
            public const string PixelOptimizationHiePrecreate = "PIXEL_OPTIMIZATION_HIE_PRECREATE";
            public const string PixelOptimizationHieV2 = "PIXEL_OPTIMIZATION_HIE_V2";
            public const string PixelSetup = "PIXEL_SETUP";
            public const string PixelSetupPrecreate = "PIXEL_SETUP_PRECREATE";
            public const string PixelUpsell = "PIXEL_UPSELL";
            public const string PixelUpsellV2 = "PIXEL_UPSELL_V2";
            public const string PlacementsLiquidityAutomaticGuidance = "PLACEMENTS_LIQUIDITY_AUTOMATIC_GUIDANCE";
            public const string PredictiveCreativeLimited = "PREDICTIVE_CREATIVE_LIMITED";
            public const string PredictiveCreativeLimitedHourly = "PREDICTIVE_CREATIVE_LIMITED_HOURLY";
            public const string PreparingStatus = "PREPARING_STATUS";
            public const string ProductExtensionsGuidance = "PRODUCT_EXTENSIONS_GUIDANCE";
            public const string ProductSetBoosting = "PRODUCT_SET_BOOSTING";
            public const string PromoAdsUpsellGuidance = "PROMO_ADS_UPSELL_GUIDANCE";
            public const string PurchaseOptimization = "PURCHASE_OPTIMIZATION";
            public const string RapidLearningLimited = "RAPID_LEARNING_LIMITED";
            public const string RapidLearningPhase = "RAPID_LEARNING_PHASE";
            public const string ReachOptimizationGoal = "REACH_OPTIMIZATION_GOAL";
            public const string ReachOptimizationGoalPrecreate = "REACH_OPTIMIZATION_GOAL_PRECREATE";
            public const string ReelsDuplicationUpsell = "REELS_DUPLICATION_UPSELL";
            public const string ReelsMusicDuplication = "REELS_MUSIC_DUPLICATION";
            public const string ReelsPcAndMobileFirstCreative = "REELS_PC_AND_MOBILE_FIRST_CREATIVE";
            public const string ReelsPcRecommendation = "REELS_PC_RECOMMENDATION";
            public const string ReelsPcRecommendationV2 = "REELS_PC_RECOMMENDATION_V2";
            public const string ReelsPerformantCreative = "REELS_PERFORMANT_CREATIVE";
            public const string ReelsPlacement = "REELS_PLACEMENT";
            public const string Revert = "REVERT";
            public const string ReviewCreativeDuplicatedRejectedAds = "REVIEW_CREATIVE_DUPLICATED_REJECTED_ADS";
            public const string SabrDefaultDuration = "SABR_DEFAULT_DURATION";
            public const string SalesConversion = "SALES_CONVERSION";
            public const string SavedAudience = "SAVED_AUDIENCE";
            public const string ScaleGoodCampaign = "SCALE_GOOD_CAMPAIGN";
            public const string ScaleGoodCampaignDuplication = "SCALE_GOOD_CAMPAIGN_DUPLICATION";
            public const string ScaleGoodCampaignSmb = "SCALE_GOOD_CAMPAIGN_SMB";
            public const string ScaleGoodCampaignV2 = "SCALE_GOOD_CAMPAIGN_V2";
            public const string ScaleGoodCampaignV2Duplication = "SCALE_GOOD_CAMPAIGN_V2_DUPLICATION";
            public const string ScaleGoodCtxCampaign = "SCALE_GOOD_CTX_CAMPAIGN";
            public const string ScaleGoodCtxCampaignsDuplication = "SCALE_GOOD_CTX_CAMPAIGNS_DUPLICATION";
            public const string SeasonalCampaigns = "SEASONAL_CAMPAIGNS";
            public const string SemanticBasedAudienceDuplication = "SEMANTIC_BASED_AUDIENCE_DUPLICATION";
            public const string SemanticBasedAudienceExpansion = "SEMANTIC_BASED_AUDIENCE_EXPANSION";
            public const string SetupPixel = "SETUP_PIXEL";
            public const string ShopsAds = "SHOPS_ADS";
            public const string ShopsAdsDuplication = "SHOPS_ADS_DUPLICATION";
            public const string ShopsAdsSaoff = "SHOPS_ADS_SAOFF";
            public const string ShopsAdsTrafficCapSettings = "SHOPS_ADS_TRAFFIC_CAP_SETTINGS";
            public const string ShopAdsV2 = "SHOP_ADS_V2";
            public const string SignalsDownFunnelEventOptimization = "SIGNALS_DOWN_FUNNEL_EVENT_OPTIMIZATION";
            public const string SignalsGrowthCapi = "SIGNALS_GROWTH_CAPI";
            public const string SignalsGrowthCapiPrecreate = "SIGNALS_GROWTH_CAPI_PRECREATE";
            public const string SignalsGrowthCapiTable = "SIGNALS_GROWTH_CAPI_TABLE";
            public const string SignalsGrowthCapiV2 = "SIGNALS_GROWTH_CAPI_V2";
            public const string SignalsVoUsingCoModel = "SIGNALS_VO_USING_CO_MODEL";
            public const string SimilarAdvertiserBudgetRecommendation = "SIMILAR_ADVERTISER_BUDGET_RECOMMENDATION";
            public const string SiteExtensionsDuplication = "SITE_EXTENSIONS_DUPLICATION";
            public const string SiteExtensionsGuidance = "SITE_EXTENSIONS_GUIDANCE";
            public const string SixPlusManualPlacements = "SIX_PLUS_MANUAL_PLACEMENTS";
            public const string SixPlusPlacementsDuplication = "SIX_PLUS_PLACEMENTS_DUPLICATION";
            public const string SpendLimit = "SPEND_LIMIT";
            public const string SydTestMode = "SYD_TEST_MODE";
            public const string TailoredLeadAdCampaign = "TAILORED_LEAD_AD_CAMPAIGN";
            public const string TailoredMessagesCampaign = "TAILORED_MESSAGES_CAMPAIGN";
            public const string TargetingCreativeFragmentation = "TARGETING_CREATIVE_FRAGMENTATION";
            public const string ThreecoWebPlusAppUpsell = "THREECO_WEB_PLUS_APP_UPSELL";
            public const string TlaCreationPackage = "TLA_CREATION_PACKAGE";
            public const string TopAdsetsWithAdsUnderCap = "TOP_ADSETS_WITH_ADS_UNDER_CAP";
            public const string TopCampaignsWithAdsUnderCap = "TOP_CAMPAIGNS_WITH_ADS_UNDER_CAP";
            public const string TwoPGuidanceCardAaa = "TWO_P_GUIDANCE_CARD_AAA";
            public const string TwoPGuidanceCardAutoPlacement = "TWO_P_GUIDANCE_CARD_AUTO_PLACEMENT";
            public const string TwoPGuidanceCardCboOff = "TWO_P_GUIDANCE_CARD_CBO_OFF";
            public const string TwoPGuidanceCardCtmPreflight = "TWO_P_GUIDANCE_CARD_CTM_PREFLIGHT";
            public const string UncropImage = "UNCROP_IMAGE";
            public const string UneconomicalAdsThrottling = "UNECONOMICAL_ADS_THROTTLING";
            public const string UnifiedInbox = "UNIFIED_INBOX";
            public const string UnusedBudget = "UNUSED_BUDGET";
            public const string UpperFunnelToLeadInstantForm = "UPPER_FUNNEL_TO_LEAD_INSTANT_FORM";
            public const string ValueCoCampaignsLowPurchaseDq = "VALUE_CO_CAMPAIGNS_LOW_PURCHASE_DQ";
            public const string ValueDiagnosticsGuidance = "VALUE_DIAGNOSTICS_GUIDANCE";
            public const string ValueOptimizationGoal = "VALUE_OPTIMIZATION_GOAL";
            public const string ValueRulesGuidance = "VALUE_RULES_GUIDANCE";
            public const string VideoLength = "VIDEO_LENGTH";
            public const string VideoViewsUpsell = "VIDEO_VIEWS_UPSELL";
            public const string VideoViewsUpsellPrecreate = "VIDEO_VIEWS_UPSELL_PRECREATE";
            public const string VoInAppPurchase = "VO_IN_APP_PURCHASE";
            public const string VoVt1dDefaulting = "VO_VT_1D_DEFAULTING";
            public const string WaMessagingPartners = "WA_MESSAGING_PARTNERS";
            public const string WaMessagingPartnersPrecreate = "WA_MESSAGING_PARTNERS_PRECREATE";
            public const string WaMessagingPartnersV2 = "WA_MESSAGING_PARTNERS_V2";
            public const string WebsiteAndCallsUpsell = "WEBSITE_AND_CALLS_UPSELL";
            public const string WebsiteAndInstantFormL2 = "WEBSITE_AND_INSTANT_FORM_L2";
            public const string WebEngagedViewConversions = "WEB_ENGAGED_VIEW_CONVERSIONS";
            public const string WtwaUpsellInDuplication = "WTWA_UPSELL_IN_DUPLICATION";
            public const string WtwaUpsellInSydAndAmTable = "WTWA_UPSELL_IN_SYD_AND_AM_TABLE";
            public const string YiTest = "YI_TEST";
            public const string ZeroConversion = "ZERO_CONVERSION";
            public const string ZeroImpression = "ZERO_IMPRESSION";
            public const string ZeroOutcomeBudget = "ZERO_OUTCOME_BUDGET";
        }

    }
}
