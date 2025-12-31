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
    public class Placement : APINode
    {
        [JsonProperty("audience_network_positions")]
        public List<string>? AudienceNetworkPositions { get; set; }

        [JsonProperty("device_platforms")]
        public List<DevicePlatforms>? DevicePlatforms { get; set; }

        [JsonProperty("effective_audience_network_positions")]
        public List<string>? EffectiveAudienceNetworkPositions { get; set; }

        [JsonProperty("effective_device_platforms")]
        public List<EffectiveDevicePlatforms>? EffectiveDevicePlatforms { get; set; }

        [JsonProperty("effective_facebook_positions")]
        public List<string>? EffectiveFacebookPositions { get; set; }

        [JsonProperty("effective_instagram_positions")]
        public List<string>? EffectiveInstagramPositions { get; set; }

        [JsonProperty("effective_messenger_positions")]
        public List<string>? EffectiveMessengerPositions { get; set; }

        [JsonProperty("effective_oculus_positions")]
        public List<string>? EffectiveOculusPositions { get; set; }

        [JsonProperty("effective_publisher_platforms")]
        public List<string>? EffectivePublisherPlatforms { get; set; }

        [JsonProperty("effective_threads_positions")]
        public List<string>? EffectiveThreadsPositions { get; set; }

        [JsonProperty("effective_whatsapp_positions")]
        public List<string>? EffectiveWhatsappPositions { get; set; }

        [JsonProperty("facebook_positions")]
        public List<string>? FacebookPositions { get; set; }

        [JsonProperty("instagram_positions")]
        public List<string>? InstagramPositions { get; set; }

        [JsonProperty("messenger_positions")]
        public List<string>? MessengerPositions { get; set; }

        [JsonProperty("oculus_positions")]
        public List<string>? OculusPositions { get; set; }

        [JsonProperty("publisher_platforms")]
        public List<string>? PublisherPlatforms { get; set; }

        [JsonProperty("threads_positions")]
        public List<string>? ThreadsPositions { get; set; }

        [JsonProperty("whatsapp_positions")]
        public List<string>? WhatsappPositions { get; set; }

        public Placement()
        {
        }

        public class DevicePlatforms
        {
            public const string Desktop = "desktop";
            public const string Mobile = "mobile";
        }

        public class EffectiveDevicePlatforms
        {
            public const string Desktop = "desktop";
            public const string Mobile = "mobile";
        }

    }
}
