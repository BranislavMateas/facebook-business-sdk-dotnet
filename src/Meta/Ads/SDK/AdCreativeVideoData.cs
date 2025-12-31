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
    public class AdCreativeVideoData : APINode
    {
        [JsonProperty("additional_image_index")]
        public long? AdditionalImageIndex { get; set; }

        [JsonProperty("branded_content_shared_to_sponsor_status")]
        public string? BrandedContentSharedToSponsorStatus { get; set; }

        [JsonProperty("branded_content_sponsor_page_id")]
        public string? BrandedContentSponsorPageId { get; set; }

        [JsonProperty("call_to_action")]
        public AdCreativeLinkDataCallToAction? CallToAction { get; set; }

        [JsonProperty("collection_thumbnails")]
        public List<AdCreativeCollectionThumbnailInfo>? CollectionThumbnails { get; set; }

        [JsonProperty("customization_rules_spec")]
        public List<AdCustomizationRuleSpec>? CustomizationRulesSpec { get; set; }

        [JsonProperty("image_hash")]
        public string? ImageHash { get; set; }

        [JsonProperty("image_url")]
        public string? ImageUrl { get; set; }

        [JsonProperty("link_description")]
        public string? LinkDescription { get; set; }

        [JsonProperty("message")]
        public string? Message { get; set; }

        [JsonProperty("offer_id")]
        public string? OfferId { get; set; }

        [JsonProperty("page_welcome_message")]
        public string? PageWelcomeMessage { get; set; }

        [JsonProperty("post_click_configuration")]
        public AdCreativePostClickConfiguration? PostClickConfiguration { get; set; }

        [JsonProperty("retailer_item_ids")]
        public List<string>? RetailerItemIds { get; set; }

        [JsonProperty("targeting")]
        public Targeting? Targeting { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("video_id")]
        public string? VideoId { get; set; }

        public AdCreativeVideoData()
        {
        }

    }
}
