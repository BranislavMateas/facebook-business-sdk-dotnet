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
    public class VoipInfo : APINode
    {
        [JsonProperty("has_mobile_app")]
        public bool? HasMobileApp { get; set; }

        [JsonProperty("has_permission")]
        public bool? HasPermission { get; set; }

        [JsonProperty("is_callable")]
        public bool? IsCallable { get; set; }

        [JsonProperty("is_callable_webrtc")]
        public bool? IsCallableWebrtc { get; set; }

        [JsonProperty("is_pushable")]
        public bool? IsPushable { get; set; }

        [JsonProperty("reason_code")]
        public long? ReasonCode { get; set; }

        [JsonProperty("reason_description")]
        public string? ReasonDescription { get; set; }

        public VoipInfo()
        {
        }

    }
}
