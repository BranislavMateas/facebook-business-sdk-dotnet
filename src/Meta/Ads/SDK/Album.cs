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
    public class Album : APINode
    {
        [JsonProperty("backdated_time")]
        public string? BackdatedTime { get; set; }

        [JsonProperty("backdated_time_granularity")]
        public string? BackdatedTimeGranularity { get; set; }

        [JsonProperty("can_backdate")]
        public bool? CanBackdate { get; set; }

        [JsonProperty("can_upload")]
        public bool? CanUpload { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }

        [JsonProperty("cover_photo")]
        public Photo? CoverPhoto { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("edit_link")]
        public string? EditLink { get; set; }

        [JsonProperty("event")]
        public Event? Event { get; set; }

        [JsonProperty("from")]
        public Object? From { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_user_facing")]
        public bool? IsUserFacing { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("location")]
        public string? Location { get; set; }

        [JsonProperty("modified_major")]
        public string? ModifiedMajor { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("photo_count")]
        public long? PhotoCount { get; set; }

        [JsonProperty("place")]
        public Place? Place { get; set; }

        [JsonProperty("privacy")]
        public string? Privacy { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("video_count")]
        public long? VideoCount { get; set; }

        public Album()
        {
        }

        public Album(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
