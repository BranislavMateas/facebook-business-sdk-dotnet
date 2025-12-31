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
    public class ProductFeedUpload : APINode
    {
        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("error_count")]
        public long? ErrorCount { get; set; }

        [JsonProperty("error_report")]
        public ProductFeedUploadErrorReport? ErrorReport { get; set; }

        [JsonProperty("filename")]
        public string? Filename { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("input_method")]
        public InputMethod? InputMethod { get; set; }

        [JsonProperty("num_deleted_items")]
        public long? NumDeletedItems { get; set; }

        [JsonProperty("num_detected_items")]
        public long? NumDetectedItems { get; set; }

        [JsonProperty("num_invalid_items")]
        public long? NumInvalidItems { get; set; }

        [JsonProperty("num_persisted_items")]
        public long? NumPersistedItems { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("warning_count")]
        public long? WarningCount { get; set; }

        public ProductFeedUpload()
        {
        }

        public ProductFeedUpload(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class InputMethod
        {
            public const string GoogleSheetsFetch = "Google Sheets Fetch";
            public const string ManualUpload = "Manual Upload";
            public const string ReuploadLastFile = "Reupload Last File";
            public const string ServerFetch = "Server Fetch";
            public const string UserInitiatedServerFetch = "User initiated server fetch";
        }

        public async Task<ProductFeedUpload> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<ProductFeedUpload> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<ProductFeedUpload>();
        }

    }
}
