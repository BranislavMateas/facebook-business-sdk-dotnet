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
    public class RegionalRegulationIdentities : APINode
    {
        [JsonProperty("australia_finserv_beneficiary")]
        public string? AustraliaFinservBeneficiary { get; set; }

        [JsonProperty("australia_finserv_payer")]
        public string? AustraliaFinservPayer { get; set; }

        [JsonProperty("india_finserv_beneficiary")]
        public string? IndiaFinservBeneficiary { get; set; }

        [JsonProperty("india_finserv_payer")]
        public string? IndiaFinservPayer { get; set; }

        [JsonProperty("singapore_universal_beneficiary")]
        public string? SingaporeUniversalBeneficiary { get; set; }

        [JsonProperty("singapore_universal_payer")]
        public string? SingaporeUniversalPayer { get; set; }

        [JsonProperty("taiwan_finserv_beneficiary")]
        public string? TaiwanFinservBeneficiary { get; set; }

        [JsonProperty("taiwan_finserv_payer")]
        public string? TaiwanFinservPayer { get; set; }

        [JsonProperty("taiwan_universal_beneficiary")]
        public string? TaiwanUniversalBeneficiary { get; set; }

        [JsonProperty("taiwan_universal_payer")]
        public string? TaiwanUniversalPayer { get; set; }

        [JsonProperty("universal_beneficiary")]
        public string? UniversalBeneficiary { get; set; }

        [JsonProperty("universal_payer")]
        public string? UniversalPayer { get; set; }

        public RegionalRegulationIdentities()
        {
        }

    }
}
