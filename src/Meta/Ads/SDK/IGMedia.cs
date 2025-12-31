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
    public class IGMedia : APINode
    {
        [JsonProperty("alt_text")]
        public string? AltText { get; set; }

        [JsonProperty("boost_eligibility_info")]
        public IGMediaBoostEligibilityInfo? BoostEligibilityInfo { get; set; }

        [JsonProperty("caption")]
        public string? Caption { get; set; }

        [JsonProperty("comments_count")]
        public long? CommentsCount { get; set; }

        [JsonProperty("copyright_check_information")]
        public IGVideoCopyrightCheckMatchesInformation? CopyrightCheckInformation { get; set; }

        [JsonProperty("has_poll")]
        public bool? HasPoll { get; set; }

        [JsonProperty("has_slider")]
        public bool? HasSlider { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ig_id")]
        public string? IgId { get; set; }

        [JsonProperty("is_comment_enabled")]
        public bool? IsCommentEnabled { get; set; }

        [JsonProperty("is_shared_to_feed")]
        public bool? IsSharedToFeed { get; set; }

        [JsonProperty("legacy_instagram_media_id")]
        public string? LegacyInstagramMediaId { get; set; }

        [JsonProperty("like_count")]
        public long? LikeCount { get; set; }

        [JsonProperty("media_product_type")]
        public string? MediaProductType { get; set; }

        [JsonProperty("media_type")]
        public string? MediaType { get; set; }

        [JsonProperty("media_url")]
        public string? MediaUrl { get; set; }

        [JsonProperty("owner")]
        public IGUser? Owner { get; set; }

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

        [JsonProperty("video_title")]
        public string? VideoTitle { get; set; }

        [JsonProperty("view_count")]
        public long? ViewCount { get; set; }

        public IGMedia()
        {
        }

        public IGMedia(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class BoostableMediaCallsite
        {
            public const string AdsManagerL1EditorDynamicAdsWithExistingPost = "ADS_MANAGER_L1_EDITOR_DYNAMIC_ADS_WITH_EXISTING_POST";
            public const string PaHubCatalogIngestionCreatorAsset = "PA_HUB_CATALOG_INGESTION_CREATOR_ASSET";
        }

    }
}
