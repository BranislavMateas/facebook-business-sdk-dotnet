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
    public class MessengerCallSettings : APINode
    {
        [JsonProperty("audio_enabled")]
        public bool? AudioEnabled { get; set; }

        [JsonProperty("call_hours")]
        public Object? CallHours { get; set; }

        [JsonProperty("call_routing")]
        public string? CallRouting { get; set; }

        [JsonProperty("icon_enabled")]
        public bool? IconEnabled { get; set; }

        [JsonProperty("video")]
        public string? Video { get; set; }

        public MessengerCallSettings()
        {
        }

    }
}
