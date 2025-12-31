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
    public class AdCreativeLinkDataChildAttachment : APINode
    {
        [JsonProperty("android_url")]
        public string? AndroidUrl { get; set; }

        [JsonProperty("call_to_action")]
        public AdCreativeLinkDataCallToAction? CallToAction { get; set; }

        [JsonProperty("caption")]
        public string? Caption { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("ig_media_id")]
        public string? IgMediaId { get; set; }

        [JsonProperty("image_crops")]
        public AdsImageCrops? ImageCrops { get; set; }

        [JsonProperty("image_hash")]
        public string? ImageHash { get; set; }

        [JsonProperty("ios_url")]
        public string? IosUrl { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("marketing_message_buttons")]
        public List<Object>? MarketingMessageButtons { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("picture")]
        public string? Picture { get; set; }

        [JsonProperty("place_data")]
        public AdCreativePlaceData? PlaceData { get; set; }

        [JsonProperty("static_card")]
        public bool? StaticCard { get; set; }

        [JsonProperty("video_id")]
        public string? VideoId { get; set; }

        public AdCreativeLinkDataChildAttachment()
        {
        }

    }
}
