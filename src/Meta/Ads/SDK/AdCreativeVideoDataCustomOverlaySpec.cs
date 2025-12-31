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
    public class AdCreativeVideoDataCustomOverlaySpec : APINode
    {
        [JsonProperty("background_color")]
        public string? BackgroundColor { get; set; }

        [JsonProperty("background_opacity")]
        public BackgroundOpacity? BackgroundOpacity { get; set; }

        [JsonProperty("duration")]
        public long? Duration { get; set; }

        [JsonProperty("float_with_margin")]
        public bool? FloatWithMargin { get; set; }

        [JsonProperty("full_width")]
        public bool? FullWidth { get; set; }

        [JsonProperty("option")]
        public Option? Option { get; set; }

        [JsonProperty("position")]
        public Position? Position { get; set; }

        [JsonProperty("start")]
        public long? Start { get; set; }

        [JsonProperty("template")]
        public Template? Template { get; set; }

        [JsonProperty("text_color")]
        public string? TextColor { get; set; }

        public AdCreativeVideoDataCustomOverlaySpec()
        {
        }

        public class BackgroundOpacity
        {
            public const string Half = "half";
            public const string Solid = "solid";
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
            public const string MiddleCenter = "middle_center";
            public const string MiddleLeft = "middle_left";
            public const string MiddleRight = "middle_right";
            public const string TopCenter = "top_center";
            public const string TopLeft = "top_left";
            public const string TopRight = "top_right";
        }

        public class Template
        {
            public const string RectangleWithText = "rectangle_with_text";
        }

    }
}
