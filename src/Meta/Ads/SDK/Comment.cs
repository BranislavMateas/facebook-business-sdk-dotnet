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
    public class Comment : APINode
    {
        [JsonProperty("admin_creator")]
        public User? AdminCreator { get; set; }

        [JsonProperty("application")]
        public Application? Application { get; set; }

        [JsonProperty("attachment")]
        public Object? Attachment { get; set; }

        [JsonProperty("can_comment")]
        public bool? CanComment { get; set; }

        [JsonProperty("can_hide")]
        public bool? CanHide { get; set; }

        [JsonProperty("can_like")]
        public bool? CanLike { get; set; }

        [JsonProperty("can_remove")]
        public bool? CanRemove { get; set; }

        [JsonProperty("can_reply_privately")]
        public bool? CanReplyPrivately { get; set; }

        [JsonProperty("comment_count")]
        public long? CommentCount { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("from")]
        public Object? From { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_hidden")]
        public bool? IsHidden { get; set; }

        [JsonProperty("is_private")]
        public bool? IsPrivate { get; set; }

        [JsonProperty("like_count")]
        public long? LikeCount { get; set; }

        [JsonProperty("live_broadcast_timestamp")]
        public long? LiveBroadcastTimestamp { get; set; }

        [JsonProperty("message")]
        public string? Message { get; set; }

        [JsonProperty("message_tags")]
        public List<EntityAtTextRange>? MessageTags { get; set; }

        [JsonProperty("object")]
        public Object? Object { get; set; }

        [JsonProperty("parent")]
        public Comment? Parent { get; set; }

        [JsonProperty("permalink_url")]
        public string? PermalinkUrl { get; set; }

        [JsonProperty("private_reply_conversation")]
        public Object? PrivateReplyConversation { get; set; }

        [JsonProperty("user_likes")]
        public bool? UserLikes { get; set; }

        public Comment()
        {
        }

        public Comment(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Order
        {
            public const string Chronological = "chronological";
            public const string ReverseChronological = "reverse_chronological";
        }

        public class CommentPrivacyValue
        {
            public const string DeclinedByAdminAssistant = "DECLINED_BY_ADMIN_ASSISTANT";
            public const string DefaultPrivacy = "DEFAULT_PRIVACY";
            public const string FriendsAndPostOwner = "FRIENDS_AND_POST_OWNER";
            public const string FriendsOnly = "FRIENDS_ONLY";
            public const string GraphqlMultipleValueHackDoNotUse = "GRAPHQL_MULTIPLE_VALUE_HACK_DO_NOT_USE";
            public const string OwnerOrCommenter = "OWNER_OR_COMMENTER";
            public const string PendingApproval = "PENDING_APPROVAL";
            public const string RemovedByAdminAssistant = "REMOVED_BY_ADMIN_ASSISTANT";
            public const string SideConversation = "SIDE_CONVERSATION";
            public const string SideConversationAndPostOwner = "SIDE_CONVERSATION_AND_POST_OWNER";
            public const string SpotlightTab = "SPOTLIGHT_TAB";
        }

        public class Filter
        {
            public const string Stream = "stream";
            public const string Toplevel = "toplevel";
        }

        public class LiveFilter
        {
            public const string FilterLowQuality = "filter_low_quality";
            public const string NoFilter = "no_filter";
        }

    }
}
