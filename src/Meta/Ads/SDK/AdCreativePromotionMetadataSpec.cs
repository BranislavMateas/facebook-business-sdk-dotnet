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
    public class AdCreativePromotionMetadataSpec : APINode
    {
        [JsonProperty("end_date")]
        public long? EndDate { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("promotion_source")]
        public string? PromotionSource { get; set; }

        [JsonProperty("promotion_type")]
        public string? PromotionType { get; set; }

        [JsonProperty("promotion_value")]
        public double? PromotionValue { get; set; }

        [JsonProperty("required_code")]
        public string? RequiredCode { get; set; }

        [JsonProperty("start_date")]
        public long? StartDate { get; set; }

        public AdCreativePromotionMetadataSpec()
        {
        }

    }
}
