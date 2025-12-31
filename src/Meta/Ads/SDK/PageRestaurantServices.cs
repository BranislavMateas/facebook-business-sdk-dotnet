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
    public class PageRestaurantServices : APINode
    {
        [JsonProperty("catering")]
        public bool? Catering { get; set; }

        [JsonProperty("delivery")]
        public bool? Delivery { get; set; }

        [JsonProperty("groups")]
        public bool? Groups { get; set; }

        [JsonProperty("kids")]
        public bool? Kids { get; set; }

        [JsonProperty("outdoor")]
        public bool? Outdoor { get; set; }

        [JsonProperty("pickup")]
        public bool? Pickup { get; set; }

        [JsonProperty("reserve")]
        public bool? Reserve { get; set; }

        [JsonProperty("takeout")]
        public bool? Takeout { get; set; }

        [JsonProperty("waiter")]
        public bool? Waiter { get; set; }

        [JsonProperty("walkins")]
        public bool? Walkins { get; set; }

        public PageRestaurantServices()
        {
        }

    }
}
