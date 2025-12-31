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
    public class BroadTargetingCategories : APINode
    {
        [JsonProperty("category_description")]
        public string? CategoryDescription { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("parent_category")]
        public string? ParentCategory { get; set; }

        [JsonProperty("path")]
        public List<string>? Path { get; set; }

        [JsonProperty("size_lower_bound")]
        public long? SizeLowerBound { get; set; }

        [JsonProperty("size_upper_bound")]
        public long? SizeUpperBound { get; set; }

        [JsonProperty("source")]
        public string? Source { get; set; }

        [JsonProperty("type")]
        public long? Type { get; set; }

        [JsonProperty("type_name")]
        public string? TypeName { get; set; }

        [JsonProperty("untranslated_name")]
        public string? UntranslatedName { get; set; }

        [JsonProperty("untranslated_parent_name")]
        public string? UntranslatedParentName { get; set; }

        public BroadTargetingCategories()
        {
        }

        public async Task<BroadTargetingCategories> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<BroadTargetingCategories> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<BroadTargetingCategories>();
        }

    }
}
