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
    public class ProductItemLocalInfo : APINode
    {
        [JsonProperty("availability_circle_origin")]
        public ProductItemLocalInfoLatLongShape? AvailabilityCircleOrigin { get; set; }

        [JsonProperty("availability_circle_radius")]
        public double? AvailabilityCircleRadius { get; set; }

        [JsonProperty("availability_circle_radius_unit")]
        public string? AvailabilityCircleRadiusUnit { get; set; }

        [JsonProperty("availability_polygon_coordinates")]
        public List<ProductItemLocalInfoLatLongShape>? AvailabilityPolygonCoordinates { get; set; }

        [JsonProperty("availability_postal_codes")]
        public List<string>? AvailabilityPostalCodes { get; set; }

        [JsonProperty("availability_source")]
        public string? AvailabilitySource { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("inferred_circle_origin")]
        public ProductItemLocalInfoLatLongShape? InferredCircleOrigin { get; set; }

        [JsonProperty("inferred_circle_radius")]
        public double? InferredCircleRadius { get; set; }

        public ProductItemLocalInfo()
        {
        }

        public ProductItemLocalInfo(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
