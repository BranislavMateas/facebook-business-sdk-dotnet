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
    public class AudioCopyright : APINode
    {
        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("displayed_matches_count")]
        public long? DisplayedMatchesCount { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("in_conflict")]
        public bool? InConflict { get; set; }

        [JsonProperty("isrc")]
        public string? Isrc { get; set; }

        [JsonProperty("match_rule")]
        public VideoCopyrightRule? MatchRule { get; set; }

        [JsonProperty("ownership_countries")]
        public List<string>? OwnershipCountries { get; set; }

        [JsonProperty("ownership_details")]
        public List<Dictionary<string, Object>>? OwnershipDetails { get; set; }

        [JsonProperty("reference_file_status")]
        public string? ReferenceFileStatus { get; set; }

        [JsonProperty("ridge_monitoring_status")]
        public string? RidgeMonitoringStatus { get; set; }

        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }

        [JsonProperty("update_time")]
        public string? UpdateTime { get; set; }

        [JsonProperty("whitelisted_fb_users")]
        public List<Object>? WhitelistedFbUsers { get; set; }

        [JsonProperty("whitelisted_ig_users")]
        public List<string>? WhitelistedIgUsers { get; set; }

        public AudioCopyright()
        {
        }

        public AudioCopyright(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
