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
    public class AnalyticsSegment : APINode
    {
        [JsonProperty("custom_audience_ineligiblity_reasons")]
        public List<string>? CustomAudienceIneligiblityReasons { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("estimated_custom_audience_size")]
        public long? EstimatedCustomAudienceSize { get; set; }

        [JsonProperty("event_info_rules")]
        public List<Object>? EventInfoRules { get; set; }

        [JsonProperty("event_rules")]
        public List<Object>? EventRules { get; set; }

        [JsonProperty("filter_set")]
        public string? FilterSet { get; set; }

        [JsonProperty("has_demographic_rules")]
        public bool? HasDemographicRules { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_all_user")]
        public bool? IsAllUser { get; set; }

        [JsonProperty("is_eligible_for_push_campaign")]
        public bool? IsEligibleForPushCampaign { get; set; }

        [JsonProperty("is_internal")]
        public bool? IsInternal { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("percentile_rules")]
        public List<Object>? PercentileRules { get; set; }

        [JsonProperty("time_last_seen")]
        public long? TimeLastSeen { get; set; }

        [JsonProperty("time_last_updated")]
        public long? TimeLastUpdated { get; set; }

        [JsonProperty("user_property_rules")]
        public List<Object>? UserPropertyRules { get; set; }

        [JsonProperty("web_param_rules")]
        public List<Object>? WebParamRules { get; set; }

        public AnalyticsSegment()
        {
        }

        public AnalyticsSegment(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
