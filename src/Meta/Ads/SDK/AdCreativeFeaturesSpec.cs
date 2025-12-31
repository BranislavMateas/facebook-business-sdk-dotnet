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
    public class AdCreativeFeaturesSpec : APINode
    {
        [JsonProperty("adapt_to_placement")]
        public AdCreativeFeatureDetails? AdaptToPlacement { get; set; }

        [JsonProperty("add_text_overlay")]
        public AdCreativeFeatureDetails? AddTextOverlay { get; set; }

        [JsonProperty("ads_with_benefits")]
        public AdCreativeFeatureDetails? AdsWithBenefits { get; set; }

        [JsonProperty("advantage_plus_creative")]
        public AdCreativeFeatureDetails? AdvantagePlusCreative { get; set; }

        [JsonProperty("app_highlights")]
        public AdCreativeFeatureDetails? AppHighlights { get; set; }

        [JsonProperty("audio")]
        public AdCreativeFeatureDetails? Audio { get; set; }

        [JsonProperty("biz_ai")]
        public AdCreativeFeatureDetails? BizAi { get; set; }

        [JsonProperty("carousel_to_video")]
        public AdCreativeFeatureDetails? CarouselToVideo { get; set; }

        [JsonProperty("catalog_feed_tag")]
        public AdCreativeFeatureDetails? CatalogFeedTag { get; set; }

        [JsonProperty("creative_stickers")]
        public AdCreativeFeatureDetails? CreativeStickers { get; set; }

        [JsonProperty("customize_product_recommendation")]
        public AdCreativeFeatureDetails? CustomizeProductRecommendation { get; set; }

        [JsonProperty("cv_transformation")]
        public AdCreativeFeatureDetails? CvTransformation { get; set; }

        [JsonProperty("description_automation")]
        public AdCreativeFeatureDetails? DescriptionAutomation { get; set; }

        [JsonProperty("dha_optimization")]
        public AdCreativeFeatureDetails? DhaOptimization { get; set; }

        [JsonProperty("dynamic_partner_content")]
        public AdCreativeFeatureDetails? DynamicPartnerContent { get; set; }

        [JsonProperty("enhance_cta")]
        public AdCreativeFeatureDetails? EnhanceCta { get; set; }

        [JsonProperty("fb_feed_tag")]
        public AdCreativeFeatureDetails? FbFeedTag { get; set; }

        [JsonProperty("fb_reels_tag")]
        public AdCreativeFeatureDetails? FbReelsTag { get; set; }

        [JsonProperty("fb_story_tag")]
        public AdCreativeFeatureDetails? FbStoryTag { get; set; }

        [JsonProperty("feed_caption_optimization")]
        public AdCreativeFeatureDetails? FeedCaptionOptimization { get; set; }

        [JsonProperty("generate_cta")]
        public AdCreativeFeatureDetails? GenerateCta { get; set; }

        [JsonProperty("hide_price")]
        public AdCreativeFeatureDetails? HidePrice { get; set; }

        [JsonProperty("ig_feed_tag")]
        public AdCreativeFeatureDetails? IgFeedTag { get; set; }

        [JsonProperty("ig_glados_feed")]
        public AdCreativeFeatureDetails? IgGladosFeed { get; set; }

        [JsonProperty("ig_reels_tag")]
        public AdCreativeFeatureDetails? IgReelsTag { get; set; }

        [JsonProperty("ig_stream_tag")]
        public AdCreativeFeatureDetails? IgStreamTag { get; set; }

        [JsonProperty("image_animation")]
        public AdCreativeFeatureDetails? ImageAnimation { get; set; }

        [JsonProperty("image_auto_crop")]
        public AdCreativeFeatureDetails? ImageAutoCrop { get; set; }

        [JsonProperty("image_background_gen")]
        public AdCreativeFeatureDetails? ImageBackgroundGen { get; set; }

        [JsonProperty("image_brightness_and_contrast")]
        public AdCreativeFeatureDetails? ImageBrightnessAndContrast { get; set; }

        [JsonProperty("image_enhancement")]
        public AdCreativeFeatureDetails? ImageEnhancement { get; set; }

        [JsonProperty("image_templates")]
        public AdCreativeFeatureDetails? ImageTemplates { get; set; }

        [JsonProperty("image_touchups")]
        public AdCreativeFeatureDetails? ImageTouchups { get; set; }

        [JsonProperty("image_uncrop")]
        public AdCreativeFeatureDetails? ImageUncrop { get; set; }

        [JsonProperty("inline_comment")]
        public AdCreativeFeatureDetails? InlineComment { get; set; }

        [JsonProperty("local_store_extension")]
        public AdCreativeFeatureDetails? LocalStoreExtension { get; set; }

        [JsonProperty("media_liquidity_animated_image")]
        public AdCreativeFeatureDetails? MediaLiquidityAnimatedImage { get; set; }

        [JsonProperty("media_order")]
        public AdCreativeFeatureDetails? MediaOrder { get; set; }

        [JsonProperty("media_type_automation")]
        public AdCreativeFeatureDetails? MediaTypeAutomation { get; set; }

        [JsonProperty("multi_photo_to_video")]
        public AdCreativeFeatureDetails? MultiPhotoToVideo { get; set; }

        [JsonProperty("music_generation")]
        public AdCreativeFeatureDetails? MusicGeneration { get; set; }

        [JsonProperty("pac_relaxation")]
        public AdCreativeFeatureDetails? PacRelaxation { get; set; }

        [JsonProperty("product_extensions")]
        public AdCreativeFeatureDetails? ProductExtensions { get; set; }

        [JsonProperty("product_metadata_automation")]
        public AdCreativeFeatureDetails? ProductMetadataAutomation { get; set; }

        [JsonProperty("product_tags")]
        public AdCreativeFeatureDetails? ProductTags { get; set; }

        [JsonProperty("profile_card")]
        public AdCreativeFeatureDetails? ProfileCard { get; set; }

        [JsonProperty("profile_extension")]
        public AdCreativeFeatureDetails? ProfileExtension { get; set; }

        [JsonProperty("replace_media_text")]
        public AdCreativeFeatureDetails? ReplaceMediaText { get; set; }

        [JsonProperty("reveal_details_over_time")]
        public AdCreativeFeatureDetails? RevealDetailsOverTime { get; set; }

        [JsonProperty("show_destination_blurbs")]
        public AdCreativeFeatureDetails? ShowDestinationBlurbs { get; set; }

        [JsonProperty("show_summary")]
        public AdCreativeFeatureDetails? ShowSummary { get; set; }

        [JsonProperty("site_extensions")]
        public AdCreativeFeatureDetails? SiteExtensions { get; set; }

        [JsonProperty("standard_enhancements")]
        public AdCreativeFeatureDetails? StandardEnhancements { get; set; }

        [JsonProperty("standard_enhancements_catalog")]
        public AdCreativeFeatureDetails? StandardEnhancementsCatalog { get; set; }

        [JsonProperty("text_extraction_for_headline")]
        public AdCreativeFeatureDetails? TextExtractionForHeadline { get; set; }

        [JsonProperty("text_extraction_for_tap_target")]
        public AdCreativeFeatureDetails? TextExtractionForTapTarget { get; set; }

        [JsonProperty("text_generation")]
        public AdCreativeFeatureDetails? TextGeneration { get; set; }

        [JsonProperty("text_optimizations")]
        public AdCreativeFeatureDetails? TextOptimizations { get; set; }

        [JsonProperty("text_overlay_translation")]
        public AdCreativeFeatureDetails? TextOverlayTranslation { get; set; }

        [JsonProperty("text_translation")]
        public AdCreativeFeatureDetails? TextTranslation { get; set; }

        [JsonProperty("translate_voiceover")]
        public AdCreativeFeatureDetails? TranslateVoiceover { get; set; }

        [JsonProperty("video_auto_crop")]
        public AdCreativeFeatureDetails? VideoAutoCrop { get; set; }

        [JsonProperty("video_filtering")]
        public AdCreativeFeatureDetails? VideoFiltering { get; set; }

        [JsonProperty("video_highlight")]
        public AdCreativeFeatureDetails? VideoHighlight { get; set; }

        [JsonProperty("video_highlights")]
        public AdCreativeFeatureDetails? VideoHighlights { get; set; }

        [JsonProperty("video_to_image")]
        public AdCreativeFeatureDetails? VideoToImage { get; set; }

        [JsonProperty("video_uncrop")]
        public AdCreativeFeatureDetails? VideoUncrop { get; set; }

        [JsonProperty("wa_mm_image_filtering")]
        public AdCreativeFeatureDetails? WaMmImageFiltering { get; set; }

        [JsonProperty("wa_mm_text_truncation_length")]
        public AdCreativeFeatureDetails? WaMmTextTruncationLength { get; set; }

        public AdCreativeFeaturesSpec()
        {
        }

    }
}
