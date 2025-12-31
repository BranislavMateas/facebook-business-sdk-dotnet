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
    public class AdCreativeObjectStorySpec : APINode
    {
        [JsonProperty("instagram_user_id")]
        public string? InstagramUserId { get; set; }

        [JsonProperty("link_data")]
        public AdCreativeLinkData? LinkData { get; set; }

        [JsonProperty("page_id")]
        public string? PageId { get; set; }

        [JsonProperty("photo_data")]
        public AdCreativePhotoData? PhotoData { get; set; }

        [JsonProperty("product_data")]
        public List<AdCreativeProductData>? ProductData { get; set; }

        [JsonProperty("template_data")]
        public AdCreativeLinkData? TemplateData { get; set; }

        [JsonProperty("text_data")]
        public AdCreativeTextData? TextData { get; set; }

        [JsonProperty("video_data")]
        public AdCreativeVideoData? VideoData { get; set; }

        public AdCreativeObjectStorySpec()
        {
        }

    }
}
