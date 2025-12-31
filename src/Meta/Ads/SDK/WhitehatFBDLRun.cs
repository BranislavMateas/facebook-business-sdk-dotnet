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
    public class WhitehatFBDLRun : APINode
    {
        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_pinned")]
        public bool? IsPinned { get; set; }

        [JsonProperty("note")]
        public string? Note { get; set; }

        [JsonProperty("result")]
        public List<Dictionary<string, string>>? Result { get; set; }

        [JsonProperty("run_code")]
        public string? RunCode { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("user_type")]
        public string? UserType { get; set; }

        public WhitehatFBDLRun()
        {
        }

        public WhitehatFBDLRun(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
