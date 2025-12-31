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
    public class ExtendedCreditAllocationConfig : APINode
    {
        [JsonProperty("currency_amount")]
        public CurrencyAmount? CurrencyAmount { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("liability_type")]
        public string? LiabilityType { get; set; }

        [JsonProperty("owning_business")]
        public Business? OwningBusiness { get; set; }

        [JsonProperty("owning_credential")]
        public ExtendedCredit? OwningCredential { get; set; }

        [JsonProperty("partition_type")]
        public string? PartitionType { get; set; }

        [JsonProperty("receiving_business")]
        public Business? ReceivingBusiness { get; set; }

        [JsonProperty("receiving_credential")]
        public ExtendedCredit? ReceivingCredential { get; set; }

        [JsonProperty("request_status")]
        public string? RequestStatus { get; set; }

        [JsonProperty("send_bill_to")]
        public string? SendBillTo { get; set; }

        public ExtendedCreditAllocationConfig()
        {
        }

        public ExtendedCreditAllocationConfig(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class LiabilityType
        {
            public const string Msa = "MSA";
            public const string Normal = "Normal";
            public const string Sequential = "Sequential";
        }

        public class PartitionType
        {
            public const string Auth = "AUTH";
            public const string Fixed = "FIXED";
            public const string FixedWithoutPartition = "FIXED_WITHOUT_PARTITION";
        }

        public class SendBillTo
        {
            public const string Advertiser = "Advertiser";
            public const string Agency = "Agency";
        }

    }
}
