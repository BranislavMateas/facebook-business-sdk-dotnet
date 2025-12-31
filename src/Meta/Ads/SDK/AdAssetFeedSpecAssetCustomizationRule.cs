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
    public class AdAssetFeedSpecAssetCustomizationRule : APINode
    {
        [JsonProperty("body_label")]
        public AdAssetFeedSpecAssetLabel? BodyLabel { get; set; }

        [JsonProperty("call_to_action_label")]
        public AdAssetFeedSpecAssetLabel? CallToActionLabel { get; set; }

        [JsonProperty("call_to_action_type_label")]
        public AdAssetFeedSpecAssetLabel? CallToActionTypeLabel { get; set; }

        [JsonProperty("caption_label")]
        public AdAssetFeedSpecAssetLabel? CaptionLabel { get; set; }

        [JsonProperty("carousel_label")]
        public AdAssetFeedSpecAssetLabel? CarouselLabel { get; set; }

        [JsonProperty("customization_spec")]
        public AdAssetCustomizationRuleCustomizationSpec? CustomizationSpec { get; set; }

        [JsonProperty("description_label")]
        public AdAssetFeedSpecAssetLabel? DescriptionLabel { get; set; }

        [JsonProperty("image_label")]
        public AdAssetFeedSpecAssetLabel? ImageLabel { get; set; }

        [JsonProperty("is_default")]
        public bool? IsDefault { get; set; }

        [JsonProperty("link_url_label")]
        public AdAssetFeedSpecAssetLabel? LinkUrlLabel { get; set; }

        [JsonProperty("priority")]
        public long? Priority { get; set; }

        [JsonProperty("title_label")]
        public AdAssetFeedSpecAssetLabel? TitleLabel { get; set; }

        [JsonProperty("video_label")]
        public AdAssetFeedSpecAssetLabel? VideoLabel { get; set; }

        public AdAssetFeedSpecAssetCustomizationRule()
        {
        }

    }
}
