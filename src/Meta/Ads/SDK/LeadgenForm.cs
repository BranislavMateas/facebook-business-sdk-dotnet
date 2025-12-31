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
    public class LeadgenForm : APINode
    {
        [JsonProperty("allow_organic_lead")]
        public bool? AllowOrganicLead { get; set; }

        [JsonProperty("block_display_for_non_targeted_viewer")]
        public bool? BlockDisplayForNonTargetedViewer { get; set; }

        [JsonProperty("context_card")]
        public LeadGenContextCard? ContextCard { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("creator")]
        public User? Creator { get; set; }

        [JsonProperty("expired_leads_count")]
        public long? ExpiredLeadsCount { get; set; }

        [JsonProperty("follow_up_action_text")]
        public string? FollowUpActionText { get; set; }

        [JsonProperty("follow_up_action_url")]
        public string? FollowUpActionUrl { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_optimized_for_quality")]
        public bool? IsOptimizedForQuality { get; set; }

        [JsonProperty("leads_count")]
        public long? LeadsCount { get; set; }

        [JsonProperty("legal_content")]
        public LeadGenLegalContent? LegalContent { get; set; }

        [JsonProperty("locale")]
        public string? Locale { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("organic_leads_count")]
        public long? OrganicLeadsCount { get; set; }

        [JsonProperty("page")]
        public Page? Page { get; set; }

        [JsonProperty("page_id")]
        public string? PageId { get; set; }

        [JsonProperty("privacy_policy_url")]
        public string? PrivacyPolicyUrl { get; set; }

        [JsonProperty("question_page_custom_headline")]
        public string? QuestionPageCustomHeadline { get; set; }

        [JsonProperty("questions")]
        public List<LeadGenQuestion>? Questions { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("thank_you_page")]
        public LeadGenThankYouPage? ThankYouPage { get; set; }

        [JsonProperty("tracking_parameters")]
        public Dictionary<string, object>? TrackingParameters { get; set; }

        public LeadgenForm()
        {
        }

        public LeadgenForm(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Status
        {
            public const string Active = "ACTIVE";
            public const string Archived = "ARCHIVED";
            public const string Deleted = "DELETED";
            public const string Draft = "DRAFT";
        }

        public class Locale
        {
            public const string ArAr = "AR_AR";
            public const string CsCz = "CS_CZ";
            public const string DaDk = "DA_DK";
            public const string DeDe = "DE_DE";
            public const string ElGr = "EL_GR";
            public const string EnGb = "EN_GB";
            public const string EnUs = "EN_US";
            public const string EsEs = "ES_ES";
            public const string EsLa = "ES_LA";
            public const string FiFi = "FI_FI";
            public const string FrFr = "FR_FR";
            public const string HeIl = "HE_IL";
            public const string HiIn = "HI_IN";
            public const string HuHu = "HU_HU";
            public const string IdId = "ID_ID";
            public const string ItIt = "IT_IT";
            public const string JaJp = "JA_JP";
            public const string KoKr = "KO_KR";
            public const string NbNo = "NB_NO";
            public const string NlNl = "NL_NL";
            public const string PlPl = "PL_PL";
            public const string PtBr = "PT_BR";
            public const string PtPt = "PT_PT";
            public const string RoRo = "RO_RO";
            public const string RuRu = "RU_RU";
            public const string SvSe = "SV_SE";
            public const string ThTh = "TH_TH";
            public const string TrTr = "TR_TR";
            public const string ViVn = "VI_VN";
            public const string ZhCn = "ZH_CN";
            public const string ZhHk = "ZH_HK";
            public const string ZhTw = "ZH_TW";
        }

        public async Task<LeadgenForm> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<LeadgenForm> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<LeadgenForm>();
        }

    }
}
