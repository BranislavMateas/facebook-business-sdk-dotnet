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
    public class Vehicle : APINode
    {
        [JsonProperty("address")]
        public Object? Address { get; set; }

        [JsonProperty("applinks")]
        public CatalogItemAppLinks? Applinks { get; set; }

        [JsonProperty("availability")]
        public string? Availability { get; set; }

        [JsonProperty("availability_circle_radius")]
        public double? AvailabilityCircleRadius { get; set; }

        [JsonProperty("availability_circle_radius_unit")]
        public string? AvailabilityCircleRadiusUnit { get; set; }

        [JsonProperty("body_style")]
        public string? BodyStyle { get; set; }

        [JsonProperty("category_specific_fields")]
        public CatalogSubVerticalList? CategorySpecificFields { get; set; }

        [JsonProperty("condition")]
        public string? Condition { get; set; }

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

        [JsonProperty("date_first_on_lot")]
        public string? DateFirstOnLot { get; set; }

        [JsonProperty("dealer_communication_channel")]
        public string? DealerCommunicationChannel { get; set; }

        [JsonProperty("dealer_email")]
        public string? DealerEmail { get; set; }

        [JsonProperty("dealer_id")]
        public string? DealerId { get; set; }

        [JsonProperty("dealer_name")]
        public string? DealerName { get; set; }

        [JsonProperty("dealer_phone")]
        public string? DealerPhone { get; set; }

        [JsonProperty("dealer_privacy_policy_url")]
        public string? DealerPrivacyPolicyUrl { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("drivetrain")]
        public string? Drivetrain { get; set; }

        [JsonProperty("exterior_color")]
        public string? ExteriorColor { get; set; }

        [JsonProperty("fb_page_id")]
        public Page? FbPageId { get; set; }

        [JsonProperty("features")]
        public List<Object>? Features { get; set; }

        [JsonProperty("fuel_type")]
        public string? FuelType { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("image_fetch_status")]
        public ImageFetchStatus? ImageFetchStatus { get; set; }

        [JsonProperty("images")]
        public List<string>? Images { get; set; }

        [JsonProperty("interior_color")]
        public string? InteriorColor { get; set; }

        [JsonProperty("legal_disclosure_impressum_url")]
        public string? LegalDisclosureImpressumUrl { get; set; }

        [JsonProperty("make")]
        public string? Make { get; set; }

        [JsonProperty("mileage")]
        public Object? Mileage { get; set; }

        [JsonProperty("model")]
        public string? Model { get; set; }

        [JsonProperty("previous_currency")]
        public string? PreviousCurrency { get; set; }

        [JsonProperty("previous_price")]
        public string? PreviousPrice { get; set; }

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

        [JsonProperty("sale_currency")]
        public string? SaleCurrency { get; set; }

        [JsonProperty("sale_price")]
        public string? SalePrice { get; set; }

        [JsonProperty("sanitized_images")]
        public List<string>? SanitizedImages { get; set; }

        [JsonProperty("state_of_vehicle")]
        public string? StateOfVehicle { get; set; }

        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }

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

        [JsonProperty("vehicle_id")]
        public string? VehicleId { get; set; }

        [JsonProperty("vehicle_registration_plate")]
        public string? VehicleRegistrationPlate { get; set; }

        [JsonProperty("vehicle_specifications")]
        public List<Object>? VehicleSpecifications { get; set; }

        [JsonProperty("vehicle_type")]
        public string? VehicleType { get; set; }

        [JsonProperty("vin")]
        public string? Vin { get; set; }

        [JsonProperty("visibility")]
        public Visibility? Visibility { get; set; }

        [JsonProperty("year")]
        public long? Year { get; set; }

        public Vehicle()
        {
        }

        public Vehicle(string id, APIContext context)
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

        public class Availability
        {
            public const string Available = "AVAILABLE";
            public const string NotAvailable = "NOT_AVAILABLE";
            public const string Pending = "PENDING";
            public const string Unknown = "UNKNOWN";
        }

        public class BodyStyle
        {
            public const string Convertible = "CONVERTIBLE";
            public const string Coupe = "COUPE";
            public const string Crossover = "CROSSOVER";
            public const string Estate = "ESTATE";
            public const string Grandtourer = "GRANDTOURER";
            public const string Hatchback = "HATCHBACK";
            public const string Minibus = "MINIBUS";
            public const string Minivan = "MINIVAN";
            public const string Mpv = "MPV";
            public const string None = "NONE";
            public const string Other = "OTHER";
            public const string Pickup = "PICKUP";
            public const string Roadster = "ROADSTER";
            public const string Saloon = "SALOON";
            public const string Sedan = "SEDAN";
            public const string SmallCar = "SMALL_CAR";
            public const string Sportscar = "SPORTSCAR";
            public const string Supercar = "SUPERCAR";
            public const string Supermini = "SUPERMINI";
            public const string Suv = "SUV";
            public const string Truck = "TRUCK";
            public const string Van = "VAN";
            public const string Wagon = "WAGON";
        }

        public class Condition
        {
            public const string Excellent = "EXCELLENT";
            public const string Fair = "FAIR";
            public const string Good = "GOOD";
            public const string None = "NONE";
            public const string Other = "OTHER";
            public const string Poor = "POOR";
            public const string VeryGood = "VERY_GOOD";
        }

        public class Drivetrain
        {
            public const string Awd = "AWD";
            public const string FourWd = "FOUR_WD";
            public const string Fwd = "FWD";
            public const string None = "NONE";
            public const string Other = "OTHER";
            public const string Rwd = "RWD";
            public const string TwoWd = "TWO_WD";
        }

        public class FuelType
        {
            public const string Diesel = "DIESEL";
            public const string Electric = "ELECTRIC";
            public const string Flex = "FLEX";
            public const string Gasoline = "GASOLINE";
            public const string Hybrid = "HYBRID";
            public const string None = "NONE";
            public const string Other = "OTHER";
            public const string Petrol = "PETROL";
            public const string PluginHybrid = "PLUGIN_HYBRID";
        }

        public class StateOfVehicle
        {
            public const string Cpo = "CPO";
            public const string New = "NEW";
            public const string Used = "USED";
        }

        public class Transmission
        {
            public const string Automatic = "AUTOMATIC";
            public const string Manual = "MANUAL";
            public const string None = "NONE";
            public const string Other = "OTHER";
        }

        public class VehicleType
        {
            public const string Boat = "BOAT";
            public const string CarTruck = "CAR_TRUCK";
            public const string Commercial = "COMMERCIAL";
            public const string Motorcycle = "MOTORCYCLE";
            public const string Other = "OTHER";
            public const string Powersport = "POWERSPORT";
            public const string RvCamper = "RV_CAMPER";
            public const string Trailer = "TRAILER";
        }

        public async Task<Vehicle> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "vehicles";
            return await ((ProductCatalog)APINode.FromId(parentId, typeof(ProductCatalog), this.Context)).CreateVehicleAsync(fields, parameters);
        }

    }
}
