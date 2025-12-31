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
    public class Recommendation : APINode
    {
        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("has_rating")]
        public bool? HasRating { get; set; }

        [JsonProperty("has_review")]
        public bool? HasReview { get; set; }

        [JsonProperty("open_graph_story")]
        public Object? OpenGraphStory { get; set; }

        [JsonProperty("rating")]
        public long? Rating { get; set; }

        [JsonProperty("recommendation_type")]
        public string? RecommendationType { get; set; }

        [JsonProperty("review_text")]
        public string? ReviewText { get; set; }

        [JsonProperty("reviewer")]
        public User? Reviewer { get; set; }

        public Recommendation()
        {
        }

    }
}
