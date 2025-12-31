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
    public class MusicWorkCopyright : APINode
    {
        [JsonProperty("available_ui_actions")]
        public List<string>? AvailableUiActions { get; set; }

        [JsonProperty("claim_status")]
        public string? ClaimStatus { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("displayed_fb_matches_count")]
        public long? DisplayedFbMatchesCount { get; set; }

        [JsonProperty("displayed_ig_matches_count")]
        public long? DisplayedIgMatchesCount { get; set; }

        [JsonProperty("displayed_matches_count")]
        public long? DisplayedMatchesCount { get; set; }

        [JsonProperty("has_rev_share_eligible_isrcs")]
        public bool? HasRevShareEligibleIsrcs { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_linking_required_to_monetize_for_manual_claim")]
        public bool? IsLinkingRequiredToMonetizeForManualClaim { get; set; }

        [JsonProperty("match_rule")]
        public VideoCopyrightRule? MatchRule { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }

        [JsonProperty("update_time")]
        public string? UpdateTime { get; set; }

        public MusicWorkCopyright()
        {
        }

        public MusicWorkCopyright(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
