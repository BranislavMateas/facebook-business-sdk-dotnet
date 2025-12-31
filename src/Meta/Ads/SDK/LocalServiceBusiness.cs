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
    public class LocalServiceBusiness : APINode
    {
        [JsonProperty("address")]
        public Object? Address { get; set; }

        [JsonProperty("applinks")]
        public CatalogItemAppLinks? Applinks { get; set; }

        [JsonProperty("availability")]
        public Availability? Availability { get; set; }

        [JsonProperty("brand")]
        public string? Brand { get; set; }

        [JsonProperty("category")]
        public string? Category { get; set; }

        [JsonProperty("category_specific_fields")]
        public CatalogSubVerticalList? CategorySpecificFields { get; set; }

        [JsonProperty("condition")]
        public Condition? Condition { get; set; }

        [JsonProperty("cuisine_type")]
        public string? CuisineType { get; set; }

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

        [JsonProperty("expiration_date")]
        public string? ExpirationDate { get; set; }

        [JsonProperty("gtin")]
        public string? Gtin { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("image_fetch_status")]
        public ImageFetchStatus? ImageFetchStatus { get; set; }

        [JsonProperty("images")]
        public List<string>? Images { get; set; }

        [JsonProperty("local_info")]
        public ProductItemLocalInfo? LocalInfo { get; set; }

        [JsonProperty("local_service_business_id")]
        public string? LocalServiceBusinessId { get; set; }

        [JsonProperty("main_local_info")]
        public ProductItemLocalInfo? MainLocalInfo { get; set; }

        [JsonProperty("phone")]
        public string? Phone { get; set; }

        [JsonProperty("price")]
        public string? Price { get; set; }

        [JsonProperty("price_range")]
        public string? PriceRange { get; set; }

        [JsonProperty("retailer_category")]
        public string? RetailerCategory { get; set; }

        [JsonProperty("sanitized_images")]
        public List<string>? SanitizedImages { get; set; }

        [JsonProperty("size")]
        public string? Size { get; set; }

        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("unit_price")]
        public Object? UnitPrice { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("vendor_id")]
        public string? VendorId { get; set; }

        [JsonProperty("visibility")]
        public Visibility? Visibility { get; set; }

        public LocalServiceBusiness()
        {
        }

        public LocalServiceBusiness(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Availability
        {
            public const string AvailableForOrder = "AVAILABLE_FOR_ORDER";
            public const string Discontinued = "DISCONTINUED";
            public const string InStock = "IN_STOCK";
            public const string MarkAsSold = "MARK_AS_SOLD";
            public const string OutOfStock = "OUT_OF_STOCK";
            public const string Pending = "PENDING";
            public const string Preorder = "PREORDER";
        }

        public class Condition
        {
            public const string PcCpo = "PC_CPO";
            public const string PcNew = "PC_NEW";
            public const string PcOpenBoxNew = "PC_OPEN_BOX_NEW";
            public const string PcRefurbished = "PC_REFURBISHED";
            public const string PcUsed = "PC_USED";
            public const string PcUsedFair = "PC_USED_FAIR";
            public const string PcUsedGood = "PC_USED_GOOD";
            public const string PcUsedLikeNew = "PC_USED_LIKE_NEW";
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
