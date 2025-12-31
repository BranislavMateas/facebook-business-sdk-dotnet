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
    public class ProductSet : APINode
    {
        [JsonProperty("auto_creation_url")]
        public string? AutoCreationUrl { get; set; }

        [JsonProperty("filter")]
        public string? Filter { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("latest_metadata")]
        public ProductSetMetadata? LatestMetadata { get; set; }

        [JsonProperty("live_metadata")]
        public ProductSetMetadata? LiveMetadata { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("ordering_info")]
        public List<long>? OrderingInfo { get; set; }

        [JsonProperty("product_catalog")]
        public ProductCatalog? ProductCatalog { get; set; }

        [JsonProperty("product_count")]
        public long? ProductCount { get; set; }

        [JsonProperty("retailer_id")]
        public string? RetailerId { get; set; }

        public ProductSet()
        {
        }

        public ProductSet(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public async Task<ProductSet> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "product_sets";
            return await ((ProductCatalog)APINode.FromId(parentId, typeof(ProductCatalog), this.Context)).CreateProductSetAsync(fields, parameters);
        }

        public async Task<ProductSet> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<ProductSet> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<ProductSet>();
        }

    }
}
