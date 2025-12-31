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
    public class ManagementSiteLink : APINode
    {
        [JsonProperty("ad_account_id")]
        public string? AdAccountId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("link_domain")]
        public string? LinkDomain { get; set; }

        [JsonProperty("link_hash")]
        public string? LinkHash { get; set; }

        [JsonProperty("link_image_hash")]
        public string? LinkImageHash { get; set; }

        [JsonProperty("link_image_url")]
        public string? LinkImageUrl { get; set; }

        [JsonProperty("link_title")]
        public string? LinkTitle { get; set; }

        [JsonProperty("link_type")]
        public string? LinkType { get; set; }

        [JsonProperty("link_url")]
        public string? LinkUrl { get; set; }

        public ManagementSiteLink()
        {
        }

        public ManagementSiteLink(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
