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
    public class AsyncRequest : APINode
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("result")]
        public string? Result { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("type")]
        public long? Type { get; set; }

        public AsyncRequest()
        {
        }

        public class Status
        {
            public const string Error = "ERROR";
            public const string Executing = "EXECUTING";
            public const string Finished = "FINISHED";
            public const string Initialized = "INITIALIZED";
        }

        public class Type
        {
            public const string AsyncAdgroupCreation = "ASYNC_ADGROUP_CREATION";
            public const string BatchApi = "BATCH_API";
            public const string Drafts = "DRAFTS";
        }

    }
}
