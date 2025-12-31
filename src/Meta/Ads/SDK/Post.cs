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
    public class Post : APINode
    {
        [JsonProperty("actions")]
        public List<object>? Actions { get; set; }

        [JsonProperty("admin_creator")]
        public Object? AdminCreator { get; set; }

        [JsonProperty("allowed_advertising_objectives")]
        public List<string>? AllowedAdvertisingObjectives { get; set; }

        [JsonProperty("application")]
        public Application? Application { get; set; }

        [JsonProperty("backdated_time")]
        public string? BackdatedTime { get; set; }

        [JsonProperty("call_to_action")]
        public Object? CallToAction { get; set; }

        [JsonProperty("can_reply_privately")]
        public bool? CanReplyPrivately { get; set; }

        [JsonProperty("caption")]
        public string? Caption { get; set; }

        [JsonProperty("child_attachments")]
        public List<object>? ChildAttachments { get; set; }

        [JsonProperty("comments_mirroring_domain")]
        public string? CommentsMirroringDomain { get; set; }

        [JsonProperty("coordinates")]
        public Object? Coordinates { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("event")]
        public Event? Event { get; set; }

        [JsonProperty("expanded_height")]
        public long? ExpandedHeight { get; set; }

        [JsonProperty("expanded_width")]
        public long? ExpandedWidth { get; set; }

        [JsonProperty("feed_targeting")]
        public Object? FeedTargeting { get; set; }

        [JsonProperty("from")]
        public Object? From { get; set; }

        [JsonProperty("full_picture")]
        public string? FullPicture { get; set; }

        [JsonProperty("height")]
        public long? Height { get; set; }

        [JsonProperty("icon")]
        public string? Icon { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("instagram_eligibility")]
        public string? InstagramEligibility { get; set; }

        [JsonProperty("is_app_share")]
        public bool? IsAppShare { get; set; }

        [JsonProperty("is_eligible_for_promotion")]
        public bool? IsEligibleForPromotion { get; set; }

        [JsonProperty("is_expired")]
        public bool? IsExpired { get; set; }

        [JsonProperty("is_hidden")]
        public bool? IsHidden { get; set; }

        [JsonProperty("is_inline_created")]
        public bool? IsInlineCreated { get; set; }

        [JsonProperty("is_instagram_eligible")]
        public bool? IsInstagramEligible { get; set; }

        [JsonProperty("is_popular")]
        public bool? IsPopular { get; set; }

        [JsonProperty("is_published")]
        public bool? IsPublished { get; set; }

        [JsonProperty("is_spherical")]
        public bool? IsSpherical { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("message")]
        public string? Message { get; set; }

        [JsonProperty("message_tags")]
        public List<object>? MessageTags { get; set; }

        [JsonProperty("multi_share_end_card")]
        public bool? MultiShareEndCard { get; set; }

        [JsonProperty("multi_share_optimized")]
        public bool? MultiShareOptimized { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("object_id")]
        public string? ObjectId { get; set; }

        [JsonProperty("parent_id")]
        public string? ParentId { get; set; }

        [JsonProperty("permalink_url")]
        public string? PermalinkUrl { get; set; }

        [JsonProperty("picture")]
        public string? Picture { get; set; }

        [JsonProperty("place")]
        public Place? Place { get; set; }

        [JsonProperty("privacy")]
        public Privacy? Privacy { get; set; }

        [JsonProperty("promotable_id")]
        public string? PromotableId { get; set; }

        [JsonProperty("promotion_status")]
        public string? PromotionStatus { get; set; }

        [JsonProperty("properties")]
        public List<object>? Properties { get; set; }

        [JsonProperty("scheduled_publish_time")]
        public double? ScheduledPublishTime { get; set; }

        [JsonProperty("shares")]
        public Object? Shares { get; set; }

        [JsonProperty("source")]
        public string? Source { get; set; }

        [JsonProperty("status_type")]
        public string? StatusType { get; set; }

        [JsonProperty("story")]
        public string? Story { get; set; }

        [JsonProperty("story_tags")]
        public List<object>? StoryTags { get; set; }

        [JsonProperty("subscribed")]
        public bool? Subscribed { get; set; }

        [JsonProperty("target")]
        public Profile? Target { get; set; }

        [JsonProperty("targeting")]
        public Object? Targeting { get; set; }

        [JsonProperty("timeline_visibility")]
        public string? TimelineVisibility { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("via")]
        public Object? Via { get; set; }

        [JsonProperty("video_buying_eligibility")]
        public List<string>? VideoBuyingEligibility { get; set; }

        [JsonProperty("width")]
        public long? Width { get; set; }

        public Post()
        {
        }

        public Post(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class BackdatedTimeGranularity
        {
            public const string Day = "day";
            public const string Hour = "hour";
            public const string Min = "min";
            public const string Month = "month";
            public const string None = "none";
            public const string Year = "year";
        }

        public class Formatting
        {
            public const string Markdown = "MARKDOWN";
            public const string Plaintext = "PLAINTEXT";
        }

        public class PlaceAttachmentSetting
        {
            public const string 1 = "1";
            public const string 2 = "2";
        }

        public class PostSurfacesBlacklist
        {
            public const string 1 = "1";
            public const string 2 = "2";
            public const string 3 = "3";
            public const string 4 = "4";
            public const string 5 = "5";
        }

        public class PostingToRedspace
        {
            public const string Disabled = "disabled";
            public const string Enabled = "enabled";
        }

        public class TargetSurface
        {
            public const string Story = "STORY";
            public const string Timeline = "TIMELINE";
        }

        public class UnpublishedContentType
        {
            public const string AdsPost = "ADS_POST";
            public const string Draft = "DRAFT";
            public const string InlineCreated = "INLINE_CREATED";
            public const string Published = "PUBLISHED";
            public const string ReviewableBrandedContent = "REVIEWABLE_BRANDED_CONTENT";
            public const string Scheduled = "SCHEDULED";
            public const string ScheduledRecurring = "SCHEDULED_RECURRING";
        }

        public class FeedStoryVisibility
        {
            public const string Hidden = "hidden";
            public const string Visible = "visible";
        }

        public class TimelineVisibility
        {
            public const string ForcedAllow = "forced_allow";
            public const string Hidden = "hidden";
            public const string Normal = "normal";
        }

    }
}
