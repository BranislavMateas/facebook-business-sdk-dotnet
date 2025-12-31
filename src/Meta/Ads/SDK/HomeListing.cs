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
    public class HomeListing : APINode
    {
        [JsonProperty("ac_type")]
        public string? AcType { get; set; }

        [JsonProperty("additional_fees_description")]
        public string? AdditionalFeesDescription { get; set; }

        [JsonProperty("address")]
        public Object? Address { get; set; }

        [JsonProperty("agent_company")]
        public string? AgentCompany { get; set; }

        [JsonProperty("agent_email")]
        public string? AgentEmail { get; set; }

        [JsonProperty("agent_fb_page_id")]
        public Page? AgentFbPageId { get; set; }

        [JsonProperty("agent_name")]
        public string? AgentName { get; set; }

        [JsonProperty("agent_phone")]
        public string? AgentPhone { get; set; }

        [JsonProperty("applinks")]
        public CatalogItemAppLinks? Applinks { get; set; }

        [JsonProperty("area_size")]
        public long? AreaSize { get; set; }

        [JsonProperty("area_unit")]
        public string? AreaUnit { get; set; }

        [JsonProperty("availability")]
        public string? Availability { get; set; }

        [JsonProperty("category_specific_fields")]
        public CatalogSubVerticalList? CategorySpecificFields { get; set; }

        [JsonProperty("co_2_emission_rating_eu")]
        public Object? Co2EmissionRatingEu { get; set; }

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

        [JsonProperty("days_on_market")]
        public long? DaysOnMarket { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("energy_rating_eu")]
        public Object? EnergyRatingEu { get; set; }

        [JsonProperty("furnish_type")]
        public string? FurnishType { get; set; }

        [JsonProperty("group_id")]
        public string? GroupId { get; set; }

        [JsonProperty("heating_type")]
        public string? HeatingType { get; set; }

        [JsonProperty("home_listing_id")]
        public string? HomeListingId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("image_fetch_status")]
        public ImageFetchStatus? ImageFetchStatus { get; set; }

        [JsonProperty("images")]
        public List<string>? Images { get; set; }

        [JsonProperty("laundry_type")]
        public string? LaundryType { get; set; }

        [JsonProperty("listing_type")]
        public string? ListingType { get; set; }

        [JsonProperty("max_currency")]
        public string? MaxCurrency { get; set; }

        [JsonProperty("max_price")]
        public string? MaxPrice { get; set; }

        [JsonProperty("min_currency")]
        public string? MinCurrency { get; set; }

        [JsonProperty("min_price")]
        public string? MinPrice { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("num_baths")]
        public double? NumBaths { get; set; }

        [JsonProperty("num_beds")]
        public double? NumBeds { get; set; }

        [JsonProperty("num_rooms")]
        public double? NumRooms { get; set; }

        [JsonProperty("num_units")]
        public long? NumUnits { get; set; }

        [JsonProperty("parking_type")]
        public string? ParkingType { get; set; }

        [JsonProperty("partner_verification")]
        public string? PartnerVerification { get; set; }

        [JsonProperty("pet_policy")]
        public string? PetPolicy { get; set; }

        [JsonProperty("price")]
        public string? Price { get; set; }

        [JsonProperty("property_type")]
        public string? PropertyType { get; set; }

        [JsonProperty("sanitized_images")]
        public List<string>? SanitizedImages { get; set; }

        [JsonProperty("securitydeposit_currency")]
        public string? SecuritydepositCurrency { get; set; }

        [JsonProperty("securitydeposit_price")]
        public string? SecuritydepositPrice { get; set; }

        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }

        [JsonProperty("unit_price")]
        public Object? UnitPrice { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("visibility")]
        public Visibility? Visibility { get; set; }

        [JsonProperty("year_built")]
        public long? YearBuilt { get; set; }

        public HomeListing()
        {
        }

        public HomeListing(string id, APIContext context)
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

        public async Task<HomeListing> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "home_listings";
            return await ((ProductCatalog)APINode.FromId(parentId, typeof(ProductCatalog), this.Context)).CreateHomeListingAsync(fields, parameters);
        }

    }
}
