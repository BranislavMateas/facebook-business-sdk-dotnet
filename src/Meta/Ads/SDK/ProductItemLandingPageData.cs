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
    public class ProductItemLandingPageData : APINode
    {
        [JsonProperty("availability")]
        public Availability? Availability { get; set; }

        public ProductItemLandingPageData()
        {
        }

        public class Availability
        {
            public const string AvailableForOrder = "available for order";
            public const string Discontinued = "discontinued";
            public const string InStock = "in stock";
            public const string MarkAsSold = "mark_as_sold";
            public const string OutOfStock = "out of stock";
            public const string Pending = "pending";
            public const string Preorder = "preorder";
        }

    }
}
