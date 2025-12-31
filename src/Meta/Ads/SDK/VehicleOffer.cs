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
    public class VehicleOffer : APINode
    {
        [JsonProperty("amount_currency")]
        public string? AmountCurrency { get; set; }

        [JsonProperty("amount_percentage")]
        public double? AmountPercentage { get; set; }

        [JsonProperty("amount_price")]
        public string? AmountPrice { get; set; }

        [JsonProperty("amount_qualifier")]
        public string? AmountQualifier { get; set; }

        [JsonProperty("applinks")]
        public CatalogItemAppLinks? Applinks { get; set; }

        [JsonProperty("availability")]
        public string? Availability { get; set; }

        [JsonProperty("body_style")]
        public string? BodyStyle { get; set; }

        [JsonProperty("cashback_currency")]
        public string? CashbackCurrency { get; set; }

        [JsonProperty("cashback_price")]
        public string? CashbackPrice { get; set; }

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

        [JsonProperty("dma_codes")]
        public List<string>? DmaCodes { get; set; }

        [JsonProperty("downpayment_currency")]
        public string? DownpaymentCurrency { get; set; }

        [JsonProperty("downpayment_price")]
        public string? DownpaymentPrice { get; set; }

        [JsonProperty("downpayment_qualifier")]
        public string? DownpaymentQualifier { get; set; }

        [JsonProperty("drivetrain")]
        public string? Drivetrain { get; set; }

        [JsonProperty("end_date")]
        public string? EndDate { get; set; }

        [JsonProperty("end_time")]
        public long? EndTime { get; set; }

        [JsonProperty("exterior_color")]
        public string? ExteriorColor { get; set; }

        [JsonProperty("fuel_type")]
        public string? FuelType { get; set; }

        [JsonProperty("generation")]
        public string? Generation { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("image_fetch_status")]
        public ImageFetchStatus? ImageFetchStatus { get; set; }

        [JsonProperty("images")]
        public List<string>? Images { get; set; }

        [JsonProperty("interior_color")]
        public string? InteriorColor { get; set; }

        [JsonProperty("interior_upholstery")]
        public string? InteriorUpholstery { get; set; }

        [JsonProperty("make")]
        public string? Make { get; set; }

        [JsonProperty("model")]
        public string? Model { get; set; }

        [JsonProperty("offer_description")]
        public string? OfferDescription { get; set; }

        [JsonProperty("offer_disclaimer")]
        public string? OfferDisclaimer { get; set; }

        [JsonProperty("offer_type")]
        public string? OfferType { get; set; }

        [JsonProperty("price")]
        public string? Price { get; set; }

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

        [JsonProperty("sanitized_images")]
        public List<string>? SanitizedImages { get; set; }

        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        [JsonProperty("start_time")]
        public long? StartTime { get; set; }

        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }

        [JsonProperty("term_length")]
        public long? TermLength { get; set; }

        [JsonProperty("term_qualifier")]
        public string? TermQualifier { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("transmission")]
        public string? Transmission { get; set; }

        [JsonProperty("trim")]
        public string? Trim { get; set; }

        [JsonProperty("unit_price")]
        public Object? UnitPrice { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("vehicle_offer_id")]
        public string? VehicleOfferId { get; set; }

        [JsonProperty("visibility")]
        public Visibility? Visibility { get; set; }

        [JsonProperty("year")]
        public long? Year { get; set; }

        public VehicleOffer()
        {
        }

        public VehicleOffer(string id, APIContext context)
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
