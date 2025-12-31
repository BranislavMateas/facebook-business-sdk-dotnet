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
    public class SalesRightsInventoryManagement : APINode
    {
        [JsonProperty("available_impressions")]
        public long? AvailableImpressions { get; set; }

        [JsonProperty("booked_impressions")]
        public long? BookedImpressions { get; set; }

        [JsonProperty("overbooked_impressions")]
        public long? OverbookedImpressions { get; set; }

        [JsonProperty("supported_countries")]
        public List<string>? SupportedCountries { get; set; }

        [JsonProperty("total_impressions")]
        public long? TotalImpressions { get; set; }

        [JsonProperty("unavailable_impressions")]
        public long? UnavailableImpressions { get; set; }

        [JsonProperty("warning_messages")]
        public List<string>? WarningMessages { get; set; }

        public SalesRightsInventoryManagement()
        {
        }

    }
}
