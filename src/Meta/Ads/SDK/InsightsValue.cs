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
    public class InsightsValue : APINode
    {
        [JsonProperty("campaign_id")]
        public string? CampaignId { get; set; }

        [JsonProperty("earning_source")]
        public string? EarningSource { get; set; }

        [JsonProperty("end_time")]
        public string? EndTime { get; set; }

        [JsonProperty("engagement_source")]
        public string? EngagementSource { get; set; }

        [JsonProperty("is_from_ads")]
        public string? IsFromAds { get; set; }

        [JsonProperty("is_from_followers")]
        public string? IsFromFollowers { get; set; }

        [JsonProperty("message_type")]
        public string? MessageType { get; set; }

        [JsonProperty("messaging_channel")]
        public string? MessagingChannel { get; set; }

        [JsonProperty("monetization_tool")]
        public string? MonetizationTool { get; set; }

        [JsonProperty("recurring_notifications_entry_point")]
        public string? RecurringNotificationsEntryPoint { get; set; }

        [JsonProperty("recurring_notifications_frequency")]
        public string? RecurringNotificationsFrequency { get; set; }

        [JsonProperty("recurring_notifications_topic")]
        public string? RecurringNotificationsTopic { get; set; }

        [JsonProperty("start_time")]
        public string? StartTime { get; set; }

        [JsonProperty("value")]
        public Object? Value { get; set; }

        public InsightsValue()
        {
        }

    }
}
