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
    public class AdsValueAdjustmentRuleCollection : APINode
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_default_setting")]
        public bool? IsDefaultSetting { get; set; }

        [JsonProperty("last_attach_time")]
        public string? LastAttachTime { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("product_type")]
        public string? ProductType { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        public AdsValueAdjustmentRuleCollection()
        {
        }

        public AdsValueAdjustmentRuleCollection(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class ProductType
        {
            public const string Audience = "AUDIENCE";
            public const string LeadgenAds = "LEADGEN_ADS";
            public const string OmniChannel = "OMNI_CHANNEL";
        }

        public class Status
        {
            public const string Active = "ACTIVE";
            public const string Deleted = "DELETED";
        }

        public async Task<AdsValueAdjustmentRuleCollection> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "value_rule_set";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateValueRuleSetAsync(fields, parameters);
        }

    }
}
