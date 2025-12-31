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
    public class TargetingGeoLocationCustomLocation : APINode
    {
        [JsonProperty("address_string")]
        public string? AddressString { get; set; }

        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("country_group")]
        public string? CountryGroup { get; set; }

        [JsonProperty("custom_type")]
        public string? CustomType { get; set; }

        [JsonProperty("distance_unit")]
        public string? DistanceUnit { get; set; }

        [JsonProperty("key")]
        public string? Key { get; set; }

        [JsonProperty("latitude")]
        public double? Latitude { get; set; }

        [JsonProperty("longitude")]
        public double? Longitude { get; set; }

        [JsonProperty("max_population")]
        public long? MaxPopulation { get; set; }

        [JsonProperty("min_population")]
        public long? MinPopulation { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("primary_city_id")]
        public long? PrimaryCityId { get; set; }

        [JsonProperty("radius")]
        public double? Radius { get; set; }

        [JsonProperty("region_id")]
        public long? RegionId { get; set; }

        public TargetingGeoLocationCustomLocation()
        {
        }

    }
}
