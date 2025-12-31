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
    public class WhatsAppBusinessAccount : APINode
    {
        [JsonProperty("account_review_status")]
        public string? AccountReviewStatus { get; set; }

        [JsonProperty("analytics")]
        public Object? Analytics { get; set; }

        [JsonProperty("auth_international_rate_eligibility")]
        public Object? AuthInternationalRateEligibility { get; set; }

        [JsonProperty("business_verification_status")]
        public BusinessVerificationStatus? BusinessVerificationStatus { get; set; }

        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("creation_time")]
        public long? CreationTime { get; set; }

        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("health_status")]
        public WhatsAppBusinessHealthStatusForMessageSend? HealthStatus { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_enabled_for_insights")]
        public bool? IsEnabledForInsights { get; set; }

        [JsonProperty("is_shared_with_partners")]
        public bool? IsSharedWithPartners { get; set; }

        [JsonProperty("linked_commerce_account")]
        public CommerceMerchantSettings? LinkedCommerceAccount { get; set; }

        [JsonProperty("marketing_messages_lite_api_status")]
        public string? MarketingMessagesLiteApiStatus { get; set; }

        [JsonProperty("marketing_messages_onboarding_status")]
        public string? MarketingMessagesOnboardingStatus { get; set; }

        [JsonProperty("message_template_namespace")]
        public string? MessageTemplateNamespace { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("on_behalf_of_business_info")]
        public Object? OnBehalfOfBusinessInfo { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("owner_business_info")]
        public Object? OwnerBusinessInfo { get; set; }

        [JsonProperty("ownership_type")]
        public string? OwnershipType { get; set; }

        [JsonProperty("primary_business_location")]
        public string? PrimaryBusinessLocation { get; set; }

        [JsonProperty("primary_funding_id")]
        public string? PrimaryFundingId { get; set; }

        [JsonProperty("purchase_order_number")]
        public string? PurchaseOrderNumber { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("timezone_id")]
        public string? TimezoneId { get; set; }

        [JsonProperty("whatsapp_business_manager_messaging_limit")]
        public WhatsappBusinessManagerMessagingLimit? WhatsappBusinessManagerMessagingLimit { get; set; }

        public WhatsAppBusinessAccount()
        {
        }

        public WhatsAppBusinessAccount(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class BusinessVerificationStatus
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

        public class Tasks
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
            public const string Interactive = "INTERACTIVE";
            public const string Text = "TEXT";
        }

        public class Category
        {
            public const string Authentication = "AUTHENTICATION";
            public const string Marketing = "MARKETING";
            public const string Utility = "UTILITY";
        }

        public class DisplayFormat
        {
            public const string OrderDetails = "ORDER_DETAILS";
        }

        public class ParameterFormat
        {
            public const string Named = "NAMED";
            public const string Positional = "POSITIONAL";
        }

        public class SendType
        {
            public const string Campaign = "CAMPAIGN";
            public const string Direct = "DIRECT";
        }

        public class SubCategory
        {
            public const string OrderDetails = "ORDER_DETAILS";
            public const string OrderStatus = "ORDER_STATUS";
            public const string RichOrderStatus = "RICH_ORDER_STATUS";
        }

        public class ProviderName
        {
            public const string Billdesk = "BILLDESK";
            public const string Payu = "PAYU";
            public const string Razorpay = "RAZORPAY";
            public const string UpiVpa = "UPI_VPA";
            public const string Zaakpay = "ZAAKPAY";
        }

        public class Dimensions
        {
            public const string Country = "COUNTRY";
            public const string Direction = "DIRECTION";
            public const string Phone = "PHONE";
            public const string Tier = "TIER";
            public const string Unknown = "UNKNOWN";
        }

        public class Directions
        {
            public const string BusinessInitiated = "BUSINESS_INITIATED";
            public const string Unknown = "UNKNOWN";
            public const string UserInitiated = "USER_INITIATED";
        }

        public class Granularity
        {
            public const string Daily = "DAILY";
            public const string HalfHour = "HALF_HOUR";
            public const string Monthly = "MONTHLY";
        }

        public class MetricTypes
        {
            public const string AverageDuration = "AVERAGE_DURATION";
            public const string Cost = "COST";
            public const string Count = "COUNT";
            public const string Unknown = "UNKNOWN";
        }

        public class ConversationCategories
        {
            public const string Authentication = "AUTHENTICATION";
            public const string AuthenticationInternational = "AUTHENTICATION_INTERNATIONAL";
            public const string Marketing = "MARKETING";
            public const string MarketingLite = "MARKETING_LITE";
            public const string Service = "SERVICE";
            public const string Utility = "UTILITY";
        }

        public class ConversationDirections
        {
            public const string BusinessInitiated = "BUSINESS_INITIATED";
            public const string Unknown = "UNKNOWN";
            public const string UserInitiated = "USER_INITIATED";
        }

        public class ConversationTypes
        {
            public const string FreeEntryPoint = "FREE_ENTRY_POINT";
            public const string FreeTier = "FREE_TIER";
            public const string Regular = "REGULAR";
            public const string Unknown = "UNKNOWN";
        }

        public class Categories
        {
            public const string AppointmentBooking = "APPOINTMENT_BOOKING";
            public const string ContactUs = "CONTACT_US";
            public const string CustomerSupport = "CUSTOMER_SUPPORT";
            public const string LeadGeneration = "LEAD_GENERATION";
            public const string Other = "OTHER";
            public const string Shopping = "SHOPPING";
            public const string SignIn = "SIGN_IN";
            public const string SignUp = "SIGN_UP";
            public const string Survey = "SURVEY";
        }

        public class ButtonTypes
        {
            public const string Otp = "OTP";
        }

        public class QualityScore
        {
            public const string Green = "GREEN";
            public const string Red = "RED";
            public const string Unknown = "UNKNOWN";
            public const string Yellow = "YELLOW";
        }

        public class Source
        {
            public const string AutoGenerated = "AUTO_GENERATED";
            public const string Manual = "MANUAL";
        }

        public class Status
        {
            public const string Approved = "APPROVED";
            public const string Archived = "ARCHIVED";
            public const string Deleted = "DELETED";
            public const string Disabled = "DISABLED";
            public const string InAppeal = "IN_APPEAL";
            public const string LimitExceeded = "LIMIT_EXCEEDED";
            public const string Paused = "PAUSED";
            public const string Pending = "PENDING";
            public const string PendingDeletion = "PENDING_DELETION";
            public const string Rejected = "REJECTED";
        }

        public class PricingCategories
        {
            public const string Authentication = "AUTHENTICATION";
            public const string AuthenticationInternational = "AUTHENTICATION_INTERNATIONAL";
            public const string GroupMarketing = "GROUP_MARKETING";
            public const string GroupMarketingLite = "GROUP_MARKETING_LITE";
            public const string GroupService = "GROUP_SERVICE";
            public const string GroupUtility = "GROUP_UTILITY";
            public const string Marketing = "MARKETING";
            public const string MarketingLite = "MARKETING_LITE";
            public const string MarketingLiteDynamic = "MARKETING_LITE_DYNAMIC";
            public const string Service = "SERVICE";
            public const string Utility = "UTILITY";
        }

        public class PricingTypes
        {
            public const string FreeCustomerService = "FREE_CUSTOMER_SERVICE";
            public const string FreeEntryPoint = "FREE_ENTRY_POINT";
            public const string FreeGroupCustomerService = "FREE_GROUP_CUSTOMER_SERVICE";
            public const string Regular = "REGULAR";
        }

        public class ProductType
        {
            public const string CloudApi = "CLOUD_API";
            public const string MarketingMessagesLiteApi = "MARKETING_MESSAGES_LITE_API";
        }

    }
}
