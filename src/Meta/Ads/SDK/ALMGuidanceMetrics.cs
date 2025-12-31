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
    public class ALMGuidanceMetrics : APINode
    {
        [JsonProperty("ad_account_id")]
        public string? AdAccountId { get; set; }

        [JsonProperty("adopted_objects")]
        public List<Object>? AdoptedObjects { get; set; }

        [JsonProperty("guidance_name")]
        public string? GuidanceName { get; set; }

        [JsonProperty("guidance_type")]
        public string? GuidanceType { get; set; }

        [JsonProperty("l28_adoption")]
        public long? L28Adoption { get; set; }

        [JsonProperty("l28_available")]
        public long? L28Available { get; set; }

        [JsonProperty("l28_click")]
        public long? L28Click { get; set; }

        [JsonProperty("l28_conversion")]
        public long? L28Conversion { get; set; }

        [JsonProperty("l28_has_click")]
        public bool? L28HasClick { get; set; }

        [JsonProperty("l28_has_impression")]
        public bool? L28HasImpression { get; set; }

        [JsonProperty("l28_impression")]
        public long? L28Impression { get; set; }

        [JsonProperty("l28_is_actioned")]
        public bool? L28IsActioned { get; set; }

        [JsonProperty("l28_is_adopted")]
        public bool? L28IsAdopted { get; set; }

        [JsonProperty("l28_is_available")]
        public bool? L28IsAvailable { get; set; }

        [JsonProperty("l28_is_pitched")]
        public bool? L28IsPitched { get; set; }

        [JsonProperty("l28_pitch")]
        public long? L28Pitch { get; set; }

        [JsonProperty("l28d_adopted_revenue")]
        public double? L28dAdoptedRevenue { get; set; }

        [JsonProperty("last_actioned_ds")]
        public string? LastActionedDs { get; set; }

        [JsonProperty("last_adopted_ds")]
        public string? LastAdoptedDs { get; set; }

        [JsonProperty("last_pitch_ds")]
        public string? LastPitchDs { get; set; }

        [JsonProperty("parent_advertiser_id")]
        public string? ParentAdvertiserId { get; set; }

        [JsonProperty("report_ds")]
        public string? ReportDs { get; set; }

        public ALMGuidanceMetrics()
        {
        }

    }
}
