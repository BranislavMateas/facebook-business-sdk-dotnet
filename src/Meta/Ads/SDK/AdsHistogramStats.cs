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
    public class AdsHistogramStats : APINode
    {
        [JsonProperty("1d_click")]
        public List<long>? 1dClick { get; set; }

        [JsonProperty("1d_click_all_conversions")]
        public List<long>? 1dClickAllConversions { get; set; }

        [JsonProperty("1d_click_first_conversion")]
        public List<long>? 1dClickFirstConversion { get; set; }

        [JsonProperty("1d_ev")]
        public List<long>? 1dEv { get; set; }

        [JsonProperty("1d_ev_all_conversions")]
        public List<long>? 1dEvAllConversions { get; set; }

        [JsonProperty("1d_ev_first_conversion")]
        public List<long>? 1dEvFirstConversion { get; set; }

        [JsonProperty("1d_passback")]
        public List<long>? 1dPassback { get; set; }

        [JsonProperty("1d_view")]
        public List<long>? 1dView { get; set; }

        [JsonProperty("1d_view_all_conversions")]
        public List<long>? 1dViewAllConversions { get; set; }

        [JsonProperty("1d_view_first_conversion")]
        public List<long>? 1dViewFirstConversion { get; set; }

        [JsonProperty("28d_click")]
        public List<long>? 28dClick { get; set; }

        [JsonProperty("28d_click_all_conversions")]
        public List<long>? 28dClickAllConversions { get; set; }

        [JsonProperty("28d_click_first_conversion")]
        public List<long>? 28dClickFirstConversion { get; set; }

        [JsonProperty("28d_passback")]
        public List<long>? 28dPassback { get; set; }

        [JsonProperty("28d_view")]
        public List<long>? 28dView { get; set; }

        [JsonProperty("28d_view_all_conversions")]
        public List<long>? 28dViewAllConversions { get; set; }

        [JsonProperty("28d_view_first_conversion")]
        public List<long>? 28dViewFirstConversion { get; set; }

        [JsonProperty("7d_click")]
        public List<long>? 7dClick { get; set; }

        [JsonProperty("7d_click_all_conversions")]
        public List<long>? 7dClickAllConversions { get; set; }

        [JsonProperty("7d_click_first_conversion")]
        public List<long>? 7dClickFirstConversion { get; set; }

        [JsonProperty("7d_passback")]
        public List<long>? 7dPassback { get; set; }

        [JsonProperty("7d_view")]
        public List<long>? 7dView { get; set; }

        [JsonProperty("7d_view_all_conversions")]
        public List<long>? 7dViewAllConversions { get; set; }

        [JsonProperty("7d_view_first_conversion")]
        public List<long>? 7dViewFirstConversion { get; set; }

        [JsonProperty("action_brand")]
        public string? ActionBrand { get; set; }

        [JsonProperty("action_canvas_component_id")]
        public string? ActionCanvasComponentId { get; set; }

        [JsonProperty("action_canvas_component_name")]
        public string? ActionCanvasComponentName { get; set; }

        [JsonProperty("action_carousel_card_id")]
        public string? ActionCarouselCardId { get; set; }

        [JsonProperty("action_carousel_card_name")]
        public string? ActionCarouselCardName { get; set; }

        [JsonProperty("action_category")]
        public string? ActionCategory { get; set; }

        [JsonProperty("action_converted_product_id")]
        public string? ActionConvertedProductId { get; set; }

        [JsonProperty("action_destination")]
        public string? ActionDestination { get; set; }

        [JsonProperty("action_device")]
        public string? ActionDevice { get; set; }

        [JsonProperty("action_event_channel")]
        public string? ActionEventChannel { get; set; }

        [JsonProperty("action_link_click_destination")]
        public string? ActionLinkClickDestination { get; set; }

        [JsonProperty("action_location_code")]
        public string? ActionLocationCode { get; set; }

        [JsonProperty("action_reaction")]
        public string? ActionReaction { get; set; }

        [JsonProperty("action_target_id")]
        public string? ActionTargetId { get; set; }

        [JsonProperty("action_type")]
        public string? ActionType { get; set; }

        [JsonProperty("action_video_asset_id")]
        public string? ActionVideoAssetId { get; set; }

        [JsonProperty("action_video_sound")]
        public string? ActionVideoSound { get; set; }

        [JsonProperty("action_video_type")]
        public string? ActionVideoType { get; set; }

        [JsonProperty("dda")]
        public List<long>? Dda { get; set; }

        [JsonProperty("incrementality")]
        public List<long>? Incrementality { get; set; }

        [JsonProperty("incrementality_all_conversions")]
        public List<long>? IncrementalityAllConversions { get; set; }

        [JsonProperty("incrementality_first_conversion")]
        public List<long>? IncrementalityFirstConversion { get; set; }

        [JsonProperty("inline")]
        public List<long>? Inline { get; set; }

        [JsonProperty("interactive_component_sticker_id")]
        public string? InteractiveComponentStickerId { get; set; }

        [JsonProperty("interactive_component_sticker_response")]
        public string? InteractiveComponentStickerResponse { get; set; }

        [JsonProperty("skan_click")]
        public List<long>? SkanClick { get; set; }

        [JsonProperty("skan_click_second_postback")]
        public List<long>? SkanClickSecondPostback { get; set; }

        [JsonProperty("skan_click_third_postback")]
        public List<long>? SkanClickThirdPostback { get; set; }

        [JsonProperty("skan_view")]
        public List<long>? SkanView { get; set; }

        [JsonProperty("skan_view_second_postback")]
        public List<long>? SkanViewSecondPostback { get; set; }

        [JsonProperty("skan_view_third_postback")]
        public List<long>? SkanViewThirdPostback { get; set; }

        [JsonProperty("value")]
        public List<long>? Value { get; set; }

        public AdsHistogramStats()
        {
        }

    }
}
