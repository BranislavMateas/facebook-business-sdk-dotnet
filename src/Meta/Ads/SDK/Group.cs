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
    public class Group : APINode
    {
        [JsonProperty("archived")]
        public bool? Archived { get; set; }

        [JsonProperty("cover")]
        public CoverPhoto? Cover { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("email")]
        public string? Email { get; set; }

        [JsonProperty("icon")]
        public string? Icon { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("install")]
        public Object? Install { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("member_count")]
        public long? MemberCount { get; set; }

        [JsonProperty("member_request_count")]
        public long? MemberRequestCount { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("parent")]
        public Object? Parent { get; set; }

        [JsonProperty("permissions")]
        public List<string>? Permissions { get; set; }

        [JsonProperty("privacy")]
        public string? Privacy { get; set; }

        [JsonProperty("purpose")]
        public string? Purpose { get; set; }

        [JsonProperty("subdomain")]
        public string? Subdomain { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("venue")]
        public Location? Venue { get; set; }

        public Group()
        {
        }

        public Group(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class JoinSetting
        {
            public const string AdminOnly = "ADMIN_ONLY";
            public const string Anyone = "ANYONE";
            public const string None = "NONE";
        }

        public class PostPermissions
        {
            public const string AdminOnly = "ADMIN_ONLY";
            public const string Anyone = "ANYONE";
            public const string None = "NONE";
        }

        public class Purpose
        {
            public const string Casual = "CASUAL";
            public const string Coworkers = "COWORKERS";
            public const string Custom = "CUSTOM";
            public const string ForSale = "FOR_SALE";
            public const string ForWork = "FOR_WORK";
            public const string Game = "GAME";
            public const string HealthSupport = "HEALTH_SUPPORT";
            public const string Jobs = "JOBS";
            public const string Learning = "LEARNING";
            public const string None = "NONE";
            public const string Parenting = "PARENTING";
            public const string Streamer = "STREAMER";
            public const string WorkAnnouncement = "WORK_ANNOUNCEMENT";
            public const string WorkDemoGroup = "WORK_DEMO_GROUP";
            public const string WorkDiscussion = "WORK_DISCUSSION";
            public const string WorkEphemeral = "WORK_EPHEMERAL";
            public const string WorkFeedback = "WORK_FEEDBACK";
            public const string WorkForSale = "WORK_FOR_SALE";
            public const string WorkGarden = "WORK_GARDEN";
            public const string WorkIntegrity = "WORK_INTEGRITY";
            public const string WorkLearning = "WORK_LEARNING";
            public const string WorkMentorship = "WORK_MENTORSHIP";
            public const string WorkMultiCompany = "WORK_MULTI_COMPANY";
            public const string WorkRecruiting = "WORK_RECRUITING";
            public const string WorkSocial = "WORK_SOCIAL";
            public const string WorkStages = "WORK_STAGES";
            public const string WorkTeam = "WORK_TEAM";
            public const string WorkTeamwork = "WORK_TEAMWORK";
        }

        public class GroupType
        {
            public const string Casual = "CASUAL";
            public const string Coworkers = "COWORKERS";
            public const string Custom = "CUSTOM";
            public const string ForSale = "FOR_SALE";
            public const string ForWork = "FOR_WORK";
            public const string Game = "GAME";
            public const string HealthSupport = "HEALTH_SUPPORT";
            public const string Jobs = "JOBS";
            public const string Learning = "LEARNING";
            public const string None = "NONE";
            public const string Parenting = "PARENTING";
            public const string Streamer = "STREAMER";
            public const string WorkAnnouncement = "WORK_ANNOUNCEMENT";
            public const string WorkDemoGroup = "WORK_DEMO_GROUP";
            public const string WorkDiscussion = "WORK_DISCUSSION";
            public const string WorkEphemeral = "WORK_EPHEMERAL";
            public const string WorkFeedback = "WORK_FEEDBACK";
            public const string WorkForSale = "WORK_FOR_SALE";
            public const string WorkGarden = "WORK_GARDEN";
            public const string WorkIntegrity = "WORK_INTEGRITY";
            public const string WorkLearning = "WORK_LEARNING";
            public const string WorkMentorship = "WORK_MENTORSHIP";
            public const string WorkMultiCompany = "WORK_MULTI_COMPANY";
            public const string WorkRecruiting = "WORK_RECRUITING";
            public const string WorkSocial = "WORK_SOCIAL";
            public const string WorkStages = "WORK_STAGES";
            public const string WorkTeam = "WORK_TEAM";
            public const string WorkTeamwork = "WORK_TEAMWORK";
        }

        public class IconSize
        {
            public const string 16 = "16";
            public const string 34 = "34";
            public const string 50 = "50";
            public const string 68 = "68";
        }

    }
}
