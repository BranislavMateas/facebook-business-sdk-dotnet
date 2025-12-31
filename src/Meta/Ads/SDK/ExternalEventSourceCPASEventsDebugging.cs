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
    public class ExternalEventSourceCPASEventsDebugging : APINode
    {
        [JsonProperty("actual_event_time")]
        public long? ActualEventTime { get; set; }

        [JsonProperty("app_version")]
        public string? AppVersion { get; set; }

        [JsonProperty("content_url")]
        public string? ContentUrl { get; set; }

        [JsonProperty("device_os")]
        public string? DeviceOs { get; set; }

        [JsonProperty("diagnostic")]
        public string? Diagnostic { get; set; }

        [JsonProperty("event_name")]
        public string? EventName { get; set; }

        [JsonProperty("event_time")]
        public long? EventTime { get; set; }

        [JsonProperty("missing_ids")]
        public string? MissingIds { get; set; }

        [JsonProperty("severity")]
        public string? Severity { get; set; }

        public ExternalEventSourceCPASEventsDebugging()
        {
        }

    }
}
