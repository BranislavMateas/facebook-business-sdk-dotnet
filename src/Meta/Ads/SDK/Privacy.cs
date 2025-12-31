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
    public class Privacy : APINode
    {
        [JsonProperty("allow")]
        public string? Allow { get; set; }

        [JsonProperty("deny")]
        public string? Deny { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("friends")]
        public string? Friends { get; set; }

        [JsonProperty("networks")]
        public string? Networks { get; set; }

        [JsonProperty("value")]
        public string? Value { get; set; }

        public Privacy()
        {
        }

    }
}
