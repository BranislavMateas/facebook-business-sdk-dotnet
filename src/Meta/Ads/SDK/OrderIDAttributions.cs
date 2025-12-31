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
    public class OrderIDAttributions : APINode
    {
        [JsonProperty("app_id")]
        public string? AppId { get; set; }

        [JsonProperty("attribution_type")]
        public string? AttributionType { get; set; }

        [JsonProperty("attributions")]
        public List<Object>? Attributions { get; set; }

        [JsonProperty("conversion_device")]
        public string? ConversionDevice { get; set; }

        [JsonProperty("dataset_id")]
        public string? DatasetId { get; set; }

        [JsonProperty("holdout_status")]
        public List<Object>? HoldoutStatus { get; set; }

        [JsonProperty("order_id")]
        public string? OrderId { get; set; }

        [JsonProperty("order_timestamp")]
        public string? OrderTimestamp { get; set; }

        [JsonProperty("pixel_id")]
        public string? PixelId { get; set; }

        public OrderIDAttributions()
        {
        }

    }
}
