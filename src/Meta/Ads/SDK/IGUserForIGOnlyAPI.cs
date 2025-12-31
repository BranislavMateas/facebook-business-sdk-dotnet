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
    public class IGUserForIGOnlyAPI : APINode
    {
        [JsonProperty("account_type")]
        public string? AccountType { get; set; }

        [JsonProperty("biography")]
        public string? Biography { get; set; }

        [JsonProperty("followers_count")]
        public long? FollowersCount { get; set; }

        [JsonProperty("follows_count")]
        public long? FollowsCount { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("media_count")]
        public long? MediaCount { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("profile_picture_url")]
        public string? ProfilePictureUrl { get; set; }

        [JsonProperty("user_id")]
        public long? UserId { get; set; }

        [JsonProperty("username")]
        public string? Username { get; set; }

        [JsonProperty("website")]
        public string? Website { get; set; }

        public IGUserForIGOnlyAPI()
        {
        }

        public IGUserForIGOnlyAPI(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class MessagingType
        {
            public const string MessageTag = "MESSAGE_TAG";
            public const string Response = "RESPONSE";
            public const string Update = "UPDATE";
            public const string Utility = "UTILITY";
        }

        public class SenderAction
        {
            public const string MarkSeen = "MARK_SEEN";
            public const string React = "REACT";
            public const string TypingOff = "TYPING_OFF";
            public const string TypingOn = "TYPING_ON";
            public const string Unreact = "UNREACT";
        }

        public class Fields
        {
            public const string AccountLinkingUrl = "ACCOUNT_LINKING_URL";
            public const string Commands = "COMMANDS";
            public const string Description = "DESCRIPTION";
            public const string GetStarted = "GET_STARTED";
            public const string Greeting = "GREETING";
            public const string HomeUrl = "HOME_URL";
            public const string IceBreakers = "ICE_BREAKERS";
            public const string PersistentMenu = "PERSISTENT_MENU";
            public const string Platform = "PLATFORM";
            public const string SubjectToNewEuPrivacyRules = "SUBJECT_TO_NEW_EU_PRIVACY_RULES";
            public const string Title = "TITLE";
            public const string WhitelistedDomains = "WHITELISTED_DOMAINS";
        }

        public class SubscribedFields
        {
            public const string CommentPollResponse = "comment_poll_response";
            public const string Comments = "comments";
            public const string CreatorMarketplaceInvitedCreatorOnboarding = "creator_marketplace_invited_creator_onboarding";
            public const string CreatorMarketplaceProjects = "creator_marketplace_projects";
            public const string Delta = "delta";
            public const string Follow = "follow";
            public const string LiveComments = "live_comments";
            public const string Mentions = "mentions";
            public const string MessageEdit = "message_edit";
            public const string MessageReactions = "message_reactions";
            public const string Messages = "messages";
            public const string MessagingHandover = "messaging_handover";
            public const string MessagingOptins = "messaging_optins";
            public const string MessagingPostbacks = "messaging_postbacks";
            public const string MessagingReferral = "messaging_referral";
            public const string MessagingSeen = "messaging_seen";
            public const string OnboardingWelcomeMessageSeries = "onboarding_welcome_message_series";
            public const string ShareToStory = "share_to_story";
            public const string Standby = "standby";
            public const string StoryInsights = "story_insights";
            public const string StoryPollResponse = "story_poll_response";
            public const string StoryReactions = "story_reactions";
        }

        public class EligiblePlatforms
        {
            public const string Instagram = "INSTAGRAM";
            public const string Messenger = "MESSENGER";
            public const string Whatsapp = "WHATSAPP";
        }

    }
}
