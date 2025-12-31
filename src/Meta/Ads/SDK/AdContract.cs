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
    public class AdContract : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("account_mgr_fbid")]
        public string? AccountMgrFbid { get; set; }

        [JsonProperty("account_mgr_name")]
        public string? AccountMgrName { get; set; }

        [JsonProperty("adops_person_name")]
        public string? AdopsPersonName { get; set; }

        [JsonProperty("advertiser_address_fbid")]
        public string? AdvertiserAddressFbid { get; set; }

        [JsonProperty("advertiser_fbid")]
        public string? AdvertiserFbid { get; set; }

        [JsonProperty("advertiser_name")]
        public string? AdvertiserName { get; set; }

        [JsonProperty("agency_discount")]
        public double? AgencyDiscount { get; set; }

        [JsonProperty("agency_name")]
        public string? AgencyName { get; set; }

        [JsonProperty("bill_to_address_fbid")]
        public string? BillToAddressFbid { get; set; }

        [JsonProperty("bill_to_fbid")]
        public string? BillToFbid { get; set; }

        [JsonProperty("campaign_name")]
        public string? CampaignName { get; set; }

        [JsonProperty("created_by")]
        public string? CreatedBy { get; set; }

        [JsonProperty("created_date")]
        public long? CreatedDate { get; set; }

        [JsonProperty("customer_io")]
        public string? CustomerIo { get; set; }

        [JsonProperty("io_number")]
        public long? IoNumber { get; set; }

        [JsonProperty("io_terms")]
        public string? IoTerms { get; set; }

        [JsonProperty("io_type")]
        public string? IoType { get; set; }

        [JsonProperty("last_updated_by")]
        public string? LastUpdatedBy { get; set; }

        [JsonProperty("last_updated_date")]
        public long? LastUpdatedDate { get; set; }

        [JsonProperty("max_end_date")]
        public long? MaxEndDate { get; set; }

        [JsonProperty("mdc_fbid")]
        public string? MdcFbid { get; set; }

        [JsonProperty("media_plan_number")]
        public string? MediaPlanNumber { get; set; }

        [JsonProperty("min_start_date")]
        public long? MinStartDate { get; set; }

        [JsonProperty("msa_contract")]
        public string? MsaContract { get; set; }

        [JsonProperty("payment_terms")]
        public string? PaymentTerms { get; set; }

        [JsonProperty("rev_hold_flag")]
        public bool? RevHoldFlag { get; set; }

        [JsonProperty("rev_hold_released_by")]
        public long? RevHoldReleasedBy { get; set; }

        [JsonProperty("rev_hold_released_on")]
        public long? RevHoldReleasedOn { get; set; }

        [JsonProperty("salesrep_fbid")]
        public string? SalesrepFbid { get; set; }

        [JsonProperty("salesrep_name")]
        public string? SalesrepName { get; set; }

        [JsonProperty("sold_to_address_fbid")]
        public string? SoldToAddressFbid { get; set; }

        [JsonProperty("sold_to_fbid")]
        public string? SoldToFbid { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("subvertical")]
        public string? Subvertical { get; set; }

        [JsonProperty("thirdparty_billed")]
        public long? ThirdpartyBilled { get; set; }

        [JsonProperty("thirdparty_uid")]
        public string? ThirdpartyUid { get; set; }

        [JsonProperty("thirdparty_url")]
        public string? ThirdpartyUrl { get; set; }

        [JsonProperty("vat_country")]
        public string? VatCountry { get; set; }

        [JsonProperty("version")]
        public long? Version { get; set; }

        [JsonProperty("vertical")]
        public string? Vertical { get; set; }

        public AdContract()
        {
        }

    }
}
