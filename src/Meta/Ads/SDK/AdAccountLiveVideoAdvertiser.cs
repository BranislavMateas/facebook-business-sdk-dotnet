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
    public class AdAccountLiveVideoAdvertiser : APINode
    {
        [JsonProperty("is_lva_toggle_on")]
        public bool? IsLvaToggleOn { get; set; }

        [JsonProperty("lva_default_budget")]
        public long? LvaDefaultBudget { get; set; }

        [JsonProperty("lva_default_duration_s")]
        public long? LvaDefaultDurationS { get; set; }

        [JsonProperty("should_default_current_live")]
        public bool? ShouldDefaultCurrentLive { get; set; }

        [JsonProperty("should_default_scheduled_live")]
        public bool? ShouldDefaultScheduledLive { get; set; }

        [JsonProperty("should_default_toggle_on_from_model")]
        public bool? ShouldDefaultToggleOnFromModel { get; set; }

        [JsonProperty("should_show_lva_toggle")]
        public bool? ShouldShowLvaToggle { get; set; }

        public AdAccountLiveVideoAdvertiser()
        {
        }

    }
}
