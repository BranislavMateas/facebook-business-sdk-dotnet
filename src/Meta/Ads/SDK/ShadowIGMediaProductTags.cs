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
    public class ShadowIGMediaProductTags : APINode
    {
        [JsonProperty("image_url")]
        public string? ImageUrl { get; set; }

        [JsonProperty("is_checkout")]
        public bool? IsCheckout { get; set; }

        [JsonProperty("merchant_id")]
        public long? MerchantId { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("price_string")]
        public string? PriceString { get; set; }

        [JsonProperty("product_id")]
        public long? ProductId { get; set; }

        [JsonProperty("review_status")]
        public string? ReviewStatus { get; set; }

        [JsonProperty("stripped_price_string")]
        public string? StrippedPriceString { get; set; }

        [JsonProperty("stripped_sale_price_string")]
        public string? StrippedSalePriceString { get; set; }

        [JsonProperty("x")]
        public double? X { get; set; }

        [JsonProperty("y")]
        public double? Y { get; set; }

        public ShadowIGMediaProductTags()
        {
        }

    }
}
