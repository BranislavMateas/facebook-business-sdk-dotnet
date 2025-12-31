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
    public class CopyrightReferenceContainer : APINode
    {
        [JsonProperty("content_type")]
        public string? ContentType { get; set; }

        [JsonProperty("copyright_creation_time")]
        public string? CopyrightCreationTime { get; set; }

        [JsonProperty("download_hd_url")]
        public string? DownloadHdUrl { get; set; }

        [JsonProperty("duration_in_sec")]
        public double? DurationInSec { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("iswc")]
        public string? Iswc { get; set; }

        [JsonProperty("metadata")]
        public Object? Metadata { get; set; }

        [JsonProperty("playable_video_uri")]
        public string? PlayableVideoUri { get; set; }

        [JsonProperty("published_time")]
        public string? PublishedTime { get; set; }

        [JsonProperty("thumbnail_url")]
        public string? ThumbnailUrl { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("universal_content_id")]
        public string? UniversalContentId { get; set; }

        [JsonProperty("writer_names")]
        public List<string>? WriterNames { get; set; }

        public CopyrightReferenceContainer()
        {
        }

    }
}
