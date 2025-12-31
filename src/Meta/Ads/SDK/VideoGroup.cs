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
    public class VideoGroup : APINode
    {
        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("disable_reason")]
        public string? DisableReason { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ig_profile_ids")]
        public List<string>? IgProfileIds { get; set; }

        [JsonProperty("is_disabled")]
        public bool? IsDisabled { get; set; }

        [JsonProperty("is_fb_video_group")]
        public bool? IsFbVideoGroup { get; set; }

        [JsonProperty("last_used_time")]
        public string? LastUsedTime { get; set; }

        [JsonProperty("length")]
        public double? Length { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("page_id")]
        public string? PageId { get; set; }

        [JsonProperty("page_ids")]
        public List<string>? PageIds { get; set; }

        [JsonProperty("picture")]
        public string? Picture { get; set; }

        [JsonProperty("placements")]
        public List<string>? Placements { get; set; }

        [JsonProperty("video_group_types")]
        public List<string>? VideoGroupTypes { get; set; }

        [JsonProperty("videos")]
        public List<string>? Videos { get; set; }

        [JsonProperty("views")]
        public long? Views { get; set; }

        public VideoGroup()
        {
        }

    }
}
