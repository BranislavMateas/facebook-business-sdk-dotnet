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
    public class ProductCatalogCategory : APINode
    {
        [JsonProperty("criteria_value")]
        public string? CriteriaValue { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("destination_uri")]
        public string? DestinationUri { get; set; }

        [JsonProperty("image_url")]
        public string? ImageUrl { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("num_items")]
        public long? NumItems { get; set; }

        [JsonProperty("tokens")]
        public List<Dictionary<string, string>>? Tokens { get; set; }

        public ProductCatalogCategory()
        {
        }

        public class CategorizationCriteria
        {
            public const string Brand = "BRAND";
            public const string Category = "CATEGORY";
            public const string ProductType = "PRODUCT_TYPE";
        }

        public async Task<ProductCatalogCategory> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "categories";
            return await ((ProductCatalog)APINode.FromId(parentId, typeof(ProductCatalog), this.Context)).CreateCategoryAsync(fields, parameters);
        }

    }
}
