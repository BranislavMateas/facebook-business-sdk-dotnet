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
    public class URL : APINode
    {
        [JsonProperty("engagement")]
        public Object? Engagement { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("og_object")]
        public Object? OgObject { get; set; }

        [JsonProperty("ownership_permissions")]
        public Object? OwnershipPermissions { get; set; }

        [JsonProperty("scopes")]
        public Object? Scopes { get; set; }

        public URL()
        {
        }

        public URL(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Scopes
        {
            public const string NewsTab = "NEWS_TAB";
            public const string NewsTabDevEnv = "NEWS_TAB_DEV_ENV";
        }

    }
}
