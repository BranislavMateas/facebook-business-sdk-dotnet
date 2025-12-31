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
    public class ShadowIGUserCatalogProductSearch : APINode
    {
        [JsonProperty("image_url")]
        public string? ImageUrl { get; set; }

        [JsonProperty("is_checkout_flow")]
        public bool? IsCheckoutFlow { get; set; }

        [JsonProperty("merchant_id")]
        public long? MerchantId { get; set; }

        [JsonProperty("product_id")]
        public long? ProductId { get; set; }

        [JsonProperty("product_name")]
        public string? ProductName { get; set; }

        [JsonProperty("product_variants")]
        public List<ShadowIGUserCatalogProductVariant>? ProductVariants { get; set; }

        [JsonProperty("retailer_id")]
        public string? RetailerId { get; set; }

        [JsonProperty("review_status")]
        public string? ReviewStatus { get; set; }

        public ShadowIGUserCatalogProductSearch()
        {
        }

    }
}
