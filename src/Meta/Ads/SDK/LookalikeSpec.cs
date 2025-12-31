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
    public class LookalikeSpec : APINode
    {
        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("is_created_by_recommended_dfca")]
        public bool? IsCreatedByRecommendedDfca { get; set; }

        [JsonProperty("is_financial_service")]
        public bool? IsFinancialService { get; set; }

        [JsonProperty("is_parent_lal")]
        public bool? IsParentLal { get; set; }

        [JsonProperty("origin")]
        public List<Object>? Origin { get; set; }

        [JsonProperty("origin_event_name")]
        public string? OriginEventName { get; set; }

        [JsonProperty("origin_event_source_name")]
        public string? OriginEventSourceName { get; set; }

        [JsonProperty("origin_event_source_type")]
        public string? OriginEventSourceType { get; set; }

        [JsonProperty("product_set_name")]
        public string? ProductSetName { get; set; }

        [JsonProperty("ratio")]
        public double? Ratio { get; set; }

        [JsonProperty("starting_ratio")]
        public double? StartingRatio { get; set; }

        [JsonProperty("target_countries")]
        public List<string>? TargetCountries { get; set; }

        [JsonProperty("target_country_names")]
        public List<object>? TargetCountryNames { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        public LookalikeSpec()
        {
        }

    }
}
