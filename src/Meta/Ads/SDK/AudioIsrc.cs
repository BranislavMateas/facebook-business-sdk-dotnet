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
    public class AudioIsrc : APINode
    {
        [JsonProperty("all_kg_featured_artists")]
        public string? AllKgFeaturedArtists { get; set; }

        [JsonProperty("all_kg_main_artists")]
        public string? AllKgMainArtists { get; set; }

        [JsonProperty("artist_profile_picture_url")]
        public string? ArtistProfilePictureUrl { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("isrc")]
        public string? Isrc { get; set; }

        [JsonProperty("publishing_rights_data")]
        public Object? PublishingRightsData { get; set; }

        [JsonProperty("top_searchable_artist_id")]
        public string? TopSearchableArtistId { get; set; }

        [JsonProperty("top_searchable_artist_name")]
        public string? TopSearchableArtistName { get; set; }

        [JsonProperty("top_searchable_artist_profile_pic_url")]
        public string? TopSearchableArtistProfilePicUrl { get; set; }

        public AudioIsrc()
        {
        }

        public AudioIsrc(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
