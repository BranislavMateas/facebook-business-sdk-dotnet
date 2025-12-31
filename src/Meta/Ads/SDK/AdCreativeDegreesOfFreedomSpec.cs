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
    public class AdCreativeDegreesOfFreedomSpec : APINode
    {
        [JsonProperty("ad_handle_type")]
        public string? AdHandleType { get; set; }

        [JsonProperty("creative_features_spec")]
        public AdCreativeFeaturesSpec? CreativeFeaturesSpec { get; set; }

        [JsonProperty("degrees_of_freedom_type")]
        public string? DegreesOfFreedomType { get; set; }

        [JsonProperty("image_transformation_types")]
        public List<string>? ImageTransformationTypes { get; set; }

        [JsonProperty("multi_media_transformation_type")]
        public string? MultiMediaTransformationType { get; set; }

        [JsonProperty("stories_transformation_types")]
        public List<string>? StoriesTransformationTypes { get; set; }

        [JsonProperty("text_transformation_types")]
        public List<string>? TextTransformationTypes { get; set; }

        [JsonProperty("video_transformation_types")]
        public List<string>? VideoTransformationTypes { get; set; }

        public AdCreativeDegreesOfFreedomSpec()
        {
        }

    }
}
