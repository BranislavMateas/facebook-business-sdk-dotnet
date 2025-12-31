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
    public class IGComment : APINode
    {
        [JsonProperty("from")]
        public IGCommentFromUser? From { get; set; }

        [JsonProperty("hidden")]
        public bool? Hidden { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("legacy_instagram_comment_id")]
        public string? LegacyInstagramCommentId { get; set; }

        [JsonProperty("like_count")]
        public long? LikeCount { get; set; }

        [JsonProperty("media")]
        public IGMedia? Media { get; set; }

        [JsonProperty("parent_id")]
        public string? ParentId { get; set; }

        [JsonProperty("text")]
        public string? Text { get; set; }

        [JsonProperty("timestamp")]
        public string? Timestamp { get; set; }

        [JsonProperty("user")]
        public IGUser? User { get; set; }

        [JsonProperty("username")]
        public string? Username { get; set; }

        public IGComment()
        {
        }

        public IGComment(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
