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
    public class AdAssetCustomizationRuleCustomizationSpec : APINode
    {
        [JsonProperty("age_max")]
        public long? AgeMax { get; set; }

        [JsonProperty("age_min")]
        public long? AgeMin { get; set; }

        [JsonProperty("audience_network_positions")]
        public List<string>? AudienceNetworkPositions { get; set; }

        [JsonProperty("device_platforms")]
        public List<DevicePlatforms>? DevicePlatforms { get; set; }

        [JsonProperty("facebook_positions")]
        public List<string>? FacebookPositions { get; set; }

        [JsonProperty("geo_locations")]
        public TargetingGeoLocation? GeoLocations { get; set; }

        [JsonProperty("instagram_positions")]
        public List<string>? InstagramPositions { get; set; }

        [JsonProperty("locales")]
        public List<long>? Locales { get; set; }

        [JsonProperty("messenger_positions")]
        public List<string>? MessengerPositions { get; set; }

        [JsonProperty("publisher_platforms")]
        public List<string>? PublisherPlatforms { get; set; }

        [JsonProperty("threads_positions")]
        public List<string>? ThreadsPositions { get; set; }

        public AdAssetCustomizationRuleCustomizationSpec()
        {
        }

        public class DevicePlatforms
        {
            public const string Desktop = "desktop";
            public const string Mobile = "mobile";
        }

    }
}
