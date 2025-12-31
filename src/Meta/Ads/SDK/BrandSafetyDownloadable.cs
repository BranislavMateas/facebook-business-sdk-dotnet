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
    public class BrandSafetyDownloadable : APINode
    {
        [JsonProperty("account_context_id")]
        public string? AccountContextId { get; set; }

        [JsonProperty("async_job_percent_complete")]
        public long? AsyncJobPercentComplete { get; set; }

        [JsonProperty("async_job_status")]
        public string? AsyncJobStatus { get; set; }

        [JsonProperty("file_name")]
        public string? FileName { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("request_surface")]
        public string? RequestSurface { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        public BrandSafetyDownloadable()
        {
        }

        public BrandSafetyDownloadable(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
