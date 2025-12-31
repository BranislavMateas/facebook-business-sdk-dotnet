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
    public class AdgroupPlacementSpecificReviewFeedback : APINode
    {
        [JsonProperty("account_admin")]
        public Dictionary<string, string>? AccountAdmin { get; set; }

        [JsonProperty("ad")]
        public Dictionary<string, string>? Ad { get; set; }

        [JsonProperty("ads_conversion_experiences")]
        public Dictionary<string, string>? AdsConversionExperiences { get; set; }

        [JsonProperty("b2c")]
        public Dictionary<string, string>? B2c { get; set; }

        [JsonProperty("b2c_commerce_unified")]
        public Dictionary<string, string>? B2cCommerceUnified { get; set; }

        [JsonProperty("bsg")]
        public Dictionary<string, string>? Bsg { get; set; }

        [JsonProperty("city_community")]
        public Dictionary<string, string>? CityCommunity { get; set; }

        [JsonProperty("commerce")]
        public Dictionary<string, string>? Commerce { get; set; }

        [JsonProperty("compromise")]
        public Dictionary<string, string>? Compromise { get; set; }

        [JsonProperty("daily_deals")]
        public Dictionary<string, string>? DailyDeals { get; set; }

        [JsonProperty("daily_deals_legacy")]
        public Dictionary<string, string>? DailyDealsLegacy { get; set; }

        [JsonProperty("dpa")]
        public Dictionary<string, string>? Dpa { get; set; }

        [JsonProperty("dri_copyright")]
        public Dictionary<string, string>? DriCopyright { get; set; }

        [JsonProperty("dri_counterfeit")]
        public Dictionary<string, string>? DriCounterfeit { get; set; }

        [JsonProperty("facebook")]
        public Dictionary<string, string>? Facebook { get; set; }

        [JsonProperty("facebook_pages_live_shopping")]
        public Dictionary<string, string>? FacebookPagesLiveShopping { get; set; }

        [JsonProperty("independent_work")]
        public Dictionary<string, string>? IndependentWork { get; set; }

        [JsonProperty("instagram")]
        public Dictionary<string, string>? Instagram { get; set; }

        [JsonProperty("instagram_shop")]
        public Dictionary<string, string>? InstagramShop { get; set; }

        [JsonProperty("job_search")]
        public Dictionary<string, string>? JobSearch { get; set; }

        [JsonProperty("lead_gen_honeypot")]
        public Dictionary<string, string>? LeadGenHoneypot { get; set; }

        [JsonProperty("marketplace")]
        public Dictionary<string, string>? Marketplace { get; set; }

        [JsonProperty("marketplace_home_rentals")]
        public Dictionary<string, string>? MarketplaceHomeRentals { get; set; }

        [JsonProperty("marketplace_home_sales")]
        public Dictionary<string, string>? MarketplaceHomeSales { get; set; }

        [JsonProperty("marketplace_motors")]
        public Dictionary<string, string>? MarketplaceMotors { get; set; }

        [JsonProperty("marketplace_shops")]
        public Dictionary<string, string>? MarketplaceShops { get; set; }

        [JsonProperty("max_review_placements")]
        public Dictionary<string, string>? MaxReviewPlacements { get; set; }

        [JsonProperty("neighborhoods")]
        public Dictionary<string, string>? Neighborhoods { get; set; }

        [JsonProperty("page_admin")]
        public Dictionary<string, string>? PageAdmin { get; set; }

        [JsonProperty("product")]
        public Dictionary<string, string>? Product { get; set; }

        [JsonProperty("product_service")]
        public Dictionary<string, string>? ProductService { get; set; }

        [JsonProperty("profile")]
        public Dictionary<string, string>? Profile { get; set; }

        [JsonProperty("seller")]
        public Dictionary<string, string>? Seller { get; set; }

        [JsonProperty("shops")]
        public Dictionary<string, string>? Shops { get; set; }

        [JsonProperty("traffic_quality")]
        public Dictionary<string, string>? TrafficQuality { get; set; }

        [JsonProperty("unified_commerce_content")]
        public Dictionary<string, string>? UnifiedCommerceContent { get; set; }

        [JsonProperty("whatsapp")]
        public Dictionary<string, string>? Whatsapp { get; set; }

        public AdgroupPlacementSpecificReviewFeedback()
        {
        }

    }
}
