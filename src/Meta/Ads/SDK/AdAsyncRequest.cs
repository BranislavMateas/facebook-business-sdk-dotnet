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
    public class AdAsyncRequest : APINode
    {
        [JsonProperty("async_request_set")]
        public AdAsyncRequestSet? AsyncRequestSet { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("input")]
        public Dictionary<string, object>? Input { get; set; }

        [JsonProperty("result")]
        public Dictionary<string, object>? Result { get; set; }

        [JsonProperty("scope_object_id")]
        public string? ScopeObjectId { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        public AdAsyncRequest()
        {
        }

        public AdAsyncRequest(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Statuses
        {
            public const string Canceled = "CANCELED";
            public const string CanceledDependency = "CANCELED_DEPENDENCY";
            public const string Error = "ERROR";
            public const string ErrorConflicts = "ERROR_CONFLICTS";
            public const string ErrorDependency = "ERROR_DEPENDENCY";
            public const string Initial = "INITIAL";
            public const string InProgress = "IN_PROGRESS";
            public const string PendingDependency = "PENDING_DEPENDENCY";
            public const string ProcessByAdAsyncEngine = "PROCESS_BY_AD_ASYNC_ENGINE";
            public const string ProcessByEventProcessor = "PROCESS_BY_EVENT_PROCESSOR";
            public const string Success = "SUCCESS";
            public const string UserCanceled = "USER_CANCELED";
            public const string UserCanceledDependency = "USER_CANCELED_DEPENDENCY";
        }

    }
}
