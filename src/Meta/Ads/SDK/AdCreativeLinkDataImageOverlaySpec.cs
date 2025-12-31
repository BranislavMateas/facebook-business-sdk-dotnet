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
    public class AdCreativeLinkDataImageOverlaySpec : APINode
    {
        [JsonProperty("custom_text_type")]
        public CustomTextType? CustomTextType { get; set; }

        [JsonProperty("float_with_margin")]
        public bool? FloatWithMargin { get; set; }

        [JsonProperty("overlay_template")]
        public OverlayTemplate? OverlayTemplate { get; set; }

        [JsonProperty("position")]
        public Position? Position { get; set; }

        [JsonProperty("text_font")]
        public TextFont? TextFont { get; set; }

        [JsonProperty("text_template_tags")]
        public List<string>? TextTemplateTags { get; set; }

        [JsonProperty("text_type")]
        public TextType? TextType { get; set; }

        [JsonProperty("theme_color")]
        public ThemeColor? ThemeColor { get; set; }

        public AdCreativeLinkDataImageOverlaySpec()
        {
        }

        public class CustomTextType
        {
            public const string FreeShipping = "free_shipping";
            public const string Popular = "popular";
            public const string Sale = "sale";
        }

        public class OverlayTemplate
        {
            public const string CircleWithText = "circle_with_text";
            public const string PillWithText = "pill_with_text";
            public const string TriangleWithText = "triangle_with_text";
        }

        public class Position
        {
            public const string BottomLeft = "bottom_left";
            public const string BottomRight = "bottom_right";
            public const string TopLeft = "top_left";
            public const string TopRight = "top_right";
        }

        public class TextFont
        {
            public const string DroidSerifRegular = "droid_serif_regular";
            public const string DynadsHybridBold = "dynads_hybrid_bold";
            public const string LatoRegular = "lato_regular";
            public const string NotoSansRegular = "noto_sans_regular";
            public const string NunitoSansBold = "nunito_sans_bold";
            public const string OpenSansBold = "open_sans_bold";
            public const string OpenSansCondensedBold = "open_sans_condensed_bold";
            public const string PtSerifBold = "pt_serif_bold";
            public const string RobotoCondensedRegular = "roboto_condensed_regular";
            public const string RobotoMedium = "roboto_medium";
        }

        public class TextType
        {
            public const string AutomatedPersonalize = "automated_personalize";
            public const string Custom = "custom";
            public const string Disclaimer = "disclaimer";
            public const string FromPrice = "from_price";
            public const string GuestRating = "guest_rating";
            public const string PercentageOff = "percentage_off";
            public const string Price = "price";
            public const string StarRating = "star_rating";
            public const string StrikethroughPrice = "strikethrough_price";
            public const string Sustainable = "sustainable";
        }

        public class ThemeColor
        {
            public const string Background000000TextFfffff = "background_000000_text_ffffff";
            public const string Background0090ffTextFfffff = "background_0090ff_text_ffffff";
            public const string Background00af4cTextFfffff = "background_00af4c_text_ffffff";
            public const string Background595959TextFfffff = "background_595959_text_ffffff";
            public const string Background755ddeTextFfffff = "background_755dde_text_ffffff";
            public const string BackgroundE50900TextFfffff = "background_e50900_text_ffffff";
            public const string BackgroundF23474TextFfffff = "background_f23474_text_ffffff";
            public const string BackgroundF78400TextFfffff = "background_f78400_text_ffffff";
            public const string BackgroundFfffffText000000 = "background_ffffff_text_000000";
            public const string BackgroundFfffffText007ad0 = "background_ffffff_text_007ad0";
            public const string BackgroundFfffffText009c2a = "background_ffffff_text_009c2a";
            public const string BackgroundFfffffText646464 = "background_ffffff_text_646464";
            public const string BackgroundFfffffText755dde = "background_ffffff_text_755dde";
            public const string BackgroundFfffffTextC91b00 = "background_ffffff_text_c91b00";
            public const string BackgroundFfffffTextF23474 = "background_ffffff_text_f23474";
            public const string BackgroundFfffffTextF78400 = "background_ffffff_text_f78400";
        }

    }
}
