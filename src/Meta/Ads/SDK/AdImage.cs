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
    public class AdImage : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("creatives")]
        public List<string>? Creatives { get; set; }

        [JsonProperty("hash")]
        public string? Hash { get; set; }

        [JsonProperty("height")]
        public long? Height { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_associated_creatives_in_adgroups")]
        public bool? IsAssociatedCreativesInAdgroups { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("original_height")]
        public long? OriginalHeight { get; set; }

        [JsonProperty("original_width")]
        public long? OriginalWidth { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("permalink_url")]
        public string? PermalinkUrl { get; set; }

        [JsonProperty("status")]
        public Status? Status { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("url_128")]
        public string? Url128 { get; set; }

        [JsonProperty("width")]
        public long? Width { get; set; }

        [JsonIgnore]
        public string? Filename { get; set; }

        public AdImage()
        {
        }

        public AdImage(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Status
        {
            public const string Active = "ACTIVE";
            public const string Deleted = "DELETED";
            public const string Internal = "INTERNAL";
        }

        public async Task<AdImage> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "adimages";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateAdImageAsync(fields, parameters);
        }

        public async Task<AdImage> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<AdImage> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<AdImage>();
        }

    }
}
