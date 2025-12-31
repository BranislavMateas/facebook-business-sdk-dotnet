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
    public class Engagement : APINode
    {
        [JsonProperty("count")]
        public long? Count { get; set; }

        [JsonProperty("count_string")]
        public string? CountString { get; set; }

        [JsonProperty("count_string_with_like")]
        public string? CountStringWithLike { get; set; }

        [JsonProperty("count_string_without_like")]
        public string? CountStringWithoutLike { get; set; }

        [JsonProperty("social_sentence")]
        public string? SocialSentence { get; set; }

        [JsonProperty("social_sentence_with_like")]
        public string? SocialSentenceWithLike { get; set; }

        [JsonProperty("social_sentence_without_like")]
        public string? SocialSentenceWithoutLike { get; set; }

        public Engagement()
        {
        }

    }
}
