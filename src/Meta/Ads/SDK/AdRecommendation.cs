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
    public class AdRecommendation : APINode
    {
        [JsonProperty("blame_field")]
        public string? BlameField { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("confidence")]
        public Confidence? Confidence { get; set; }

        [JsonProperty("importance")]
        public Importance? Importance { get; set; }

        [JsonProperty("message")]
        public string? Message { get; set; }

        [JsonProperty("recommendation_data")]
        public AdRecommendationData? RecommendationData { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("value")]
        public string? Value { get; set; }

        public AdRecommendation()
        {
        }

        public class Confidence
        {
            public const string High = "HIGH";
            public const string Low = "LOW";
            public const string Medium = "MEDIUM";
        }

        public class Importance
        {
            public const string High = "HIGH";
            public const string Low = "LOW";
            public const string Medium = "MEDIUM";
        }

    }
}
