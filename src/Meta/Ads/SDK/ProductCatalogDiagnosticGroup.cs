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
    public class ProductCatalogDiagnosticGroup : APINode
    {
        [JsonProperty("affected_channels")]
        public List<string>? AffectedChannels { get; set; }

        [JsonProperty("affected_entity")]
        public AffectedEntity? AffectedEntity { get; set; }

        [JsonProperty("affected_features")]
        public List<AffectedFeatures>? AffectedFeatures { get; set; }

        [JsonProperty("diagnostics")]
        public List<Object>? Diagnostics { get; set; }

        [JsonProperty("error_code")]
        public long? ErrorCode { get; set; }

        [JsonProperty("number_of_affected_entities")]
        public long? NumberOfAffectedEntities { get; set; }

        [JsonProperty("number_of_affected_items")]
        public long? NumberOfAffectedItems { get; set; }

        [JsonProperty("severity")]
        public Severity? Severity { get; set; }

        [JsonProperty("subtitle")]
        public string? Subtitle { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("type")]
        public Type? Type { get; set; }

        public ProductCatalogDiagnosticGroup()
        {
        }

        public class AffectedEntity
        {
            public const string ProductCatalog = "product_catalog";
            public const string ProductEvent = "product_event";
            public const string ProductItem = "product_item";
            public const string ProductSet = "product_set";
        }

        public class AffectedFeatures
        {
            public const string AugmentedReality = "augmented_reality";
            public const string Checkout = "checkout";
        }

        public class Severity
        {
            public const string MustFix = "MUST_FIX";
            public const string Opportunity = "OPPORTUNITY";
        }

        public class Type
        {
            public const string ArVisibilityIssues = "AR_VISIBILITY_ISSUES";
            public const string AttributesInvalid = "ATTRIBUTES_INVALID";
            public const string AttributesMissing = "ATTRIBUTES_MISSING";
            public const string Category = "CATEGORY";
            public const string Checkout = "CHECKOUT";
            public const string DaVisibilityIssues = "DA_VISIBILITY_ISSUES";
            public const string EventSourceIssues = "EVENT_SOURCE_ISSUES";
            public const string ImageQuality = "IMAGE_QUALITY";
            public const string LowQualityTitleAndDescription = "LOW_QUALITY_TITLE_AND_DESCRIPTION";
            public const string PolicyViolation = "POLICY_VIOLATION";
            public const string ShopsVisibilityIssues = "SHOPS_VISIBILITY_ISSUES";
        }

        public class AffectedChannels
        {
            public const string B2cMarketplace = "b2c_marketplace";
            public const string C2cMarketplace = "c2c_marketplace";
            public const string Da = "da";
            public const string DailyDeals = "daily_deals";
            public const string DailyDealsLegacy = "daily_deals_legacy";
            public const string IgProductTagging = "ig_product_tagging";
            public const string Marketplace = "marketplace";
            public const string MarketplaceAdsDeprecated = "marketplace_ads_deprecated";
            public const string MarketplaceShops = "marketplace_shops";
            public const string MiniShops = "mini_shops";
            public const string OfflineConversions = "offline_conversions";
            public const string Shops = "shops";
            public const string UniversalCheckout = "universal_checkout";
            public const string Whatsapp = "whatsapp";
        }

        public class AffectedEntities
        {
            public const string ProductCatalog = "product_catalog";
            public const string ProductEvent = "product_event";
            public const string ProductItem = "product_item";
            public const string ProductSet = "product_set";
        }

        public class Severities
        {
            public const string MustFix = "MUST_FIX";
            public const string Opportunity = "OPPORTUNITY";
        }

        public class Types
        {
            public const string ArVisibilityIssues = "AR_VISIBILITY_ISSUES";
            public const string AttributesInvalid = "ATTRIBUTES_INVALID";
            public const string AttributesMissing = "ATTRIBUTES_MISSING";
            public const string Category = "CATEGORY";
            public const string Checkout = "CHECKOUT";
            public const string DaVisibilityIssues = "DA_VISIBILITY_ISSUES";
            public const string EventSourceIssues = "EVENT_SOURCE_ISSUES";
            public const string ImageQuality = "IMAGE_QUALITY";
            public const string LowQualityTitleAndDescription = "LOW_QUALITY_TITLE_AND_DESCRIPTION";
            public const string PolicyViolation = "POLICY_VIOLATION";
            public const string ShopsVisibilityIssues = "SHOPS_VISIBILITY_ISSUES";
        }

    }
}
