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
    public class AdsTargetingInsights : APINode
    {
        [JsonProperty("audience_size")]
        public long? AudienceSize { get; set; }

        [JsonProperty("clicks")]
        public long? Clicks { get; set; }

        [JsonProperty("conversion_cost")]
        public double? ConversionCost { get; set; }

        [JsonProperty("conversions")]
        public long? Conversions { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("impressions")]
        public string? Impressions { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("revenue")]
        public double? Revenue { get; set; }

        [JsonProperty("spend")]
        public double? Spend { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        public AdsTargetingInsights()
        {
        }

    }
}
