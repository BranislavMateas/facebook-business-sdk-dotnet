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
    public class CPASBusinessSetupConfig : APINode
    {
        [JsonProperty("accepted_collab_ads_tos")]
        public bool? AcceptedCollabAdsTos { get; set; }

        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("business_capabilities_status")]
        public List<Dictionary<string, string>>? BusinessCapabilitiesStatus { get; set; }

        [JsonProperty("capabilities_compliance_status")]
        public List<Dictionary<string, Object>>? CapabilitiesComplianceStatus { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        public CPASBusinessSetupConfig()
        {
        }

        public CPASBusinessSetupConfig(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public async Task<CPASBusinessSetupConfig> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "cpas_business_setup_config";
            return await ((Business)APINode.FromId(parentId, typeof(Business), this.Context)).CreateCpasBusinessSetupConfigAsync(fields, parameters);
        }

    }
}
