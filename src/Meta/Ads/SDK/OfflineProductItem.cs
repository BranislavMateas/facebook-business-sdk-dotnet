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
    public class OfflineProductItem : APINode
    {
        [JsonProperty("applinks")]
        public CatalogItemAppLinks? Applinks { get; set; }

        [JsonProperty("brand")]
        public string? Brand { get; set; }

        [JsonProperty("category")]
        public string? Category { get; set; }

        [JsonProperty("category_specific_fields")]
        public CatalogSubVerticalList? CategorySpecificFields { get; set; }

        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("image_fetch_status")]
        public ImageFetchStatus? ImageFetchStatus { get; set; }

        [JsonProperty("image_url")]
        public string? ImageUrl { get; set; }

        [JsonProperty("images")]
        public List<string>? Images { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("offline_product_item_id")]
        public string? OfflineProductItemId { get; set; }

        [JsonProperty("price")]
        public string? Price { get; set; }

        [JsonProperty("sanitized_images")]
        public List<string>? SanitizedImages { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("visibility")]
        public Visibility? Visibility { get; set; }

        public OfflineProductItem()
        {
        }

        public OfflineProductItem(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class ImageFetchStatus
        {
            public const string DirectUpload = "DIRECT_UPLOAD";
            public const string Fetched = "FETCHED";
            public const string FetchFailed = "FETCH_FAILED";
            public const string NoStatus = "NO_STATUS";
            public const string Outdated = "OUTDATED";
            public const string PartialFetch = "PARTIAL_FETCH";
        }

        public class Visibility
        {
            public const string Published = "PUBLISHED";
            public const string Staging = "STAGING";
        }

    }
}
