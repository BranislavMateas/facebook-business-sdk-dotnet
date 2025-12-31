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
    public class IGMediaForIGOnlyAPI : APINode
    {
        [JsonProperty("alt_text")]
        public string? AltText { get; set; }

        [JsonProperty("caption")]
        public string? Caption { get; set; }

        [JsonProperty("comments_count")]
        public long? CommentsCount { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_comment_enabled")]
        public bool? IsCommentEnabled { get; set; }

        [JsonProperty("is_shared_to_feed")]
        public bool? IsSharedToFeed { get; set; }

        [JsonProperty("like_count")]
        public long? LikeCount { get; set; }

        [JsonProperty("media_product_type")]
        public string? MediaProductType { get; set; }

        [JsonProperty("media_type")]
        public string? MediaType { get; set; }

        [JsonProperty("media_url")]
        public string? MediaUrl { get; set; }

        [JsonProperty("owner")]
        public User? Owner { get; set; }

        [JsonProperty("permalink")]
        public string? Permalink { get; set; }

        [JsonProperty("shortcode")]
        public string? Shortcode { get; set; }

        [JsonProperty("thumbnail_url")]
        public string? ThumbnailUrl { get; set; }

        [JsonProperty("timestamp")]
        public string? Timestamp { get; set; }

        [JsonProperty("username")]
        public string? Username { get; set; }

        public IGMediaForIGOnlyAPI()
        {
        }

        public IGMediaForIGOnlyAPI(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
