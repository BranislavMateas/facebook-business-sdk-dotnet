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
    public class OfflineConversionDataSetUpload : APINode
    {
        [JsonProperty("api_calls")]
        public long? ApiCalls { get; set; }

        [JsonProperty("creation_time")]
        public long? CreationTime { get; set; }

        [JsonProperty("duplicate_entries")]
        public long? DuplicateEntries { get; set; }

        [JsonProperty("event_stats")]
        public string? EventStats { get; set; }

        [JsonProperty("event_time_max")]
        public long? EventTimeMax { get; set; }

        [JsonProperty("event_time_min")]
        public long? EventTimeMin { get; set; }

        [JsonProperty("first_upload_time")]
        public long? FirstUploadTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_excluded_for_lift")]
        public bool? IsExcludedForLift { get; set; }

        [JsonProperty("last_upload_time")]
        public long? LastUploadTime { get; set; }

        [JsonProperty("match_rate_approx")]
        public long? MatchRateApprox { get; set; }

        [JsonProperty("matched_entries")]
        public long? MatchedEntries { get; set; }

        [JsonProperty("upload_tag")]
        public string? UploadTag { get; set; }

        [JsonProperty("valid_entries")]
        public long? ValidEntries { get; set; }

        public OfflineConversionDataSetUpload()
        {
        }

        public OfflineConversionDataSetUpload(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Order
        {
            public const string Ascending = "ASCENDING";
            public const string Descending = "DESCENDING";
        }

        public class SortBy
        {
            public const string ApiCalls = "API_CALLS";
            public const string CreationTime = "CREATION_TIME";
            public const string EventTimeMax = "EVENT_TIME_MAX";
            public const string EventTimeMin = "EVENT_TIME_MIN";
            public const string FirstUploadTime = "FIRST_UPLOAD_TIME";
            public const string IsExcludedForLift = "IS_EXCLUDED_FOR_LIFT";
            public const string LastUploadTime = "LAST_UPLOAD_TIME";
        }

    }
}
