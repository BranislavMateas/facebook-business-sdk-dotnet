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
    public class CPASMerchantConfig : APINode
    {
        [JsonProperty("accepted_tos")]
        public bool? AcceptedTos { get; set; }

        [JsonProperty("beta_features")]
        public List<string>? BetaFeatures { get; set; }

        [JsonProperty("business_outcomes_status")]
        public List<Dictionary<string, string>>? BusinessOutcomesStatus { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_test_merchant")]
        public bool? IsTestMerchant { get; set; }

        [JsonProperty("outcomes_compliance_status")]
        public List<Dictionary<string, Object>>? OutcomesComplianceStatus { get; set; }

        [JsonProperty("qualified_to_onboard")]
        public bool? QualifiedToOnboard { get; set; }

        public CPASMerchantConfig()
        {
        }

        public CPASMerchantConfig(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
