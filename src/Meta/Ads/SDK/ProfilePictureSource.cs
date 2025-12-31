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
    public class ProfilePictureSource : APINode
    {
        [JsonProperty("bottom")]
        public long? Bottom { get; set; }

        [JsonProperty("cache_key")]
        public string? CacheKey { get; set; }

        [JsonProperty("height")]
        public long? Height { get; set; }

        [JsonProperty("is_silhouette")]
        public bool? IsSilhouette { get; set; }

        [JsonProperty("left")]
        public long? Left { get; set; }

        [JsonProperty("right")]
        public long? Right { get; set; }

        [JsonProperty("top")]
        public long? Top { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("width")]
        public long? Width { get; set; }

        public ProfilePictureSource()
        {
        }

        public class Type
        {
            public const string Album = "album";
            public const string Small = "small";
            public const string Thumbnail = "thumbnail";
        }

    }
}
