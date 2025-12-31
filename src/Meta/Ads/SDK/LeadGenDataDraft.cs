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
    public class LeadGenDataDraft : APINode
    {
        [JsonProperty("block_display_for_non_targeted_viewer")]
        public bool? BlockDisplayForNonTargetedViewer { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("disqualified_end_component")]
        public Object? DisqualifiedEndComponent { get; set; }

        [JsonProperty("follow_up_action_url")]
        public string? FollowUpActionUrl { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_optimized_for_quality")]
        public bool? IsOptimizedForQuality { get; set; }

        [JsonProperty("legal_content")]
        public Object? LegalContent { get; set; }

        [JsonProperty("locale")]
        public string? Locale { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("page")]
        public Page? Page { get; set; }

        [JsonProperty("question_page_custom_headline")]
        public string? QuestionPageCustomHeadline { get; set; }

        [JsonProperty("questions")]
        public List<LeadGenDraftQuestion>? Questions { get; set; }

        [JsonProperty("should_enforce_work_email")]
        public bool? ShouldEnforceWorkEmail { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("thank_you_page")]
        public Object? ThankYouPage { get; set; }

        [JsonProperty("tracking_parameters")]
        public List<Dictionary<string, string>>? TrackingParameters { get; set; }

        public LeadGenDataDraft()
        {
        }

        public LeadGenDataDraft(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
