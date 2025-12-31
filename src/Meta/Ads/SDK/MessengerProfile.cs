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
    public class MessengerProfile : APINode
    {
        [JsonProperty("account_linking_url")]
        public string? AccountLinkingUrl { get; set; }

        [JsonProperty("commands")]
        public List<Object>? Commands { get; set; }

        [JsonProperty("get_started")]
        public Object? GetStarted { get; set; }

        [JsonProperty("greeting")]
        public List<Object>? Greeting { get; set; }

        [JsonProperty("ice_breakers")]
        public List<Object>? IceBreakers { get; set; }

        [JsonProperty("persistent_menu")]
        public List<Object>? PersistentMenu { get; set; }

        [JsonProperty("subject_to_new_eu_privacy_rules")]
        public bool? SubjectToNewEuPrivacyRules { get; set; }

        [JsonProperty("whitelisted_domains")]
        public List<string>? WhitelistedDomains { get; set; }

        public MessengerProfile()
        {
        }

    }
}
