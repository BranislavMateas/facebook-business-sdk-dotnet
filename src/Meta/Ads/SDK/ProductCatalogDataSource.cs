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
    public class ProductCatalogDataSource : APINode
    {
        [JsonProperty("app_id")]
        public string? AppId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ingestion_source_type")]
        public string? IngestionSourceType { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("upload_type")]
        public string? UploadType { get; set; }

        public ProductCatalogDataSource()
        {
        }

        public class IngestionSourceType
        {
            public const string All = "ALL";
            public const string Primary = "PRIMARY";
            public const string Supplementary = "SUPPLEMENTARY";
        }

    }
}
