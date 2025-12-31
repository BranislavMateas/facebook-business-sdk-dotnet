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
    public class MediaCopyrightAttribution : APINode
    {
        [JsonProperty("attribution_ig_target_id")]
        public string? AttributionIgTargetId { get; set; }

        [JsonProperty("attribution_target_email_address")]
        public string? AttributionTargetEmailAddress { get; set; }

        [JsonProperty("attribution_target_id")]
        public string? AttributionTargetId { get; set; }

        [JsonProperty("attribution_target_name")]
        public string? AttributionTargetName { get; set; }

        [JsonProperty("attribution_type")]
        public string? AttributionType { get; set; }

        [JsonProperty("attribution_uri")]
        public string? AttributionUri { get; set; }

        [JsonProperty("copyright_count")]
        public long? CopyrightCount { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("creator")]
        public Profile? Creator { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_enabled")]
        public bool? IsEnabled { get; set; }

        [JsonProperty("link_title")]
        public string? LinkTitle { get; set; }

        [JsonProperty("match_count")]
        public long? MatchCount { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        public MediaCopyrightAttribution()
        {
        }

        public MediaCopyrightAttribution(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
