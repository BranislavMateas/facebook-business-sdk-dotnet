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
    public class ChinaBusinessOnboardingVettingRequest : APINode
    {
        [JsonProperty("ad_account_creation_request_status")]
        public string? AdAccountCreationRequestStatus { get; set; }

        [JsonProperty("ad_account_limit")]
        public long? AdAccountLimit { get; set; }

        [JsonProperty("ad_account_number")]
        public string? AdAccountNumber { get; set; }

        [JsonProperty("ad_accounts_info")]
        public List<Object>? AdAccountsInfo { get; set; }

        [JsonProperty("advertiser_business_id")]
        public string? AdvertiserBusinessId { get; set; }

        [JsonProperty("advertiser_business_name")]
        public string? AdvertiserBusinessName { get; set; }

        [JsonProperty("business_manager_id")]
        public string? BusinessManagerId { get; set; }

        [JsonProperty("business_registration")]
        public string? BusinessRegistration { get; set; }

        [JsonProperty("business_registration_id")]
        public string? BusinessRegistrationId { get; set; }

        [JsonProperty("business_verification_status")]
        public string? BusinessVerificationStatus { get; set; }

        [JsonProperty("chinese_address")]
        public string? ChineseAddress { get; set; }

        [JsonProperty("chinese_legal_entity_name")]
        public string? ChineseLegalEntityName { get; set; }

        [JsonProperty("city")]
        public string? City { get; set; }

        [JsonProperty("contact")]
        public string? Contact { get; set; }

        [JsonProperty("coupon_code")]
        public string? CouponCode { get; set; }

        [JsonProperty("disapprove_reason")]
        public string? DisapproveReason { get; set; }

        [JsonProperty("english_business_name")]
        public string? EnglishBusinessName { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("official_website_url")]
        public string? OfficialWebsiteUrl { get; set; }

        [JsonProperty("org_ad_account_count")]
        public long? OrgAdAccountCount { get; set; }

        [JsonProperty("payment_type")]
        public string? PaymentType { get; set; }

        [JsonProperty("planning_agency_id")]
        public string? PlanningAgencyId { get; set; }

        [JsonProperty("planning_agency_name")]
        public string? PlanningAgencyName { get; set; }

        [JsonProperty("promotable_app_ids")]
        public List<string>? PromotableAppIds { get; set; }

        [JsonProperty("promotable_page_ids")]
        public List<string>? PromotablePageIds { get; set; }

        [JsonProperty("promotable_pages")]
        public List<Object>? PromotablePages { get; set; }

        [JsonProperty("promotable_urls")]
        public List<string>? PromotableUrls { get; set; }

        [JsonProperty("request_changes_reason")]
        public string? RequestChangesReason { get; set; }

        [JsonProperty("reviewed_user")]
        public string? ReviewedUser { get; set; }

        [JsonProperty("spend_limit")]
        public long? SpendLimit { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("subvertical")]
        public string? Subvertical { get; set; }

        [JsonProperty("subvertical_v2")]
        public string? SubverticalV2 { get; set; }

        [JsonProperty("supporting_document")]
        public string? SupportingDocument { get; set; }

        [JsonProperty("time_changes_requested")]
        public string? TimeChangesRequested { get; set; }

        [JsonProperty("time_created")]
        public string? TimeCreated { get; set; }

        [JsonProperty("time_updated")]
        public string? TimeUpdated { get; set; }

        [JsonProperty("time_zone")]
        public string? TimeZone { get; set; }

        [JsonProperty("used_reseller_link")]
        public bool? UsedResellerLink { get; set; }

        [JsonProperty("user_id")]
        public string? UserId { get; set; }

        [JsonProperty("user_name")]
        public string? UserName { get; set; }

        [JsonProperty("vertical")]
        public string? Vertical { get; set; }

        [JsonProperty("vertical_v2")]
        public string? VerticalV2 { get; set; }

        [JsonProperty("viewed_by_reseller")]
        public bool? ViewedByReseller { get; set; }

        [JsonProperty("zip_code")]
        public string? ZipCode { get; set; }

        public ChinaBusinessOnboardingVettingRequest()
        {
        }

        public ChinaBusinessOnboardingVettingRequest(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
