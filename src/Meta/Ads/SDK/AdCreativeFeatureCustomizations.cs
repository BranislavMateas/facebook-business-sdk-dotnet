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
    public class AdCreativeFeatureCustomizations : APINode
    {
        [JsonProperty("aspect_ratio_config")]
        public Object? AspectRatioConfig { get; set; }

        [JsonProperty("background_color")]
        public string? BackgroundColor { get; set; }

        [JsonProperty("catalog_feed_tag_name")]
        public string? CatalogFeedTagName { get; set; }

        [JsonProperty("font_name")]
        public string? FontName { get; set; }

        [JsonProperty("image_crop_style")]
        public string? ImageCropStyle { get; set; }

        [JsonProperty("pe_carousel")]
        public Object? PeCarousel { get; set; }

        [JsonProperty("showcase_card_display")]
        public string? ShowcaseCardDisplay { get; set; }

        [JsonProperty("text_extraction")]
        public Object? TextExtraction { get; set; }

        [JsonProperty("text_style")]
        public string? TextStyle { get; set; }

        public AdCreativeFeatureCustomizations()
        {
        }

    }
}
