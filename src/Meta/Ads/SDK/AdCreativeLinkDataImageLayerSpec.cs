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
    public class AdCreativeLinkDataImageLayerSpec : APINode
    {
        [JsonProperty("blending_mode")]
        public BlendingMode? BlendingMode { get; set; }

        [JsonProperty("content")]
        public Object? Content { get; set; }

        [JsonProperty("frame_auto_show_enroll_status")]
        public string? FrameAutoShowEnrollStatus { get; set; }

        [JsonProperty("frame_image_hash")]
        public string? FrameImageHash { get; set; }

        [JsonProperty("frame_source")]
        public FrameSource? FrameSource { get; set; }

        [JsonProperty("image_source")]
        public ImageSource? ImageSource { get; set; }

        [JsonProperty("layer_type")]
        public LayerType? LayerType { get; set; }

        [JsonProperty("opacity")]
        public long? Opacity { get; set; }

        [JsonProperty("overlay_position")]
        public OverlayPosition? OverlayPosition { get; set; }

        [JsonProperty("overlay_shape")]
        public OverlayShape? OverlayShape { get; set; }

        [JsonProperty("scale")]
        public long? Scale { get; set; }

        [JsonProperty("shape_color")]
        public string? ShapeColor { get; set; }

        [JsonProperty("text_color")]
        public string? TextColor { get; set; }

        [JsonProperty("text_font")]
        public TextFont? TextFont { get; set; }

        public AdCreativeLinkDataImageLayerSpec()
        {
        }

        public class BlendingMode
        {
            public const string Lighten = "lighten";
            public const string Multiply = "multiply";
            public const string Normal = "normal";
        }

        public class FrameSource
        {
            public const string Custom = "custom";
        }

        public class ImageSource
        {
            public const string Catalog = "catalog";
        }

        public class LayerType
        {
            public const string FrameOverlay = "frame_overlay";
            public const string Image = "image";
            public const string TextOverlay = "text_overlay";
        }

        public class OverlayPosition
        {
            public const string Bottom = "bottom";
            public const string BottomLeft = "bottom_left";
            public const string BottomRight = "bottom_right";
            public const string Center = "center";
            public const string Left = "left";
            public const string Right = "right";
            public const string Top = "top";
            public const string TopLeft = "top_left";
            public const string TopRight = "top_right";
        }

        public class OverlayShape
        {
            public const string Circle = "circle";
            public const string None = "none";
            public const string Pill = "pill";
            public const string Rectangle = "rectangle";
            public const string Triangle = "triangle";
        }

        public class TextFont
        {
            public const string DroidSerifRegular = "droid_serif_regular";
            public const string LatoRegular = "lato_regular";
            public const string NotoSansRegular = "noto_sans_regular";
            public const string NunitoSansBold = "nunito_sans_bold";
            public const string OpenSansBold = "open_sans_bold";
            public const string OpenSansCondensedBold = "open_sans_condensed_bold";
            public const string PtSerifBold = "pt_serif_bold";
            public const string RobotoCondensedRegular = "roboto_condensed_regular";
            public const string RobotoMedium = "roboto_medium";
        }

    }
}
