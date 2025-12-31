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
    public class AdsPixelRawFiresResult : APINode
    {
        [JsonProperty("data_json")]
        public string? DataJson { get; set; }

        [JsonProperty("device_type")]
        public string? DeviceType { get; set; }

        [JsonProperty("event")]
        public string? Event { get; set; }

        [JsonProperty("event_detection_method")]
        public string? EventDetectionMethod { get; set; }

        [JsonProperty("event_src")]
        public string? EventSrc { get; set; }

        [JsonProperty("placed_url")]
        public string? PlacedUrl { get; set; }

        [JsonProperty("timestamp")]
        public string? Timestamp { get; set; }

        [JsonProperty("user_pii_keys")]
        public string? UserPiiKeys { get; set; }

        public AdsPixelRawFiresResult()
        {
        }

    }
}
