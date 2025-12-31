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
    public class CustomAudienceSession : APINode
    {
        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("num_invalid_entries")]
        public string? NumInvalidEntries { get; set; }

        [JsonProperty("num_matched")]
        public string? NumMatched { get; set; }

        [JsonProperty("num_received")]
        public string? NumReceived { get; set; }

        [JsonProperty("progress")]
        public string? Progress { get; set; }

        [JsonProperty("session_id")]
        public string? SessionId { get; set; }

        [JsonProperty("stage")]
        public string? Stage { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        public CustomAudienceSession()
        {
        }

    }
}
