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
    public class BCPCampaign : APINode
    {
        [JsonProperty("ads_permission_required")]
        public bool? AdsPermissionRequired { get; set; }

        [JsonProperty("application_deadline")]
        public string? ApplicationDeadline { get; set; }

        [JsonProperty("campaign_goal")]
        public string? CampaignGoal { get; set; }

        [JsonProperty("campaign_goal_other")]
        public string? CampaignGoalOther { get; set; }

        [JsonProperty("content_delivery_deadline")]
        public string? ContentDeliveryDeadline { get; set; }

        [JsonProperty("content_delivery_start_date")]
        public string? ContentDeliveryStartDate { get; set; }

        [JsonProperty("content_requirements")]
        public List<Dictionary<string, long>>? ContentRequirements { get; set; }

        [JsonProperty("content_requirements_description")]
        public string? ContentRequirementsDescription { get; set; }

        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("deal_negotiation_type")]
        public string? DealNegotiationType { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("has_free_product")]
        public bool? HasFreeProduct { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("payment_amount_for_ads")]
        public long? PaymentAmountForAds { get; set; }

        [JsonProperty("payment_amount_for_content")]
        public long? PaymentAmountForContent { get; set; }

        [JsonProperty("payment_description")]
        public string? PaymentDescription { get; set; }

        public BCPCampaign()
        {
        }

        public BCPCampaign(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
