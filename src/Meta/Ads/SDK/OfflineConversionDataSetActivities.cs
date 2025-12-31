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
    public class OfflineConversionDataSetActivities : APINode
    {
        [JsonProperty("actor_id")]
        public long? ActorId { get; set; }

        [JsonProperty("actor_name")]
        public string? ActorName { get; set; }

        [JsonProperty("adaccount_id")]
        public long? AdaccountId { get; set; }

        [JsonProperty("adaccount_name")]
        public string? AdaccountName { get; set; }

        [JsonProperty("event_time")]
        public string? EventTime { get; set; }

        [JsonProperty("event_type")]
        public string? EventType { get; set; }

        [JsonProperty("extra_data")]
        public string? ExtraData { get; set; }

        [JsonProperty("object_id")]
        public long? ObjectId { get; set; }

        [JsonProperty("object_name")]
        public string? ObjectName { get; set; }

        public OfflineConversionDataSetActivities()
        {
        }

    }
}
