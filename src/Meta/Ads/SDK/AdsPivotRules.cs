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
    public class AdsPivotRules : APINode
    {
        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("creator")]
        public Profile? Creator { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("permission")]
        public string? Permission { get; set; }

        [JsonProperty("rules")]
        public List<Object>? Rules { get; set; }

        [JsonProperty("scope")]
        public string? Scope { get; set; }

        [JsonProperty("update_by")]
        public Profile? UpdateBy { get; set; }

        [JsonProperty("update_time")]
        public string? UpdateTime { get; set; }

        public AdsPivotRules()
        {
        }

        public AdsPivotRules(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
