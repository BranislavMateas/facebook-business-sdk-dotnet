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
    public class VideoList : APINode
    {
        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("last_modified")]
        public string? LastModified { get; set; }

        [JsonProperty("owner")]
        public Object? Owner { get; set; }

        [JsonProperty("season_number")]
        public long? SeasonNumber { get; set; }

        [JsonProperty("thumbnail")]
        public string? Thumbnail { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("videos_count")]
        public long? VideosCount { get; set; }

        public VideoList()
        {
        }

        public VideoList(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
