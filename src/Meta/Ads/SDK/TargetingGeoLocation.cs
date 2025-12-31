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
    public class TargetingGeoLocation : APINode
    {
        [JsonProperty("cities")]
        public List<TargetingGeoLocationCity>? Cities { get; set; }

        [JsonProperty("countries")]
        public List<string>? Countries { get; set; }

        [JsonProperty("country_groups")]
        public List<string>? CountryGroups { get; set; }

        [JsonProperty("custom_locations")]
        public List<TargetingGeoLocationCustomLocation>? CustomLocations { get; set; }

        [JsonProperty("electoral_districts")]
        public List<TargetingGeoLocationElectoralDistrict>? ElectoralDistricts { get; set; }

        [JsonProperty("geo_markets")]
        public List<TargetingGeoLocationMarket>? GeoMarkets { get; set; }

        [JsonProperty("large_geo_areas")]
        public List<TargetingGeoLocationGeoEntities>? LargeGeoAreas { get; set; }

        [JsonProperty("location_cluster_ids")]
        public List<TargetingGeoLocationLocationCluster>? LocationClusterIds { get; set; }

        [JsonProperty("location_types")]
        public List<string>? LocationTypes { get; set; }

        [JsonProperty("medium_geo_areas")]
        public List<TargetingGeoLocationGeoEntities>? MediumGeoAreas { get; set; }

        [JsonProperty("metro_areas")]
        public List<TargetingGeoLocationGeoEntities>? MetroAreas { get; set; }

        [JsonProperty("neighborhoods")]
        public List<TargetingGeoLocationGeoEntities>? Neighborhoods { get; set; }

        [JsonProperty("places")]
        public List<TargetingGeoLocationPlace>? Places { get; set; }

        [JsonProperty("political_districts")]
        public List<TargetingGeoLocationPoliticalDistrict>? PoliticalDistricts { get; set; }

        [JsonProperty("regions")]
        public List<TargetingGeoLocationRegion>? Regions { get; set; }

        [JsonProperty("small_geo_areas")]
        public List<TargetingGeoLocationGeoEntities>? SmallGeoAreas { get; set; }

        [JsonProperty("subcities")]
        public List<TargetingGeoLocationGeoEntities>? Subcities { get; set; }

        [JsonProperty("subneighborhoods")]
        public List<TargetingGeoLocationGeoEntities>? Subneighborhoods { get; set; }

        [JsonProperty("zips")]
        public List<TargetingGeoLocationZip>? Zips { get; set; }

        public TargetingGeoLocation()
        {
        }

    }
}
