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
    public class FundraiserPersonToCharity : APINode
    {
        [JsonProperty("amount_raised")]
        public long? AmountRaised { get; set; }

        [JsonProperty("charity_id")]
        public string? CharityId { get; set; }

        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("donations_count")]
        public long? DonationsCount { get; set; }

        [JsonProperty("donors_count")]
        public long? DonorsCount { get; set; }

        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("external_amount_raised")]
        public long? ExternalAmountRaised { get; set; }

        [JsonProperty("external_donations_count")]
        public long? ExternalDonationsCount { get; set; }

        [JsonProperty("external_donors_count")]
        public long? ExternalDonorsCount { get; set; }

        [JsonProperty("external_event_name")]
        public string? ExternalEventName { get; set; }

        [JsonProperty("external_event_start_time")]
        public string? ExternalEventStartTime { get; set; }

        [JsonProperty("external_event_uri")]
        public string? ExternalEventUri { get; set; }

        [JsonProperty("external_fundraiser_uri")]
        public string? ExternalFundraiserUri { get; set; }

        [JsonProperty("external_id")]
        public string? ExternalId { get; set; }

        [JsonProperty("goal_amount")]
        public long? GoalAmount { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("internal_amount_raised")]
        public long? InternalAmountRaised { get; set; }

        [JsonProperty("internal_donations_count")]
        public long? InternalDonationsCount { get; set; }

        [JsonProperty("internal_donors_count")]
        public long? InternalDonorsCount { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("uri")]
        public string? Uri { get; set; }

        public FundraiserPersonToCharity()
        {
        }

        public FundraiserPersonToCharity(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class FundraiserType
        {
            public const string PersonForCharity = "person_for_charity";
        }

    }
}
