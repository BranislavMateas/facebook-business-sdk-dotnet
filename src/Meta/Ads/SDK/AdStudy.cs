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
    public class AdStudy : APINode
    {
        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("canceled_time")]
        public string? CanceledTime { get; set; }

        [JsonProperty("client_business")]
        public Business? ClientBusiness { get; set; }

        [JsonProperty("cooldown_start_time")]
        public string? CooldownStartTime { get; set; }

        [JsonProperty("created_by")]
        public User? CreatedBy { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("measurement_contact")]
        public User? MeasurementContact { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("observation_end_time")]
        public string? ObservationEndTime { get; set; }

        [JsonProperty("results_first_available_date")]
        public string? ResultsFirstAvailableDate { get; set; }

        [JsonProperty("sales_contact")]
        public User? SalesContact { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("updated_by")]
        public User? UpdatedBy { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        public AdStudy()
        {
        }

        public AdStudy(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Type
        {
            public const string BackendAbTesting = "BACKEND_AB_TESTING";
            public const string ContinuousLiftConfig = "CONTINUOUS_LIFT_CONFIG";
            public const string CreativeSpendEnforcement = "CREATIVE_SPEND_ENFORCEMENT";
            public const string GeoLift = "GEO_LIFT";
            public const string Lift = "LIFT";
            public const string SplitTest = "SPLIT_TEST";
        }

        public async Task<AdStudy> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "ad_studies";
            return await ((Business)APINode.FromId(parentId, typeof(Business), this.Context)).CreateAdStudyAsync(fields, parameters);
        }

    }
}
