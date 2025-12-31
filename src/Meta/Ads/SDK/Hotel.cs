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
    public class Hotel : APINode
    {
        [JsonProperty("address")]
        public string? Address { get; set; }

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

        [JsonProperty("custom_label_0")]
        public string? CustomLabel0 { get; set; }

        [JsonProperty("custom_label_1")]
        public string? CustomLabel1 { get; set; }

        [JsonProperty("custom_label_2")]
        public string? CustomLabel2 { get; set; }

        [JsonProperty("custom_label_3")]
        public string? CustomLabel3 { get; set; }

        [JsonProperty("custom_label_4")]
        public string? CustomLabel4 { get; set; }

        [JsonProperty("custom_number_0")]
        public long? CustomNumber0 { get; set; }

        [JsonProperty("custom_number_1")]
        public long? CustomNumber1 { get; set; }

        [JsonProperty("custom_number_2")]
        public long? CustomNumber2 { get; set; }

        [JsonProperty("custom_number_3")]
        public long? CustomNumber3 { get; set; }

        [JsonProperty("custom_number_4")]
        public long? CustomNumber4 { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("guest_ratings")]
        public string? GuestRatings { get; set; }

        [JsonProperty("hotel_id")]
        public string? HotelId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("image_fetch_status")]
        public ImageFetchStatus? ImageFetchStatus { get; set; }

        [JsonProperty("images")]
        public List<string>? Images { get; set; }

        [JsonProperty("lowest_base_price")]
        public string? LowestBasePrice { get; set; }

        [JsonProperty("loyalty_program")]
        public string? LoyaltyProgram { get; set; }

        [JsonProperty("margin_level")]
        public long? MarginLevel { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("phone")]
        public string? Phone { get; set; }

        [JsonProperty("product_priority_0")]
        public double? ProductPriority0 { get; set; }

        [JsonProperty("product_priority_1")]
        public double? ProductPriority1 { get; set; }

        [JsonProperty("product_priority_2")]
        public double? ProductPriority2 { get; set; }

        [JsonProperty("product_priority_3")]
        public double? ProductPriority3 { get; set; }

        [JsonProperty("product_priority_4")]
        public double? ProductPriority4 { get; set; }

        [JsonProperty("sale_price")]
        public string? SalePrice { get; set; }

        [JsonProperty("sanitized_images")]
        public List<string>? SanitizedImages { get; set; }

        [JsonProperty("star_rating")]
        public double? StarRating { get; set; }

        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }

        [JsonProperty("unit_price")]
        public Object? UnitPrice { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("visibility")]
        public Visibility? Visibility { get; set; }

        public Hotel()
        {
        }

        public Hotel(string id, APIContext context)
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

        public async Task<Hotel> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "hotels";
            return await ((ProductCatalog)APINode.FromId(parentId, typeof(ProductCatalog), this.Context)).CreateHotelAsync(fields, parameters);
        }

    }
}
