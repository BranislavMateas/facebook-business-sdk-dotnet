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
    public class BAPIDomain : APINode
    {
        [JsonProperty("domain")]
        public string? Domain { get; set; }

        [JsonProperty("in_cool_down_until")]
        public long? InCoolDownUntil { get; set; }

        [JsonProperty("is_eligible_for_vo")]
        public bool? IsEligibleForVo { get; set; }

        [JsonProperty("is_in_cool_down")]
        public bool? IsInCoolDown { get; set; }

        public BAPIDomain()
        {
        }

    }
}
