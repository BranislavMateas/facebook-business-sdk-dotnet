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
    public class ALMAdAccountInfo : APINode
    {
        [JsonProperty("ad_account_id")]
        public string? AdAccountId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("managed_by")]
        public string? ManagedBy { get; set; }

        [JsonProperty("owned_by")]
        public string? OwnedBy { get; set; }

        [JsonProperty("parent_advertiser_id")]
        public string? ParentAdvertiserId { get; set; }

        [JsonProperty("sub_vertical")]
        public string? SubVertical { get; set; }

        [JsonProperty("tag")]
        public List<string>? Tag { get; set; }

        [JsonProperty("user_ids")]
        public List<string>? UserIds { get; set; }

        [JsonProperty("vertical")]
        public string? Vertical { get; set; }

        public ALMAdAccountInfo()
        {
        }

        public ALMAdAccountInfo(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
