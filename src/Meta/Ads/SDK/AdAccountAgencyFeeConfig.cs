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
    public class AdAccountAgencyFeeConfig : APINode
    {
        [JsonProperty("can_add_agency_fee_to_invoice")]
        public bool? CanAddAgencyFeeToInvoice { get; set; }

        [JsonProperty("default_agency_fee_pct")]
        public double? DefaultAgencyFeePct { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_agency_fee_disabled")]
        public bool? IsAgencyFeeDisabled { get; set; }

        [JsonProperty("status")]
        public Status? Status { get; set; }

        public AdAccountAgencyFeeConfig()
        {
        }

        public AdAccountAgencyFeeConfig(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Status
        {
            public const string Active = "ACTIVE";
            public const string Archived = "ARCHIVED";
            public const string Draft = "DRAFT";
            public const string Unknown = "UNKNOWN";
        }

    }
}
