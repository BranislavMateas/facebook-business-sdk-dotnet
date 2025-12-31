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
    public class AdAsyncRequestSet : APINode
    {
        [JsonProperty("canceled_count")]
        public long? CanceledCount { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("error_count")]
        public long? ErrorCount { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("in_progress_count")]
        public long? InProgressCount { get; set; }

        [JsonProperty("initial_count")]
        public long? InitialCount { get; set; }

        [JsonProperty("is_completed")]
        public bool? IsCompleted { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("notification_mode")]
        public NotificationMode? NotificationMode { get; set; }

        [JsonProperty("notification_result")]
        public AdAsyncRequestSetNotificationResult? NotificationResult { get; set; }

        [JsonProperty("notification_status")]
        public string? NotificationStatus { get; set; }

        [JsonProperty("notification_uri")]
        public string? NotificationUri { get; set; }

        [JsonProperty("owner_id")]
        public string? OwnerId { get; set; }

        [JsonProperty("success_count")]
        public long? SuccessCount { get; set; }

        [JsonProperty("total_count")]
        public long? TotalCount { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        public AdAsyncRequestSet()
        {
        }

        public AdAsyncRequestSet(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class NotificationMode
        {
            public const string Off = "OFF";
            public const string OnComplete = "ON_COMPLETE";
        }

        public async Task<AdAsyncRequestSet> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "asyncadcreatives";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateAsyncAdCreativeAsync(fields, parameters);
        }

    }
}
