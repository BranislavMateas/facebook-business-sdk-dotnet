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
    public class IGUser : APINode
    {
        [JsonProperty("biography")]
        public string? Biography { get; set; }

        [JsonProperty("business_discovery")]
        public IGUser? BusinessDiscovery { get; set; }

        [JsonProperty("followers_count")]
        public long? FollowersCount { get; set; }

        [JsonProperty("follows_count")]
        public long? FollowsCount { get; set; }

        [JsonProperty("has_profile_pic")]
        public bool? HasProfilePic { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ig_id")]
        public long? IgId { get; set; }

        [JsonProperty("is_published")]
        public bool? IsPublished { get; set; }

        [JsonProperty("legacy_instagram_user_id")]
        public string? LegacyInstagramUserId { get; set; }

        [JsonProperty("media_count")]
        public long? MediaCount { get; set; }

        [JsonProperty("mentioned_comment")]
        public IGComment? MentionedComment { get; set; }

        [JsonProperty("mentioned_media")]
        public IGMedia? MentionedMedia { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("profile_picture_url")]
        public string? ProfilePictureUrl { get; set; }

        [JsonProperty("shopping_product_tag_eligibility")]
        public bool? ShoppingProductTagEligibility { get; set; }

        [JsonProperty("shopping_review_status")]
        public string? ShoppingReviewStatus { get; set; }

        [JsonProperty("username")]
        public string? Username { get; set; }

        [JsonProperty("website")]
        public string? Website { get; set; }

        public IGUser()
        {
        }

        public IGUser(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class NotificationSubtypes
        {
            public const string AfterEvent1day = "AFTER_EVENT_1DAY";
            public const string AfterEvent2day = "AFTER_EVENT_2DAY";
            public const string AfterEvent3day = "AFTER_EVENT_3DAY";
            public const string AfterEvent4day = "AFTER_EVENT_4DAY";
            public const string AfterEvent5day = "AFTER_EVENT_5DAY";
            public const string AfterEvent6day = "AFTER_EVENT_6DAY";
            public const string AfterEvent7day = "AFTER_EVENT_7DAY";
            public const string BeforeEvent15min = "BEFORE_EVENT_15MIN";
            public const string BeforeEvent1day = "BEFORE_EVENT_1DAY";
            public const string BeforeEvent1hour = "BEFORE_EVENT_1HOUR";
            public const string BeforeEvent2day = "BEFORE_EVENT_2DAY";
            public const string EventStart = "EVENT_START";
            public const string Rescheduled = "RESCHEDULED";
        }

    }
}
