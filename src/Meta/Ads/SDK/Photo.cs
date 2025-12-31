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
    public class Photo : APINode
    {
        [JsonProperty("album")]
        public Album? Album { get; set; }

        [JsonProperty("alt_text")]
        public string? AltText { get; set; }

        [JsonProperty("alt_text_custom")]
        public string? AltTextCustom { get; set; }

        [JsonProperty("backdated_time")]
        public string? BackdatedTime { get; set; }

        [JsonProperty("backdated_time_granularity")]
        public string? BackdatedTimeGranularity { get; set; }

        [JsonProperty("can_backdate")]
        public bool? CanBackdate { get; set; }

        [JsonProperty("can_delete")]
        public bool? CanDelete { get; set; }

        [JsonProperty("can_tag")]
        public bool? CanTag { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("event")]
        public Event? Event { get; set; }

        [JsonProperty("from")]
        public Object? From { get; set; }

        [JsonProperty("height")]
        public long? Height { get; set; }

        [JsonProperty("icon")]
        public string? Icon { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("images")]
        public List<PlatformImageSource>? Images { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("name_tags")]
        public List<EntityAtTextRange>? NameTags { get; set; }

        [JsonProperty("page_story_id")]
        public string? PageStoryId { get; set; }

        [JsonProperty("picture")]
        public string? Picture { get; set; }

        [JsonProperty("place")]
        public Place? Place { get; set; }

        [JsonProperty("position")]
        public long? Position { get; set; }

        [JsonProperty("source")]
        public string? Source { get; set; }

        [JsonProperty("target")]
        public Profile? Target { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("webp_images")]
        public List<PlatformImageSource>? WebpImages { get; set; }

        [JsonProperty("width")]
        public long? Width { get; set; }

        public Photo()
        {
        }

        public Photo(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class BackdatedTimeGranularity
        {
            public const string Day = "day";
            public const string Hour = "hour";
            public const string Min = "min";
            public const string Month = "month";
            public const string None = "none";
            public const string Year = "year";
        }

        public class UnpublishedContentType
        {
            public const string AdsPost = "ADS_POST";
            public const string Draft = "DRAFT";
            public const string InlineCreated = "INLINE_CREATED";
            public const string Published = "PUBLISHED";
            public const string ReviewableBrandedContent = "REVIEWABLE_BRANDED_CONTENT";
            public const string Scheduled = "SCHEDULED";
            public const string ScheduledRecurring = "SCHEDULED_RECURRING";
        }

        public class Type
        {
            public const string Profile = "profile";
            public const string Tagged = "tagged";
            public const string Uploaded = "uploaded";
        }

    }
}
