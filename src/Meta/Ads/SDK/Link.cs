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
    public class Link : APINode
    {
        [JsonProperty("caption")]
        public string? Caption { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("from")]
        public Object? From { get; set; }

        [JsonProperty("icon")]
        public string? Icon { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("message")]
        public string? Message { get; set; }

        [JsonProperty("multi_share_optimized")]
        public bool? MultiShareOptimized { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("privacy")]
        public Privacy? Privacy { get; set; }

        [JsonProperty("via")]
        public Object? Via { get; set; }

        public Link()
        {
        }

        public Link(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
