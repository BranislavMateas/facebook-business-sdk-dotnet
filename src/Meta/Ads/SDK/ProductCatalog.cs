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
    public class ProductCatalog : APINode
    {
        [JsonProperty("ad_account_to_collaborative_ads_share_settings")]
        public CollaborativeAdsShareSettings? AdAccountToCollaborativeAdsShareSettings { get; set; }

        [JsonProperty("agency_collaborative_ads_share_settings")]
        public CollaborativeAdsShareSettings? AgencyCollaborativeAdsShareSettings { get; set; }

        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("catalog_store")]
        public StoreCatalogSettings? CatalogStore { get; set; }

        [JsonProperty("commerce_merchant_settings")]
        public CommerceMerchantSettings? CommerceMerchantSettings { get; set; }

        [JsonProperty("creator_user")]
        public User? CreatorUser { get; set; }

        [JsonProperty("da_display_settings")]
        public ProductCatalogImageSettings? DaDisplaySettings { get; set; }

        [JsonProperty("default_image_url")]
        public string? DefaultImageUrl { get; set; }

        [JsonProperty("fallback_image_url")]
        public List<string>? FallbackImageUrl { get; set; }

        [JsonProperty("feed_count")]
        public long? FeedCount { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_catalog_segment")]
        public bool? IsCatalogSegment { get; set; }

        [JsonProperty("is_local_catalog")]
        public bool? IsLocalCatalog { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("product_count")]
        public long? ProductCount { get; set; }

        [JsonProperty("store_catalog_settings")]
        public StoreCatalogSettings? StoreCatalogSettings { get; set; }

        [JsonProperty("user_access_expire_time")]
        public string? UserAccessExpireTime { get; set; }

        [JsonProperty("vertical")]
        public string? Vertical { get; set; }

        public ProductCatalog()
        {
        }

        public ProductCatalog(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class AdditionalVerticalOption
        {
            public const string LocalDaCatalog = "LOCAL_DA_CATALOG";
            public const string LocalProducts = "LOCAL_PRODUCTS";
        }

        public class Vertical
        {
            public const string AdoptablePets = "adoptable_pets";
            public const string Commerce = "commerce";
            public const string Destinations = "destinations";
            public const string Flights = "flights";
            public const string Generic = "generic";
            public const string HomeListings = "home_listings";
            public const string Hotels = "hotels";
            public const string LocalServiceBusinesses = "local_service_businesses";
            public const string OfferItems = "offer_items";
            public const string OfflineCommerce = "offline_commerce";
            public const string TransactableItems = "transactable_items";
            public const string Vehicles = "vehicles";
        }

        public class EnabledCollabTerms
        {
            public const string EnforceCreateNewAdAccount = "ENFORCE_CREATE_NEW_AD_ACCOUNT";
            public const string EnforceShareAdPerformanceAccess = "ENFORCE_SHARE_AD_PERFORMANCE_ACCESS";
        }

        public class PermittedRoles
        {
            public const string Admin = "ADMIN";
            public const string Advertiser = "ADVERTISER";
        }

        public class PermittedTasks
        {
            public const string AaAnalyze = "AA_ANALYZE";
            public const string Advertise = "ADVERTISE";
            public const string Manage = "MANAGE";
            public const string ManageAr = "MANAGE_AR";
        }

        public class Tasks
        {
            public const string AaAnalyze = "AA_ANALYZE";
            public const string Advertise = "ADVERTISE";
            public const string Manage = "MANAGE";
            public const string ManageAr = "MANAGE_AR";
        }

        public class Standard
        {
            public const string Google = "google";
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

        public class EventName
        {
            public const string AddToCart = "ADD_TO_CART";
            public const string Purchase = "PURCHASE";
            public const string Test = "TEST";
            public const string ViewItem = "VIEW_ITEM";
        }

        public class SegmentUseCases
        {
            public const string AffiliateSellerStorefront = "AFFILIATE_SELLER_STOREFRONT";
            public const string AffiliateTaggedOnlyDeprecated = "AFFILIATE_TAGGED_ONLY_DEPRECATED";
            public const string CollabAds = "COLLAB_ADS";
            public const string CollabAdsForMarketplacePartner = "COLLAB_ADS_FOR_MARKETPLACE_PARTNER";
            public const string CollabAdsSegmentWithoutSegmentSyncing = "COLLAB_ADS_SEGMENT_WITHOUT_SEGMENT_SYNCING";
            public const string DigitalCirculars = "DIGITAL_CIRCULARS";
            public const string FbLiveShopping = "FB_LIVE_SHOPPING";
            public const string IgShopping = "IG_SHOPPING";
            public const string IgShoppingSuggestedProducts = "IG_SHOPPING_SUGGESTED_PRODUCTS";
            public const string MarketplaceShops = "MARKETPLACE_SHOPS";
            public const string Test = "TEST";
        }

        public async Task<ProductCatalog> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "owned_product_catalogs";
            return await ((Business)APINode.FromId(parentId, typeof(Business), this.Context)).CreateOwnedProductCatalogAsync(fields, parameters);
        }

        public async Task<ProductCatalog> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<ProductCatalog> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<ProductCatalog>();
        }

    }
}
