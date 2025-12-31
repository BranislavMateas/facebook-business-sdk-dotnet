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
    public class AdAccountUserPermissions : APINode
    {
        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("business_persona")]
        public Object? BusinessPersona { get; set; }

        [JsonProperty("created_by")]
        public User? CreatedBy { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("email")]
        public string? Email { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("tasks")]
        public List<string>? Tasks { get; set; }

        [JsonProperty("updated_by")]
        public User? UpdatedBy { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("user")]
        public User? User { get; set; }

        public AdAccountUserPermissions()
        {
        }

    }
}
