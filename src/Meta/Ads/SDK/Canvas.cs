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
    public class Canvas : APINode
    {
        [JsonProperty("background_color")]
        public string? BackgroundColor { get; set; }

        [JsonProperty("body_elements")]
        public List<Object>? BodyElements { get; set; }

        [JsonProperty("business_id")]
        public string? BusinessId { get; set; }

        [JsonProperty("canvas_link")]
        public string? CanvasLink { get; set; }

        [JsonProperty("collection_hero_image")]
        public Photo? CollectionHeroImage { get; set; }

        [JsonProperty("collection_hero_video")]
        public AdVideo? CollectionHeroVideo { get; set; }

        [JsonProperty("collection_thumbnails")]
        public List<CanvasCollectionThumbnail>? CollectionThumbnails { get; set; }

        [JsonProperty("dynamic_setting")]
        public CanvasDynamicSetting? DynamicSetting { get; set; }

        [JsonProperty("element_payload")]
        public string? ElementPayload { get; set; }

        [JsonProperty("elements")]
        public List<RichMediaElement>? Elements { get; set; }

        [JsonProperty("fb_body_elements")]
        public List<Object>? FbBodyElements { get; set; }

        [JsonProperty("hero_asset_facebook_post_id")]
        public string? HeroAssetFacebookPostId { get; set; }

        [JsonProperty("hero_asset_instagram_media_id")]
        public string? HeroAssetInstagramMediaId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_hidden")]
        public bool? IsHidden { get; set; }

        [JsonProperty("is_published")]
        public bool? IsPublished { get; set; }

        [JsonProperty("last_editor")]
        public User? LastEditor { get; set; }

        [JsonProperty("linked_documents")]
        public List<Canvas>? LinkedDocuments { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("owner")]
        public Page? Owner { get; set; }

        [JsonProperty("property_list")]
        public List<string>? PropertyList { get; set; }

        [JsonProperty("source_template")]
        public CanvasTemplate? SourceTemplate { get; set; }

        [JsonProperty("store_url")]
        public string? StoreUrl { get; set; }

        [JsonProperty("style_list")]
        public List<string>? StyleList { get; set; }

        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }

        [JsonProperty("ui_property_list")]
        public List<string>? UiPropertyList { get; set; }

        [JsonProperty("unused_body_elements")]
        public List<Object>? UnusedBodyElements { get; set; }

        [JsonProperty("update_time")]
        public long? UpdateTime { get; set; }

        [JsonProperty("use_retailer_item_ids")]
        public bool? UseRetailerItemIds { get; set; }

        public Canvas()
        {
        }

        public Canvas(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
