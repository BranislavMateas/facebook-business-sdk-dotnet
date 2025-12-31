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
    public class CustomAudienceIntegrityFlagsAndAppealStatus : APINode
    {
        [JsonProperty("closeout_time")]
        public long? CloseoutTime { get; set; }

        [JsonProperty("days_until_enforcement")]
        public long? DaysUntilEnforcement { get; set; }

        [JsonProperty("flagged_fields")]
        public List<string>? FlaggedFields { get; set; }

        [JsonProperty("is_enforcement_rolled_out")]
        public bool? IsEnforcementRolledOut { get; set; }

        [JsonProperty("latest_appeal_requestor")]
        public string? LatestAppealRequestor { get; set; }

        [JsonProperty("latest_appeal_time")]
        public long? LatestAppealTime { get; set; }

        [JsonProperty("restriction_status")]
        public string? RestrictionStatus { get; set; }

        public CustomAudienceIntegrityFlagsAndAppealStatus()
        {
        }

    }
}
