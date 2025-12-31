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
    public class AudienceSharingRecipientAccounts : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("account_name")]
        public string? AccountName { get; set; }

        [JsonProperty("account_type")]
        public string? AccountType { get; set; }

        [JsonProperty("business_id")]
        public string? BusinessId { get; set; }

        [JsonProperty("business_name")]
        public string? BusinessName { get; set; }

        [JsonProperty("can_ad_account_use_lookalike_container")]
        public bool? CanAdAccountUseLookalikeContainer { get; set; }

        [JsonProperty("sharing_agreement_status")]
        public long? SharingAgreementStatus { get; set; }

        public AudienceSharingRecipientAccounts()
        {
        }

    }
}
