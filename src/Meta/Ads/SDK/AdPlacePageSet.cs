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
    public class AdPlacePageSet : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("location_types")]
        public List<string>? LocationTypes { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("pages_count")]
        public long? PagesCount { get; set; }

        [JsonProperty("parent_page")]
        public Page? ParentPage { get; set; }

        public AdPlacePageSet()
        {
        }

        public AdPlacePageSet(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class LocationTypes
        {
            public const string Home = "home";
            public const string Recent = "recent";
        }

        public class TargetedAreaType
        {
            public const string CustomRadius = "CUSTOM_RADIUS";
            public const string MarketingArea = "MARKETING_AREA";
            public const string None = "NONE";
        }

        public async Task<AdPlacePageSet> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "ad_place_page_sets";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateAdPlacePageSetAsync(fields, parameters);
        }

        public async Task<AdPlacePageSet> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<AdPlacePageSet> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<AdPlacePageSet>();
        }

    }
}
