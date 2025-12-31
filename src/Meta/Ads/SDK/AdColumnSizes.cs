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
    public class AdColumnSizes : APINode
    {
        [JsonProperty("admarket_account")]
        public AdAccount? AdmarketAccount { get; set; }

        [JsonProperty("app_id")]
        public string? AppId { get; set; }

        [JsonProperty("columns")]
        public List<Dictionary<string, string>>? Columns { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("owner")]
        public User? Owner { get; set; }

        [JsonProperty("page")]
        public string? Page { get; set; }

        [JsonProperty("report")]
        public string? Report { get; set; }

        [JsonProperty("tab")]
        public string? Tab { get; set; }

        [JsonProperty("view")]
        public string? View { get; set; }

        public AdColumnSizes()
        {
        }

        public AdColumnSizes(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
