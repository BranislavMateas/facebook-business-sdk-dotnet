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
    public class ProductFeedUploadError : APINode
    {
        [JsonProperty("affected_surfaces")]
        public List<AffectedSurfaces>? AffectedSurfaces { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("error_type")]
        public string? ErrorType { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("severity")]
        public Severity? Severity { get; set; }

        [JsonProperty("summary")]
        public string? Summary { get; set; }

        [JsonProperty("total_count")]
        public long? TotalCount { get; set; }

        public ProductFeedUploadError()
        {
        }

        public ProductFeedUploadError(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class AffectedSurfaces
        {
            public const string DynamicAds = "Dynamic Ads";
            public const string Marketplace = "Marketplace";
            public const string UsMarketplace = "US Marketplace";
        }

        public class Severity
        {
            public const string Fatal = "fatal";
            public const string Warning = "warning";
        }

        public class ErrorPriority
        {
            public const string High = "HIGH";
            public const string Low = "LOW";
            public const string Medium = "MEDIUM";
        }

        public async Task<ProductFeedUploadError> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<ProductFeedUploadError> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<ProductFeedUploadError>();
        }

    }
}
