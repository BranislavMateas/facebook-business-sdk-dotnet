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
    public class ReachFrequencyActivity : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("campaign_active")]
        public bool? CampaignActive { get; set; }

        [JsonProperty("campaign_started")]
        public bool? CampaignStarted { get; set; }

        [JsonProperty("creative_uploaded")]
        public bool? CreativeUploaded { get; set; }

        [JsonProperty("io_approved")]
        public bool? IoApproved { get; set; }

        [JsonProperty("sf_link")]
        public string? SfLink { get; set; }

        public ReachFrequencyActivity()
        {
        }

    }
}
