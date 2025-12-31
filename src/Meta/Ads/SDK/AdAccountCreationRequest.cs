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
    public class AdAccountCreationRequest : APINode
    {
        [JsonProperty("ad_accounts_currency")]
        public string? AdAccountsCurrency { get; set; }

        [JsonProperty("ad_accounts_info")]
        public List<Object>? AdAccountsInfo { get; set; }

        [JsonProperty("additional_comment")]
        public string? AdditionalComment { get; set; }

        [JsonProperty("address_in_chinese")]
        public string? AddressInChinese { get; set; }

        [JsonProperty("address_in_english")]
        public Object? AddressInEnglish { get; set; }

        [JsonProperty("address_in_local_language")]
        public string? AddressInLocalLanguage { get; set; }

        [JsonProperty("advertiser_business")]
        public Business? AdvertiserBusiness { get; set; }

        [JsonProperty("appeal_reason")]
        public Object? AppealReason { get; set; }

        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("business_registration_id")]
        public string? BusinessRegistrationId { get; set; }

        [JsonProperty("chinese_legal_entity_name")]
        public string? ChineseLegalEntityName { get; set; }

        [JsonProperty("contact")]
        public Object? Contact { get; set; }

        [JsonProperty("creator")]
        public User? Creator { get; set; }

        [JsonProperty("credit_card_id")]
        public string? CreditCardId { get; set; }

        [JsonProperty("disapproval_reasons")]
        public List<Object>? DisapprovalReasons { get; set; }

        [JsonProperty("english_legal_entity_name")]
        public string? EnglishLegalEntityName { get; set; }

        [JsonProperty("extended_credit_id")]
        public string? ExtendedCreditId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_smb")]
        public bool? IsSmb { get; set; }

        [JsonProperty("is_test")]
        public bool? IsTest { get; set; }

        [JsonProperty("legal_entity_name_in_local_language")]
        public string? LegalEntityNameInLocalLanguage { get; set; }

        [JsonProperty("oe_request_id")]
        public string? OeRequestId { get; set; }

        [JsonProperty("official_website_url")]
        public string? OfficialWebsiteUrl { get; set; }

        [JsonProperty("planning_agency_business")]
        public Business? PlanningAgencyBusiness { get; set; }

        [JsonProperty("planning_agency_business_id")]
        public string? PlanningAgencyBusinessId { get; set; }

        [JsonProperty("promotable_app_ids")]
        public List<string>? PromotableAppIds { get; set; }

        [JsonProperty("promotable_page_ids")]
        public List<string>? PromotablePageIds { get; set; }

        [JsonProperty("promotable_urls")]
        public List<string>? PromotableUrls { get; set; }

        [JsonProperty("request_change_reasons")]
        public List<Object>? RequestChangeReasons { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("subvertical")]
        public string? Subvertical { get; set; }

        [JsonProperty("subvertical_v2")]
        public string? SubverticalV2 { get; set; }

        [JsonProperty("time_created")]
        public string? TimeCreated { get; set; }

        [JsonProperty("vertical")]
        public string? Vertical { get; set; }

        [JsonProperty("vertical_v2")]
        public string? VerticalV2 { get; set; }

        public AdAccountCreationRequest()
        {
        }

        public AdAccountCreationRequest(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
