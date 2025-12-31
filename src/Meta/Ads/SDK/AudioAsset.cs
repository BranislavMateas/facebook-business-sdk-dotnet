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
    public class AudioAsset : APINode
    {
        [JsonProperty("all_ddex_featured_artists")]
        public string? AllDdexFeaturedArtists { get; set; }

        [JsonProperty("all_ddex_main_artists")]
        public string? AllDdexMainArtists { get; set; }

        [JsonProperty("audio_cluster_id")]
        public string? AudioClusterId { get; set; }

        [JsonProperty("cover_image_source")]
        public string? CoverImageSource { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("display_artist")]
        public string? DisplayArtist { get; set; }

        [JsonProperty("download_hd_url")]
        public string? DownloadHdUrl { get; set; }

        [JsonProperty("download_sd_url")]
        public string? DownloadSdUrl { get; set; }

        [JsonProperty("duration_in_ms")]
        public long? DurationInMs { get; set; }

        [JsonProperty("freeform_genre")]
        public string? FreeformGenre { get; set; }

        [JsonProperty("grid")]
        public string? Grid { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_test")]
        public bool? IsTest { get; set; }

        [JsonProperty("original_release_date")]
        public string? OriginalReleaseDate { get; set; }

        [JsonProperty("owner")]
        public Page? Owner { get; set; }

        [JsonProperty("parental_warning_type")]
        public string? ParentalWarningType { get; set; }

        [JsonProperty("subtitle")]
        public string? Subtitle { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("title_with_featured_artists")]
        public string? TitleWithFeaturedArtists { get; set; }

        [JsonProperty("upc")]
        public string? Upc { get; set; }

        public AudioAsset()
        {
        }

        public AudioAsset(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
