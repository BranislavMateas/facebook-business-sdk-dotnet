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
    public class CTXPartnerAppWelcomeMessageFlow : APINode
    {
        [JsonProperty("compatible_platforms")]
        public List<string>? CompatiblePlatforms { get; set; }

        [JsonProperty("eligible_platforms")]
        public List<string>? EligiblePlatforms { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_ig_only_flow")]
        public bool? IsIgOnlyFlow { get; set; }

        [JsonProperty("is_used_in_ad")]
        public bool? IsUsedInAd { get; set; }

        [JsonProperty("last_update_time")]
        public string? LastUpdateTime { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("welcome_message_flow")]
        public string? WelcomeMessageFlow { get; set; }

        [JsonProperty("welcome_message_sequence")]
        public string? WelcomeMessageSequence { get; set; }

        public CTXPartnerAppWelcomeMessageFlow()
        {
        }

        public CTXPartnerAppWelcomeMessageFlow(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
