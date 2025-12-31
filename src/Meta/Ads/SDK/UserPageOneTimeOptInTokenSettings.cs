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
    public class UserPageOneTimeOptInTokenSettings : APINode
    {
        [JsonProperty("creation_timestamp")]
        public long? CreationTimestamp { get; set; }

        [JsonProperty("custom_audience_ids")]
        public List<string>? CustomAudienceIds { get; set; }

        [JsonProperty("next_eligible_time")]
        public long? NextEligibleTime { get; set; }

        [JsonProperty("next_eligible_time_for_paid_messaging")]
        public long? NextEligibleTimeForPaidMessaging { get; set; }

        [JsonProperty("notification_messages_frequency")]
        public string? NotificationMessagesFrequency { get; set; }

        [JsonProperty("notification_messages_reoptin")]
        public string? NotificationMessagesReoptin { get; set; }

        [JsonProperty("notification_messages_timezone")]
        public string? NotificationMessagesTimezone { get; set; }

        [JsonProperty("notification_messages_token")]
        public string? NotificationMessagesToken { get; set; }

        [JsonProperty("recipient_id")]
        public string? RecipientId { get; set; }

        [JsonProperty("token_expiry_timestamp")]
        public long? TokenExpiryTimestamp { get; set; }

        [JsonProperty("topic_title")]
        public string? TopicTitle { get; set; }

        [JsonProperty("user_token_status")]
        public string? UserTokenStatus { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        public UserPageOneTimeOptInTokenSettings()
        {
        }

        public UserPageOneTimeOptInTokenSettings(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
