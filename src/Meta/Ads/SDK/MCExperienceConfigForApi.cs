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
    public class MCExperienceConfigForApi : APINode
    {
        [JsonProperty("is_campaign_enabled")]
        public bool? IsCampaignEnabled { get; set; }

        [JsonProperty("is_terms_signed")]
        public bool? IsTermsSigned { get; set; }

        [JsonProperty("is_user_manually_toggle_mc_off")]
        public bool? IsUserManuallyToggleMcOff { get; set; }

        [JsonProperty("merchant_type")]
        public string? MerchantType { get; set; }

        public MCExperienceConfigForApi()
        {
        }

    }
}
