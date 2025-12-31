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
    public class CPASLsbImageBank : APINode
    {
        [JsonProperty("ad_group_id")]
        public string? AdGroupId { get; set; }

        [JsonProperty("catalog_segment_proxy_id")]
        public string? CatalogSegmentProxyId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        public CPASLsbImageBank()
        {
        }

        public CPASLsbImageBank(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public async Task<CPASLsbImageBank> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "cpas_lsb_image_bank";
            return await ((ProductCatalog)APINode.FromId(parentId, typeof(ProductCatalog), this.Context)).CreateCpasLsbImageBankAsync(fields, parameters);
        }

    }
}
