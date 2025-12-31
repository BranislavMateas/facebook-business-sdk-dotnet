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
    public class ChatPlugin : APINode
    {
        [JsonProperty("alignment")]
        public string? Alignment { get; set; }

        [JsonProperty("desktop_bottom_spacing")]
        public string? DesktopBottomSpacing { get; set; }

        [JsonProperty("desktop_side_spacing")]
        public string? DesktopSideSpacing { get; set; }

        [JsonProperty("entry_point_icon")]
        public string? EntryPointIcon { get; set; }

        [JsonProperty("entry_point_label")]
        public string? EntryPointLabel { get; set; }

        [JsonProperty("greeting_dialog_display")]
        public string? GreetingDialogDisplay { get; set; }

        [JsonProperty("guest_chat_mode")]
        public string? GuestChatMode { get; set; }

        [JsonProperty("mobile_bottom_spacing")]
        public string? MobileBottomSpacing { get; set; }

        [JsonProperty("mobile_chat_display")]
        public string? MobileChatDisplay { get; set; }

        [JsonProperty("mobile_side_spacing")]
        public string? MobileSideSpacing { get; set; }

        [JsonProperty("theme_color")]
        public string? ThemeColor { get; set; }

        [JsonProperty("welcome_screen_greeting")]
        public string? WelcomeScreenGreeting { get; set; }

        public ChatPlugin()
        {
        }

    }
}
