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
    public class AdActivity : APINode
    {
        [JsonProperty("actor_id")]
        public string? ActorId { get; set; }

        [JsonProperty("actor_name")]
        public string? ActorName { get; set; }

        [JsonProperty("application_id")]
        public string? ApplicationId { get; set; }

        [JsonProperty("application_name")]
        public string? ApplicationName { get; set; }

        [JsonProperty("date_time_in_timezone")]
        public string? DateTimeInTimezone { get; set; }

        [JsonProperty("event_time")]
        public string? EventTime { get; set; }

        [JsonProperty("event_type")]
        public EventType? EventType { get; set; }

        [JsonProperty("extra_data")]
        public string? ExtraData { get; set; }

        [JsonProperty("object_id")]
        public string? ObjectId { get; set; }

        [JsonProperty("object_name")]
        public string? ObjectName { get; set; }

        [JsonProperty("object_type")]
        public string? ObjectType { get; set; }

        [JsonProperty("translated_event_type")]
        public string? TranslatedEventType { get; set; }

        public AdActivity()
        {
        }

        public class EventType
        {
            public const string AcceptCustomAudienceAppeal = "accept_custom_audience_appeal";
            public const string AccountSpendingLimitReached = "account_spending_limit_reached";
            public const string AdAccountAddUserToRole = "ad_account_add_user_to_role";
            public const string AdAccountBillingCharge = "ad_account_billing_charge";
            public const string AdAccountBillingChargeFailed = "ad_account_billing_charge_failed";
            public const string AdAccountBillingChargeback = "ad_account_billing_chargeback";
            public const string AdAccountBillingChargebackReversal = "ad_account_billing_chargeback_reversal";
            public const string AdAccountBillingDecline = "ad_account_billing_decline";
            public const string AdAccountBillingRefund = "ad_account_billing_refund";
            public const string AdAccountRemoveSpendLimit = "ad_account_remove_spend_limit";
            public const string AdAccountRemoveUserFromRole = "ad_account_remove_user_from_role";
            public const string AdAccountResetSpendLimit = "ad_account_reset_spend_limit";
            public const string AdAccountSetBusinessInformation = "ad_account_set_business_information";
            public const string AdAccountUpdateAudienceTypeUrlParameter = "ad_account_update_audience_type_url_parameter";
            public const string AdAccountUpdateSpendLimit = "ad_account_update_spend_limit";
            public const string AdAccountUpdateStatus = "ad_account_update_status";
            public const string AdReviewApproved = "ad_review_approved";
            public const string AdReviewDeclined = "ad_review_declined";
            public const string AdaccountUpdateAudienceSegment = "adaccount_update_audience_segment";
            public const string AddFundingSource = "add_funding_source";
            public const string AddImages = "add_images";
            public const string ApplyRestrictionsCustomAudience = "apply_restrictions_custom_audience";
            public const string BillingEvent = "billing_event";
            public const string CampaignEnded = "campaign_ended";
            public const string CampaignSpendingLimitReached = "campaign_spending_limit_reached";
            public const string ConversionEventUpdated = "conversion_event_updated";
            public const string CreateAd = "create_ad";
            public const string CreateAdSet = "create_ad_set";
            public const string CreateAdaccountAgencyFee = "create_adaccount_agency_fee";
            public const string CreateAudience = "create_audience";
            public const string CreateCampaignGroup = "create_campaign_group";
            public const string CreateCampaignGroupAgencyFee = "create_campaign_group_agency_fee";
            public const string CreateCampaignLegacy = "create_campaign_legacy";
            public const string CreateCustomAudienceAppeal = "create_custom_audience_appeal";
            public const string DeleteAudience = "delete_audience";
            public const string DeleteImages = "delete_images";
            public const string DiAdSetLearningStageExit = "di_ad_set_learning_stage_exit";
            public const string EditAndUpdateAdCreative = "edit_and_update_ad_creative";
            public const string EditImages = "edit_images";
            public const string FirstDeliveryEvent = "first_delivery_event";
            public const string FundingEventInitiated = "funding_event_initiated";
            public const string FundingEventSuccessful = "funding_event_successful";
            public const string LifetimeBudgetSpent = "lifetime_budget_spent";
            public const string MergeCampaigns = "merge_campaigns";
            public const string ReceiveAudience = "receive_audience";
            public const string RejectCustomAudienceAppeal = "reject_custom_audience_appeal";
            public const string RemoveFundingSource = "remove_funding_source";
            public const string RemoveSharedAudience = "remove_shared_audience";
            public const string ShareAudience = "share_audience";
            public const string Unknown = "unknown";
            public const string UnshareAudience = "unshare_audience";
            public const string UpdateAdBidInfo = "update_ad_bid_info";
            public const string UpdateAdBidType = "update_ad_bid_type";
            public const string UpdateAdCreative = "update_ad_creative";
            public const string UpdateAdFriendlyName = "update_ad_friendly_name";
            public const string UpdateAdLabels = "update_ad_labels";
            public const string UpdateAdRunStatus = "update_ad_run_status";
            public const string UpdateAdRunStatusToBeSetAfterReview = "update_ad_run_status_to_be_set_after_review";
            public const string UpdateAdSetAdKeywords = "update_ad_set_ad_keywords";
            public const string UpdateAdSetBidAdjustments = "update_ad_set_bid_adjustments";
            public const string UpdateAdSetBidStrategy = "update_ad_set_bid_strategy";
            public const string UpdateAdSetBidding = "update_ad_set_bidding";
            public const string UpdateAdSetBudget = "update_ad_set_budget";
            public const string UpdateAdSetDuration = "update_ad_set_duration";
            public const string UpdateAdSetLearningStageStatus = "update_ad_set_learning_stage_status";
            public const string UpdateAdSetMinSpendTarget = "update_ad_set_min_spend_target";
            public const string UpdateAdSetName = "update_ad_set_name";
            public const string UpdateAdSetOptimizationGoal = "update_ad_set_optimization_goal";
            public const string UpdateAdSetRunStatus = "update_ad_set_run_status";
            public const string UpdateAdSetSpendCap = "update_ad_set_spend_cap";
            public const string UpdateAdSetTargetSpec = "update_ad_set_target_spec";
            public const string UpdateAdTargetsSpec = "update_ad_targets_spec";
            public const string UpdateAdaccountAgencyFee = "update_adaccount_agency_fee";
            public const string UpdateAdaccountAgencyFeeStatus = "update_adaccount_agency_fee_status";
            public const string UpdateAdgroupStopDelivery = "update_adgroup_stop_delivery";
            public const string UpdateAudience = "update_audience";
            public const string UpdateBudgetFlexToggleStatus = "update_budget_flex_toggle_status";
            public const string UpdateCampaignAdScheduling = "update_campaign_ad_scheduling";
            public const string UpdateCampaignBudget = "update_campaign_budget";
            public const string UpdateCampaignBudgetOptimizationTogglingStatus = "update_campaign_budget_optimization_toggling_status";
            public const string UpdateCampaignBudgetSchedulingState = "update_campaign_budget_scheduling_state";
            public const string UpdateCampaignConversionGoal = "update_campaign_conversion_goal";
            public const string UpdateCampaignDeliveryDestination = "update_campaign_delivery_destination";
            public const string UpdateCampaignDeliveryType = "update_campaign_delivery_type";
            public const string UpdateCampaignGroupAdScheduling = "update_campaign_group_ad_scheduling";
            public const string UpdateCampaignGroupAgencyFee = "update_campaign_group_agency_fee";
            public const string UpdateCampaignGroupBudgetSchedulingState = "update_campaign_group_budget_scheduling_state";
            public const string UpdateCampaignGroupDeliveryType = "update_campaign_group_delivery_type";
            public const string UpdateCampaignGroupHighDemandPeriods = "update_campaign_group_high_demand_periods";
            public const string UpdateCampaignGroupSpendCap = "update_campaign_group_spend_cap";
            public const string UpdateCampaignHighDemandPeriods = "update_campaign_high_demand_periods";
            public const string UpdateCampaignName = "update_campaign_name";
            public const string UpdateCampaignRunStatus = "update_campaign_run_status";
            public const string UpdateCampaignSchedule = "update_campaign_schedule";
            public const string UpdateCampaignValueAdjustmentRule = "update_campaign_value_adjustment_rule";
            public const string UpdateDeliveryTypeCrossLevelShift = "update_delivery_type_cross_level_shift";
        }

        public class Category
        {
            public const string Account = "ACCOUNT";
            public const string Ad = "AD";
            public const string AdKeywords = "AD_KEYWORDS";
            public const string AdSet = "AD_SET";
            public const string Audience = "AUDIENCE";
            public const string Bid = "BID";
            public const string Budget = "BUDGET";
            public const string Campaign = "CAMPAIGN";
            public const string Date = "DATE";
            public const string Status = "STATUS";
            public const string Targeting = "TARGETING";
        }

        public class DataSource
        {
            public const string Calypso = "CALYPSO";
            public const string Tao = "TAO";
            public const string TaoAdAccount = "TAO_AD_ACCOUNT";
            public const string TaoAdStatus = "TAO_AD_STATUS";
        }

    }
}
