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
    public class ScheduledPost : APINode
    {
        [JsonProperty("admin_creator")]
        public User? AdminCreator { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("feed_audience_description")]
        public string? FeedAudienceDescription { get; set; }

        [JsonProperty("feed_targeting")]
        public Targeting? FeedTargeting { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_post_in_good_state")]
        public bool? IsPostInGoodState { get; set; }

        [JsonProperty("message")]
        public string? Message { get; set; }

        [JsonProperty("modified_time")]
        public string? ModifiedTime { get; set; }

        [JsonProperty("og_action_summary")]
        public string? OgActionSummary { get; set; }

        [JsonProperty("permalink_url")]
        public string? PermalinkUrl { get; set; }

        [JsonProperty("place")]
        public Place? Place { get; set; }

        [JsonProperty("privacy_description")]
        public string? PrivacyDescription { get; set; }

        [JsonProperty("scheduled_failure_notice")]
        public string? ScheduledFailureNotice { get; set; }

        [JsonProperty("scheduled_publish_time")]
        public string? ScheduledPublishTime { get; set; }

        [JsonProperty("story_token")]
        public string? StoryToken { get; set; }

        [JsonProperty("thumbnail")]
        public string? Thumbnail { get; set; }

        [JsonProperty("video_id")]
        public string? VideoId { get; set; }

        public ScheduledPost()
        {
        }

    }
}
