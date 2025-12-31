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
    public class LeadGenDirectCRMIntegrationConfig : APINode
    {
        [JsonProperty("auth_id")]
        public string? AuthId { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("lead_gen_data")]
        public LeadgenForm? LeadGenData { get; set; }

        [JsonProperty("matched_fields")]
        public List<Dictionary<string, string>>? MatchedFields { get; set; }

        [JsonProperty("matched_fields_labels")]
        public List<Dictionary<string, string>>? MatchedFieldsLabels { get; set; }

        [JsonProperty("resources")]
        public List<Dictionary<string, string>>? Resources { get; set; }

        [JsonProperty("third_party_app_id")]
        public string? ThirdPartyAppId { get; set; }

        public LeadGenDirectCRMIntegrationConfig()
        {
        }

        public LeadGenDirectCRMIntegrationConfig(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
