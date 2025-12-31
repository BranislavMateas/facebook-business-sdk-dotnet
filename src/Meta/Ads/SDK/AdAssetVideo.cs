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
    public class AdAssetVideo : APINode
    {
        [JsonProperty("caption_ids")]
        public List<string>? CaptionIds { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("source_image_url")]
        public string? SourceImageUrl { get; set; }

        [JsonProperty("tag")]
        public string? Tag { get; set; }

        [JsonProperty("thumbnail_hash")]
        public string? ThumbnailHash { get; set; }

        [JsonProperty("thumbnail_source")]
        public string? ThumbnailSource { get; set; }

        [JsonProperty("thumbnail_url")]
        public string? ThumbnailUrl { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("url_tags")]
        public string? UrlTags { get; set; }

        [JsonProperty("video_id")]
        public string? VideoId { get; set; }

        [JsonProperty("video_name")]
        public string? VideoName { get; set; }

        public AdAssetVideo()
        {
        }

    }
}
