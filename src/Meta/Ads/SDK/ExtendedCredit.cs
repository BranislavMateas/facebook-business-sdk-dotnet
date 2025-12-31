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
    public class ExtendedCredit : APINode
    {
        [JsonProperty("allocated_amount")]
        public CurrencyAmount? AllocatedAmount { get; set; }

        [JsonProperty("balance")]
        public CurrencyAmount? Balance { get; set; }

        [JsonProperty("credit_available")]
        public CurrencyAmount? CreditAvailable { get; set; }

        [JsonProperty("credit_type")]
        public string? CreditType { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_access_revoked")]
        public bool? IsAccessRevoked { get; set; }

        [JsonProperty("is_automated_experience")]
        public bool? IsAutomatedExperience { get; set; }

        [JsonProperty("legal_entity_name")]
        public string? LegalEntityName { get; set; }

        [JsonProperty("liable_address")]
        public CRMAddress? LiableAddress { get; set; }

        [JsonProperty("liable_biz_name")]
        public string? LiableBizName { get; set; }

        [JsonProperty("max_balance")]
        public CurrencyAmount? MaxBalance { get; set; }

        [JsonProperty("online_max_balance")]
        public CurrencyAmount? OnlineMaxBalance { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("owner_business_name")]
        public string? OwnerBusinessName { get; set; }

        [JsonProperty("partition_from")]
        public string? PartitionFrom { get; set; }

        [JsonProperty("receiving_credit_allocation_config")]
        public ExtendedCreditAllocationConfig? ReceivingCreditAllocationConfig { get; set; }

        [JsonProperty("send_bill_to_address")]
        public CRMAddress? SendBillToAddress { get; set; }

        [JsonProperty("send_bill_to_biz_name")]
        public string? SendBillToBizName { get; set; }

        [JsonProperty("sold_to_address")]
        public CRMAddress? SoldToAddress { get; set; }

        public ExtendedCredit()
        {
        }

        public ExtendedCredit(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
