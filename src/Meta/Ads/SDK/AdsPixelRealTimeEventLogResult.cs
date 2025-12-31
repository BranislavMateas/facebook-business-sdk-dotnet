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
    public class AdsPixelRealTimeEventLogResult : APINode
    {
        [JsonProperty("data_json")]
        public string? DataJson { get; set; }

        [JsonProperty("dedup_data")]
        public string? DedupData { get; set; }

        [JsonProperty("device_type")]
        public string? DeviceType { get; set; }

        [JsonProperty("domain_control_rule_rejection")]
        public string? DomainControlRuleRejection { get; set; }

        [JsonProperty("event")]
        public string? Event { get; set; }

        [JsonProperty("event_detection_method")]
        public string? EventDetectionMethod { get; set; }

        [JsonProperty("in_iframe")]
        public bool? InIframe { get; set; }

        [JsonProperty("matched_rule_conditions")]
        public string? MatchedRuleConditions { get; set; }

        [JsonProperty("resolved_link")]
        public string? ResolvedLink { get; set; }

        [JsonProperty("source_rule_condition")]
        public string? SourceRuleCondition { get; set; }

        [JsonProperty("timestamp")]
        public string? Timestamp { get; set; }

        [JsonProperty("trace_id")]
        public string? TraceId { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        public AdsPixelRealTimeEventLogResult()
        {
        }

    }
}
