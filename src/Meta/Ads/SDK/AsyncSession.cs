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
    public class AsyncSession : APINode
    {
        [JsonProperty("app")]
        public Application? App { get; set; }

        [JsonProperty("complete_time")]
        public string? CompleteTime { get; set; }

        [JsonProperty("error_code")]
        public long? ErrorCode { get; set; }

        [JsonProperty("exception")]
        public string? Exception { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("method")]
        public string? Method { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("page")]
        public Page? Page { get; set; }

        [JsonProperty("percent_completed")]
        public long? PercentCompleted { get; set; }

        [JsonProperty("platform_version")]
        public string? PlatformVersion { get; set; }

        [JsonProperty("result")]
        public string? Result { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("uri")]
        public string? Uri { get; set; }

        [JsonProperty("user")]
        public User? User { get; set; }

        public AsyncSession()
        {
        }

        public AsyncSession(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
