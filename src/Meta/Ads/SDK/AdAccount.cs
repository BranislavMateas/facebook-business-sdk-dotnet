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
    public class AdAccount : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("account_status")]
        public long? AccountStatus { get; set; }

        [JsonProperty("ad_account_promotable_objects")]
        public AdAccountPromotableObjects? AdAccountPromotableObjects { get; set; }

        [JsonProperty("age")]
        public double? Age { get; set; }

        [JsonProperty("agency_client_declaration")]
        public AgencyClientDeclaration? AgencyClientDeclaration { get; set; }

        [JsonProperty("all_capabilities")]
        public List<string>? AllCapabilities { get; set; }

        [JsonProperty("amount_spent")]
        public string? AmountSpent { get; set; }

        [JsonProperty("attribution_spec")]
        public List<AttributionSpec>? AttributionSpec { get; set; }

        [JsonProperty("balance")]
        public string? Balance { get; set; }

        [JsonProperty("brand_safety_content_filter_levels")]
        public List<string>? BrandSafetyContentFilterLevels { get; set; }

        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("business_city")]
        public string? BusinessCity { get; set; }

        [JsonProperty("business_country_code")]
        public string? BusinessCountryCode { get; set; }

        [JsonProperty("business_name")]
        public string? BusinessName { get; set; }

        [JsonProperty("business_state")]
        public string? BusinessState { get; set; }

        [JsonProperty("business_street")]
        public string? BusinessStreet { get; set; }

        [JsonProperty("business_street2")]
        public string? BusinessStreet2 { get; set; }

        [JsonProperty("business_zip")]
        public string? BusinessZip { get; set; }

        [JsonProperty("can_create_brand_lift_study")]
        public bool? CanCreateBrandLiftStudy { get; set; }

        [JsonProperty("capabilities")]
        public List<string>? Capabilities { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("custom_audience_info")]
        public CustomAudienceGroup? CustomAudienceInfo { get; set; }

        [JsonProperty("default_dsa_beneficiary")]
        public string? DefaultDsaBeneficiary { get; set; }

        [JsonProperty("default_dsa_payor")]
        public string? DefaultDsaPayor { get; set; }

        [JsonProperty("disable_reason")]
        public long? DisableReason { get; set; }

        [JsonProperty("end_advertiser")]
        public string? EndAdvertiser { get; set; }

        [JsonProperty("end_advertiser_name")]
        public string? EndAdvertiserName { get; set; }

        [JsonProperty("existing_customers")]
        public List<string>? ExistingCustomers { get; set; }

        [JsonProperty("expired_funding_source_details")]
        public FundingSourceDetails? ExpiredFundingSourceDetails { get; set; }

        [JsonProperty("extended_credit_invoice_group")]
        public ExtendedCreditInvoiceGroup? ExtendedCreditInvoiceGroup { get; set; }

        [JsonProperty("failed_delivery_checks")]
        public List<DeliveryCheck>? FailedDeliveryChecks { get; set; }

        [JsonProperty("fb_entity")]
        public long? FbEntity { get; set; }

        [JsonProperty("funding_source")]
        public string? FundingSource { get; set; }

        [JsonProperty("funding_source_details")]
        public FundingSourceDetails? FundingSourceDetails { get; set; }

        [JsonProperty("has_migrated_permissions")]
        public bool? HasMigratedPermissions { get; set; }

        [JsonProperty("has_page_authorized_adaccount")]
        public bool? HasPageAuthorizedAdaccount { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("io_number")]
        public string? IoNumber { get; set; }

        [JsonProperty("is_attribution_spec_system_default")]
        public bool? IsAttributionSpecSystemDefault { get; set; }

        [JsonProperty("is_ba_skip_delayed_eligible")]
        public bool? IsBaSkipDelayedEligible { get; set; }

        [JsonProperty("is_direct_deals_enabled")]
        public bool? IsDirectDealsEnabled { get; set; }

        [JsonProperty("is_in_3ds_authorization_enabled_market")]
        public bool? IsIn3dsAuthorizationEnabledMarket { get; set; }

        [JsonProperty("is_notifications_enabled")]
        public bool? IsNotificationsEnabled { get; set; }

        [JsonProperty("is_personal")]
        public long? IsPersonal { get; set; }

        [JsonProperty("is_prepay_account")]
        public bool? IsPrepayAccount { get; set; }

        [JsonProperty("is_tax_id_required")]
        public bool? IsTaxIdRequired { get; set; }

        [JsonProperty("liable_address")]
        public CRMAddress? LiableAddress { get; set; }

        [JsonProperty("line_numbers")]
        public List<long>? LineNumbers { get; set; }

        [JsonProperty("media_agency")]
        public string? MediaAgency { get; set; }

        [JsonProperty("min_campaign_group_spend_cap")]
        public string? MinCampaignGroupSpendCap { get; set; }

        [JsonProperty("min_daily_budget")]
        public long? MinDailyBudget { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("offsite_pixels_tos_accepted")]
        public bool? OffsitePixelsTosAccepted { get; set; }

        [JsonProperty("opportunity_score")]
        public double? OpportunityScore { get; set; }

        [JsonProperty("owner")]
        public string? Owner { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("partner")]
        public string? Partner { get; set; }

        [JsonProperty("rf_spec")]
        public ReachFrequencySpec? RfSpec { get; set; }

        [JsonProperty("send_bill_to_address")]
        public CRMAddress? SendBillToAddress { get; set; }

        [JsonProperty("show_checkout_experience")]
        public bool? ShowCheckoutExperience { get; set; }

        [JsonProperty("sold_to_address")]
        public CRMAddress? SoldToAddress { get; set; }

        [JsonProperty("spend_cap")]
        public string? SpendCap { get; set; }

        [JsonProperty("tax_id")]
        public string? TaxId { get; set; }

        [JsonProperty("tax_id_status")]
        public long? TaxIdStatus { get; set; }

        [JsonProperty("tax_id_type")]
        public string? TaxIdType { get; set; }

        [JsonProperty("timezone_id")]
        public long? TimezoneId { get; set; }

        [JsonProperty("timezone_name")]
        public string? TimezoneName { get; set; }

        [JsonProperty("timezone_offset_hours_utc")]
        public double? TimezoneOffsetHoursUtc { get; set; }

        [JsonProperty("tos_accepted")]
        public Dictionary<string, long>? TosAccepted { get; set; }

        [JsonProperty("user_access_expire_time")]
        public string? UserAccessExpireTime { get; set; }

        [JsonProperty("user_tasks")]
        public List<string>? UserTasks { get; set; }

        [JsonProperty("user_tos_accepted")]
        public Dictionary<string, long>? UserTosAccepted { get; set; }

        [JsonProperty("viewable_business")]
        public Business? ViewableBusiness { get; set; }

        public AdAccount()
        {
        }

        public AdAccount(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Currency
        {
            public const string Aed = "AED";
            public const string Ars = "ARS";
            public const string Aud = "AUD";
            public const string Bdt = "BDT";
            public const string Bob = "BOB";
            public const string Brl = "BRL";
            public const string Cad = "CAD";
            public const string Chf = "CHF";
            public const string Clp = "CLP";
            public const string Cny = "CNY";
            public const string Cop = "COP";
            public const string Crc = "CRC";
            public const string Czk = "CZK";
            public const string Dkk = "DKK";
            public const string Dzd = "DZD";
            public const string Egp = "EGP";
            public const string Eur = "EUR";
            public const string Gbp = "GBP";
            public const string Gtq = "GTQ";
            public const string Hkd = "HKD";
            public const string Hnl = "HNL";
            public const string Huf = "HUF";
            public const string Idr = "IDR";
            public const string Ils = "ILS";
            public const string Inr = "INR";
            public const string Isk = "ISK";
            public const string Jpy = "JPY";
            public const string Kes = "KES";
            public const string Krw = "KRW";
            public const string Lkr = "LKR";
            public const string Mop = "MOP";
            public const string Mxn = "MXN";
            public const string Myr = "MYR";
            public const string Ngn = "NGN";
            public const string Nio = "NIO";
            public const string Nok = "NOK";
            public const string Nzd = "NZD";
            public const string Pen = "PEN";
            public const string Php = "PHP";
            public const string Pkr = "PKR";
            public const string Pln = "PLN";
            public const string Pyg = "PYG";
            public const string Qar = "QAR";
            public const string Ron = "RON";
            public const string Sar = "SAR";
            public const string Sek = "SEK";
            public const string Sgd = "SGD";
            public const string Thb = "THB";
            public const string Try = "TRY";
            public const string Twd = "TWD";
            public const string Uah = "UAH";
            public const string Usd = "USD";
            public const string Uyu = "UYU";
            public const string Vnd = "VND";
            public const string Zar = "ZAR";
        }

        public class PermittedTasks
        {
            public const string AaAnalyze = "AA_ANALYZE";
            public const string Advertise = "ADVERTISE";
            public const string Analyze = "ANALYZE";
            public const string Draft = "DRAFT";
            public const string Manage = "MANAGE";
        }

        public class Tasks
        {
            public const string AaAnalyze = "AA_ANALYZE";
            public const string Advertise = "ADVERTISE";
            public const string Analyze = "ANALYZE";
            public const string Draft = "DRAFT";
            public const string Manage = "MANAGE";
        }

        public class BrandSafetyContentFilterLevels
        {
            public const string AnRelaxed = "AN_RELAXED";
            public const string AnStandard = "AN_STANDARD";
            public const string AnStrict = "AN_STRICT";
            public const string FacebookRelaxed = "FACEBOOK_RELAXED";
            public const string FacebookStandard = "FACEBOOK_STANDARD";
            public const string FacebookStrict = "FACEBOOK_STRICT";
            public const string FeedDnm = "FEED_DNM";
            public const string FeedRelaxed = "FEED_RELAXED";
            public const string FeedStandard = "FEED_STANDARD";
            public const string FeedStrict = "FEED_STRICT";
            public const string Uninitialized = "UNINITIALIZED";
            public const string Unknown = "UNKNOWN";
        }

        public class ClaimObjective
        {
            public const string AutomotiveModel = "AUTOMOTIVE_MODEL";
            public const string CollaborativeAds = "COLLABORATIVE_ADS";
            public const string HomeListing = "HOME_LISTING";
            public const string MediaTitle = "MEDIA_TITLE";
            public const string Product = "PRODUCT";
            public const string Travel = "TRAVEL";
            public const string Vehicle = "VEHICLE";
            public const string VehicleOffer = "VEHICLE_OFFER";
        }

        public class ContentType
        {
            public const string AutomotiveModel = "AUTOMOTIVE_MODEL";
            public const string Destination = "DESTINATION";
            public const string Flight = "FLIGHT";
            public const string Generic = "GENERIC";
            public const string HomeListing = "HOME_LISTING";
            public const string Hotel = "HOTEL";
            public const string LocalServiceBusiness = "LOCAL_SERVICE_BUSINESS";
            public const string MediaTitle = "MEDIA_TITLE";
            public const string OfflineProduct = "OFFLINE_PRODUCT";
            public const string Product = "PRODUCT";
            public const string Vehicle = "VEHICLE";
            public const string VehicleOffer = "VEHICLE_OFFER";
        }

        public class Subtype
        {
            public const string App = "APP";
            public const string BagOfAccounts = "BAG_OF_ACCOUNTS";
            public const string Bidding = "BIDDING";
            public const string Claim = "CLAIM";
            public const string Custom = "CUSTOM";
            public const string Engagement = "ENGAGEMENT";
            public const string Exclusion = "EXCLUSION";
            public const string Fox = "FOX";
            public const string Lookalike = "LOOKALIKE";
            public const string Managed = "MANAGED";
            public const string Measurement = "MEASUREMENT";
            public const string MessengerSubscriberList = "MESSENGER_SUBSCRIBER_LIST";
            public const string OfflineConversion = "OFFLINE_CONVERSION";
            public const string Partner = "PARTNER";
            public const string Primary = "PRIMARY";
            public const string RegulatedCategoriesAudience = "REGULATED_CATEGORIES_AUDIENCE";
            public const string StudyRuleAudience = "STUDY_RULE_AUDIENCE";
            public const string Video = "VIDEO";
            public const string Website = "WEBSITE";
        }

        public class ActionSource
        {
            public const string PhysicalStore = "PHYSICAL_STORE";
            public const string Website = "WEBSITE";
        }

        public class DeleteStrategy
        {
            public const string DeleteAny = "DELETE_ANY";
            public const string DeleteArchivedBefore = "DELETE_ARCHIVED_BEFORE";
            public const string DeleteOldest = "DELETE_OLDEST";
        }

        public async Task<AdAccount> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<AdAccount> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<AdAccount>();
        }

    }
}
