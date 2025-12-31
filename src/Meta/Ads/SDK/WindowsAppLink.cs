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
    public class WindowsAppLink : APINode
    {
        [JsonProperty("app_id")]
        public string? AppId { get; set; }

        [JsonProperty("app_name")]
        public string? AppName { get; set; }

        [JsonProperty("package_family_name")]
        public string? PackageFamilyName { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        public WindowsAppLink()
        {
        }

    }
}
