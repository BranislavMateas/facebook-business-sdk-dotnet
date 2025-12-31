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
    public class AdSavedLocation : APINode
    {
        [JsonProperty("cities")]
        public List<TargetingGeoLocationCity>? Cities { get; set; }

        [JsonProperty("countries")]
        public List<string>? Countries { get; set; }

        [JsonProperty("country_groups")]
        public List<string>? CountryGroups { get; set; }

        [JsonProperty("custom_locations")]
        public List<TargetingGeoLocationCustomLocation>? CustomLocations { get; set; }

        [JsonProperty("geo_markets")]
        public List<TargetingGeoLocationMarket>? GeoMarkets { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("location_sentences")]
        public List<string>? LocationSentences { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("regions")]
        public List<TargetingGeoLocationRegion>? Regions { get; set; }

        [JsonProperty("zips")]
        public List<TargetingGeoLocationZip>? Zips { get; set; }

        public AdSavedLocation()
        {
        }

        public AdSavedLocation(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
