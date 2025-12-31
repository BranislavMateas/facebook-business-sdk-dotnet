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
    public class AppLinks : APINode
    {
        [JsonProperty("android")]
        public List<AndroidAppLink>? Android { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ios")]
        public List<IosAppLink>? Ios { get; set; }

        [JsonProperty("ipad")]
        public List<IosAppLink>? Ipad { get; set; }

        [JsonProperty("iphone")]
        public List<IosAppLink>? Iphone { get; set; }

        [JsonProperty("web")]
        public WebAppLink? Web { get; set; }

        [JsonProperty("windows")]
        public List<WindowsAppLink>? Windows { get; set; }

        [JsonProperty("windows_phone")]
        public List<WindowsPhoneAppLink>? WindowsPhone { get; set; }

        [JsonProperty("windows_universal")]
        public List<WindowsAppLink>? WindowsUniversal { get; set; }

        public AppLinks()
        {
        }

        public AppLinks(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
