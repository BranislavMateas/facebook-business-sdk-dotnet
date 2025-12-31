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
    public class TrackingAndConversionWithDefaults : APINode
    {
        [JsonProperty("custom_conversion")]
        public List<Object>? CustomConversion { get; set; }

        [JsonProperty("custom_tracking")]
        public List<Object>? CustomTracking { get; set; }

        [JsonProperty("default_conversion")]
        public List<Object>? DefaultConversion { get; set; }

        [JsonProperty("default_tracking")]
        public List<Object>? DefaultTracking { get; set; }

        public TrackingAndConversionWithDefaults()
        {
        }

    }
}
