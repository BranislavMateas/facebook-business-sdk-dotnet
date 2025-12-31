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
    public class LiveVideoAdBreakConfig : APINode
    {
        [JsonProperty("default_ad_break_duration")]
        public long? DefaultAdBreakDuration { get; set; }

        [JsonProperty("failure_reason_polling_interval")]
        public long? FailureReasonPollingInterval { get; set; }

        [JsonProperty("first_break_eligible_secs")]
        public long? FirstBreakEligibleSecs { get; set; }

        [JsonProperty("guide_url")]
        public string? GuideUrl { get; set; }

        [JsonProperty("is_eligible_to_onboard")]
        public bool? IsEligibleToOnboard { get; set; }

        [JsonProperty("is_enabled")]
        public bool? IsEnabled { get; set; }

        [JsonProperty("onboarding_url")]
        public string? OnboardingUrl { get; set; }

        [JsonProperty("preparing_duration")]
        public long? PreparingDuration { get; set; }

        [JsonProperty("time_between_ad_breaks_secs")]
        public long? TimeBetweenAdBreaksSecs { get; set; }

        [JsonProperty("viewer_count_threshold")]
        public long? ViewerCountThreshold { get; set; }

        public LiveVideoAdBreakConfig()
        {
        }

    }
}
