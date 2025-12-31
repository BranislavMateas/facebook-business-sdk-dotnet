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
    public class LiveVideoInputStream : APINode
    {
        [JsonProperty("dash_ingest_url")]
        public string? DashIngestUrl { get; set; }

        [JsonProperty("dash_preview_url")]
        public string? DashPreviewUrl { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_master")]
        public bool? IsMaster { get; set; }

        [JsonProperty("secure_stream_url")]
        public string? SecureStreamUrl { get; set; }

        [JsonProperty("stream_health")]
        public Object? StreamHealth { get; set; }

        [JsonProperty("stream_id")]
        public string? StreamId { get; set; }

        [JsonProperty("stream_url")]
        public string? StreamUrl { get; set; }

        public LiveVideoInputStream()
        {
        }

        public LiveVideoInputStream(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
