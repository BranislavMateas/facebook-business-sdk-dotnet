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
    public class ProductGroup : APINode
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("product_catalog")]
        public ProductCatalog? ProductCatalog { get; set; }

        [JsonProperty("retailer_id")]
        public string? RetailerId { get; set; }

        [JsonProperty("variants")]
        public List<ProductVariant>? Variants { get; set; }

        public ProductGroup()
        {
        }

        public ProductGroup(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class DeletionMethod
        {
            public const string DeleteItems = "DELETE_ITEMS";
            public const string OnlyIfEmpty = "ONLY_IF_EMPTY";
        }

        public async Task<ProductGroup> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "product_groups";
            return await ((ProductCatalog)APINode.FromId(parentId, typeof(ProductCatalog), this.Context)).CreateProductGroupAsync(fields, parameters);
        }

        public async Task<ProductGroup> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<ProductGroup> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<ProductGroup>();
        }

    }
}
