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
    public class Stories : APINode
    {
        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("media_id")]
        public string? MediaId { get; set; }

        [JsonProperty("media_type")]
        public string? MediaType { get; set; }

        [JsonProperty("post_id")]
        public string? PostId { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        public Stories()
        {
        }

        public Stories(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Status
        {
            public const string Archived = "ARCHIVED";
            public const string Published = "PUBLISHED";
        }

    }
}
