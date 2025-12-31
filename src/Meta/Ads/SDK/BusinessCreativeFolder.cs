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
    public class BusinessCreativeFolder : APINode
    {
        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("creative_insight_permissions")]
        public List<Dictionary<string, string>>? CreativeInsightPermissions { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("media_library_url")]
        public string? MediaLibraryUrl { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        public BusinessCreativeFolder()
        {
        }

        public BusinessCreativeFolder(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public async Task<BusinessCreativeFolder> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "creative_folders";
            return await ((Business)APINode.FromId(parentId, typeof(Business), this.Context)).CreateCreativeFolderAsync(fields, parameters);
        }

    }
}
