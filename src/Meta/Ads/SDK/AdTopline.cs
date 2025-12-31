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
    public class AdTopline : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("client_approval_date")]
        public string? ClientApprovalDate { get; set; }

        [JsonProperty("created_by")]
        public string? CreatedBy { get; set; }

        [JsonProperty("created_date")]
        public string? CreatedDate { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("flight_end_date")]
        public string? FlightEndDate { get; set; }

        [JsonProperty("flight_start_date")]
        public string? FlightStartDate { get; set; }

        [JsonProperty("func_cap_amount")]
        public string? FuncCapAmount { get; set; }

        [JsonProperty("func_cap_amount_with_offset")]
        public string? FuncCapAmountWithOffset { get; set; }

        [JsonProperty("func_line_amount")]
        public string? FuncLineAmount { get; set; }

        [JsonProperty("func_line_amount_with_offset")]
        public string? FuncLineAmountWithOffset { get; set; }

        [JsonProperty("func_price")]
        public string? FuncPrice { get; set; }

        [JsonProperty("func_price_with_offset")]
        public string? FuncPriceWithOffset { get; set; }

        [JsonProperty("gender")]
        public string? Gender { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("impressions")]
        public long? Impressions { get; set; }

        [JsonProperty("io_number")]
        public long? IoNumber { get; set; }

        [JsonProperty("is_bonus_line")]
        public long? IsBonusLine { get; set; }

        [JsonProperty("keywords")]
        public string? Keywords { get; set; }

        [JsonProperty("last_updated_by")]
        public string? LastUpdatedBy { get; set; }

        [JsonProperty("last_updated_date")]
        public string? LastUpdatedDate { get; set; }

        [JsonProperty("line_number")]
        public long? LineNumber { get; set; }

        [JsonProperty("line_position")]
        public long? LinePosition { get; set; }

        [JsonProperty("line_type")]
        public string? LineType { get; set; }

        [JsonProperty("location")]
        public string? Location { get; set; }

        [JsonProperty("max_age")]
        public string? MaxAge { get; set; }

        [JsonProperty("max_budget")]
        public string? MaxBudget { get; set; }

        [JsonProperty("min_age")]
        public string? MinAge { get; set; }

        [JsonProperty("price_per_trp")]
        public string? PricePerTrp { get; set; }

        [JsonProperty("product_type")]
        public string? ProductType { get; set; }

        [JsonProperty("rev_assurance_approval_date")]
        public string? RevAssuranceApprovalDate { get; set; }

        [JsonProperty("targets")]
        public string? Targets { get; set; }

        [JsonProperty("trp_updated_time")]
        public long? TrpUpdatedTime { get; set; }

        [JsonProperty("trp_value")]
        public string? TrpValue { get; set; }

        [JsonProperty("uom")]
        public string? Uom { get; set; }

        public AdTopline()
        {
        }

        public AdTopline(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
