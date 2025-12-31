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
    public class AdCreativeLinkData : APINode
    {
        [JsonProperty("ad_context")]
        public string? AdContext { get; set; }

        [JsonProperty("additional_image_index")]
        public long? AdditionalImageIndex { get; set; }

        [JsonProperty("app_link_spec")]
        public AdCreativeLinkDataAppLinkSpec? AppLinkSpec { get; set; }

        [JsonProperty("attachment_style")]
        public string? AttachmentStyle { get; set; }

        [JsonProperty("automated_product_tags")]
        public bool? AutomatedProductTags { get; set; }

        [JsonProperty("boosted_product_set_id")]
        public string? BoostedProductSetId { get; set; }

        [JsonProperty("branded_content_shared_to_sponsor_status")]
        public string? BrandedContentSharedToSponsorStatus { get; set; }

        [JsonProperty("branded_content_sponsor_page_id")]
        public string? BrandedContentSponsorPageId { get; set; }

        [JsonProperty("call_to_action")]
        public AdCreativeLinkDataCallToAction? CallToAction { get; set; }

        [JsonProperty("caption")]
        public string? Caption { get; set; }

        [JsonProperty("child_attachments")]
        public List<AdCreativeLinkDataChildAttachment>? ChildAttachments { get; set; }

        [JsonProperty("collection_thumbnails")]
        public List<AdCreativeCollectionThumbnailInfo>? CollectionThumbnails { get; set; }

        [JsonProperty("customization_rules_spec")]
        public List<AdCustomizationRuleSpec>? CustomizationRulesSpec { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("event_id")]
        public string? EventId { get; set; }

        [JsonProperty("force_single_link")]
        public bool? ForceSingleLink { get; set; }

        [JsonProperty("format_option")]
        public FormatOption? FormatOption { get; set; }

        [JsonProperty("image_crops")]
        public AdsImageCrops? ImageCrops { get; set; }

        [JsonProperty("image_hash")]
        public string? ImageHash { get; set; }

        [JsonProperty("image_layer_specs")]
        public List<AdCreativeLinkDataImageLayerSpec>? ImageLayerSpecs { get; set; }

        [JsonProperty("image_overlay_spec")]
        public AdCreativeLinkDataImageOverlaySpec? ImageOverlaySpec { get; set; }

        [JsonProperty("is_local_expansion")]
        public bool? IsLocalExpansion { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("message")]
        public string? Message { get; set; }

        [JsonProperty("multi_share_end_card")]
        public bool? MultiShareEndCard { get; set; }

        [JsonProperty("multi_share_optimized")]
        public bool? MultiShareOptimized { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("offer_id")]
        public string? OfferId { get; set; }

        [JsonProperty("page_welcome_message")]
        public string? PageWelcomeMessage { get; set; }

        [JsonProperty("picture")]
        public string? Picture { get; set; }

        [JsonProperty("post_click_configuration")]
        public AdCreativePostClickConfiguration? PostClickConfiguration { get; set; }

        [JsonProperty("preferred_image_tags")]
        public List<string>? PreferredImageTags { get; set; }

        [JsonProperty("preferred_video_tags")]
        public List<string>? PreferredVideoTags { get; set; }

        [JsonProperty("retailer_item_ids")]
        public List<string>? RetailerItemIds { get; set; }

        [JsonProperty("show_multiple_images")]
        public bool? ShowMultipleImages { get; set; }

        [JsonProperty("static_fallback_spec")]
        public AdCreativeStaticFallbackSpec? StaticFallbackSpec { get; set; }

        [JsonProperty("use_flexible_image_aspect_ratio")]
        public bool? UseFlexibleImageAspectRatio { get; set; }

        public AdCreativeLinkData()
        {
        }

        public class FormatOption
        {
            public const string CarouselArEffects = "carousel_ar_effects";
            public const string CarouselImagesMultiItems = "carousel_images_multi_items";
            public const string CarouselImagesSingleItem = "carousel_images_single_item";
            public const string CarouselSlideshows = "carousel_slideshows";
            public const string CollectionVideo = "collection_video";
            public const string SingleImage = "single_image";
        }

    }
}
