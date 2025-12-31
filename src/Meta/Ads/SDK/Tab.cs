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
    public class Tab : APINode
    {
        [JsonProperty("application")]
        public Application? Application { get; set; }

        [JsonProperty("custom_image_url")]
        public string? CustomImageUrl { get; set; }

        [JsonProperty("custom_name")]
        public string? CustomName { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("image_url")]
        public string? ImageUrl { get; set; }

        [JsonProperty("is_non_connection_landing_tab")]
        public bool? IsNonConnectionLandingTab { get; set; }

        [JsonProperty("is_permanent")]
        public bool? IsPermanent { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("position")]
        public long? Position { get; set; }

        public Tab()
        {
        }

    }
}
