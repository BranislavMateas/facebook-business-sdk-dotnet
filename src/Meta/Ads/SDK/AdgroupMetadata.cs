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
    public class AdgroupMetadata : APINode
    {
        [JsonProperty("ad_standard_enhancements_edit_source")]
        public long? AdStandardEnhancementsEditSource { get; set; }

        [JsonProperty("adgroup_creation_source")]
        public string? AdgroupCreationSource { get; set; }

        [JsonProperty("adgroup_edit_source")]
        public string? AdgroupEditSource { get; set; }

        [JsonProperty("adgroup_media_source")]
        public string? AdgroupMediaSource { get; set; }

        [JsonProperty("carousel_style")]
        public string? CarouselStyle { get; set; }

        [JsonProperty("carousel_with_static_card_style")]
        public string? CarouselWithStaticCardStyle { get; set; }

        public AdgroupMetadata()
        {
        }

    }
}
