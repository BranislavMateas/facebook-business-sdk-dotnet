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
    public class AdCreativeLinkDataCustomOverlaySpec : APINode
    {
        [JsonProperty("background_color")]
        public BackgroundColor? BackgroundColor { get; set; }

        [JsonProperty("float_with_margin")]
        public bool? FloatWithMargin { get; set; }

        [JsonProperty("font")]
        public Font? Font { get; set; }

        [JsonProperty("option")]
        public Option? Option { get; set; }

        [JsonProperty("position")]
        public Position? Position { get; set; }

        [JsonProperty("render_with_icon")]
        public bool? RenderWithIcon { get; set; }

        [JsonProperty("template")]
        public Template? Template { get; set; }

        [JsonProperty("text_color")]
        public TextColor? TextColor { get; set; }

        public AdCreativeLinkDataCustomOverlaySpec()
        {
        }

        public class BackgroundColor
        {
            public const string Background000000 = "background_000000";
            public const string Background0090ff = "background_0090ff";
            public const string Background00af4c = "background_00af4c";
            public const string Background595959 = "background_595959";
            public const string Background755dde = "background_755dde";
            public const string BackgroundE50900 = "background_e50900";
            public const string BackgroundF23474 = "background_f23474";
            public const string BackgroundF78400 = "background_f78400";
            public const string BackgroundFfffff = "background_ffffff";
        }

        public class Font
        {
            public const string DroidSerifRegular = "droid_serif_regular";
            public const string LatoRegular = "lato_regular";
            public const string NotoSansRegular = "noto_sans_regular";
            public const string NunitoSansBold = "nunito_sans_bold";
            public const string OpenSansBold = "open_sans_bold";
            public const string PtSerifBold = "pt_serif_bold";
            public const string RobotoCondensedRegular = "roboto_condensed_regular";
            public const string RobotoMedium = "roboto_medium";
        }

        public class Option
        {
            public const string BankTransfer = "bank_transfer";
            public const string Boleto = "boleto";
            public const string CashOnDelivery = "cash_on_delivery";
            public const string DiscountWithBoleto = "discount_with_boleto";
            public const string FastDelivery = "fast_delivery";
            public const string FreeShipping = "free_shipping";
            public const string HomeDelivery = "home_delivery";
            public const string Inventory = "inventory";
            public const string PayAtHotel = "pay_at_hotel";
            public const string PayOnArrival = "pay_on_arrival";
        }

        public class Position
        {
            public const string BottomLeft = "bottom_left";
            public const string BottomRight = "bottom_right";
            public const string TopLeft = "top_left";
            public const string TopRight = "top_right";
        }

        public class Template
        {
            public const string PillWithText = "pill_with_text";
        }

        public class TextColor
        {
            public const string Text000000 = "text_000000";
            public const string Text007ad0 = "text_007ad0";
            public const string Text009c2a = "text_009c2a";
            public const string Text646464 = "text_646464";
            public const string Text755dde = "text_755dde";
            public const string TextC91b00 = "text_c91b00";
            public const string TextF23474 = "text_f23474";
            public const string TextF78400 = "text_f78400";
            public const string TextFfffff = "text_ffffff";
        }

    }
}
