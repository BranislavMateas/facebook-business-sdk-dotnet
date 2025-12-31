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
    public class ProductFeed : APINode
    {
        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("default_currency")]
        public string? DefaultCurrency { get; set; }

        [JsonProperty("deletion_enabled")]
        public bool? DeletionEnabled { get; set; }

        [JsonProperty("delimiter")]
        public Delimiter? Delimiter { get; set; }

        [JsonProperty("encoding")]
        public string? Encoding { get; set; }

        [JsonProperty("file_name")]
        public string? FileName { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ingestion_source_type")]
        public IngestionSourceType? IngestionSourceType { get; set; }

        [JsonProperty("item_sub_type")]
        public string? ItemSubType { get; set; }

        [JsonProperty("latest_upload")]
        public ProductFeedUpload? LatestUpload { get; set; }

        [JsonProperty("migrated_from_feed_id")]
        public string? MigratedFromFeedId { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("override_type")]
        public string? OverrideType { get; set; }

        [JsonProperty("primary_feeds")]
        public List<string>? PrimaryFeeds { get; set; }

        [JsonProperty("product_count")]
        public long? ProductCount { get; set; }

        [JsonProperty("quoted_fields_mode")]
        public QuotedFieldsMode? QuotedFieldsMode { get; set; }

        [JsonProperty("schedule")]
        public ProductFeedSchedule? Schedule { get; set; }

        [JsonProperty("supplementary_feeds")]
        public List<string>? SupplementaryFeeds { get; set; }

        [JsonProperty("update_schedule")]
        public ProductFeedSchedule? UpdateSchedule { get; set; }

        public ProductFeed()
        {
        }

        public ProductFeed(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Delimiter
        {
            public const string Autodetect = "AUTODETECT";
            public const string Bar = "BAR";
            public const string Comma = "COMMA";
            public const string Semicolon = "SEMICOLON";
            public const string Tab = "TAB";
            public const string Tilde = "TILDE";
        }

        public class IngestionSourceType
        {
            public const string PrimaryFeed = "primary_feed";
            public const string SupplementaryFeed = "supplementary_feed";
        }

        public class QuotedFieldsMode
        {
            public const string Autodetect = "AUTODETECT";
            public const string Off = "OFF";
            public const string On = "ON";
        }

        public class Encoding
        {
            public const string Autodetect = "AUTODETECT";
            public const string Latin1 = "LATIN1";
            public const string Utf16be = "UTF16BE";
            public const string Utf16le = "UTF16LE";
            public const string Utf32be = "UTF32BE";
            public const string Utf32le = "UTF32LE";
            public const string Utf8 = "UTF8";
        }

        public class FeedType
        {
            public const string AutomotiveModel = "AUTOMOTIVE_MODEL";
            public const string Collection = "COLLECTION";
            public const string Destination = "DESTINATION";
            public const string Flight = "FLIGHT";
            public const string HomeListing = "HOME_LISTING";
            public const string Hotel = "HOTEL";
            public const string HotelRoom = "HOTEL_ROOM";
            public const string LocalInventory = "LOCAL_INVENTORY";
            public const string MediaTitle = "MEDIA_TITLE";
            public const string Offer = "OFFER";
            public const string Products = "PRODUCTS";
            public const string ProductRatingsAndReviews = "PRODUCT_RATINGS_AND_REVIEWS";
            public const string TransactableItems = "TRANSACTABLE_ITEMS";
            public const string Vehicles = "VEHICLES";
            public const string VehicleOffer = "VEHICLE_OFFER";
        }

        public class ItemSubType
        {
            public const string Appliances = "APPLIANCES";
            public const string BabyFeeding = "BABY_FEEDING";
            public const string BabyTransport = "BABY_TRANSPORT";
            public const string Beauty = "BEAUTY";
            public const string Bedding = "BEDDING";
            public const string Cameras = "CAMERAS";
            public const string CellPhonesAndSmartWatches = "CELL_PHONES_AND_SMART_WATCHES";
            public const string CleaningSupplies = "CLEANING_SUPPLIES";
            public const string Clothing = "CLOTHING";
            public const string ClothingAccessories = "CLOTHING_ACCESSORIES";
            public const string ComputersAndTablets = "COMPUTERS_AND_TABLETS";
            public const string DiaperingAndPottyTraining = "DIAPERING_AND_POTTY_TRAINING";
            public const string ElectronicsAccessories = "ELECTRONICS_ACCESSORIES";
            public const string Furniture = "FURNITURE";
            public const string Health = "HEALTH";
            public const string HomeGoods = "HOME_GOODS";
            public const string Jewelry = "JEWELRY";
            public const string Nursery = "NURSERY";
            public const string PrintersAndScanners = "PRINTERS_AND_SCANNERS";
            public const string Projectors = "PROJECTORS";
            public const string ShoesAndFootwear = "SHOES_AND_FOOTWEAR";
            public const string Software = "SOFTWARE";
            public const string Toys = "TOYS";
            public const string TvsAndMonitors = "TVS_AND_MONITORS";
            public const string VideoGameConsolesAndVideoGames = "VIDEO_GAME_CONSOLES_AND_VIDEO_GAMES";
            public const string Watches = "WATCHES";
        }

        public class OverrideType
        {
            public const string BatchApiLanguageOrCountry = "BATCH_API_LANGUAGE_OR_COUNTRY";
            public const string CatalogSegmentCustomizeDefault = "CATALOG_SEGMENT_CUSTOMIZE_DEFAULT";
            public const string Country = "COUNTRY";
            public const string Language = "LANGUAGE";
            public const string LanguageAndCountry = "LANGUAGE_AND_COUNTRY";
            public const string Local = "LOCAL";
            public const string SmartPixelLanguageOrCountry = "SMART_PIXEL_LANGUAGE_OR_COUNTRY";
            public const string Version = "VERSION";
        }

        public class UseCase
        {
            public const string CreatorAsset = "CREATOR_ASSET";
        }

        public async Task<ProductFeed> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "product_feeds";
            return await ((ProductCatalog)APINode.FromId(parentId, typeof(ProductCatalog), this.Context)).CreateProductFeedAsync(fields, parameters);
        }

        public async Task<ProductFeed> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<ProductFeed> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<ProductFeed>();
        }

    }
}
