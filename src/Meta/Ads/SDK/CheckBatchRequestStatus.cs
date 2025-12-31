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
    public class CheckBatchRequestStatus : APINode
    {
        [JsonProperty("errors")]
        public List<Object>? Errors { get; set; }

        [JsonProperty("errors_total_count")]
        public long? ErrorsTotalCount { get; set; }

        [JsonProperty("handle")]
        public string? Handle { get; set; }

        [JsonProperty("ids_of_invalid_requests")]
        public List<string>? IdsOfInvalidRequests { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("warnings")]
        public List<Object>? Warnings { get; set; }

        [JsonProperty("warnings_total_count")]
        public long? WarningsTotalCount { get; set; }

        public CheckBatchRequestStatus()
        {
        }

        public class ErrorPriority
        {
            public const string High = "HIGH";
            public const string Low = "LOW";
            public const string Medium = "MEDIUM";
        }

    }
}
