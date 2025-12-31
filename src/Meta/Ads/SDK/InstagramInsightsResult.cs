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
    public class InstagramInsightsResult : APINode
    {
        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("period")]
        public string? Period { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("total_value")]
        public Object? TotalValue { get; set; }

        [JsonProperty("values")]
        public List<InstagramInsightsValue>? Values { get; set; }

        public InstagramInsightsResult()
        {
        }

        public class Breakdown
        {
            public const string ActionType = "action_type";
            public const string FollowType = "follow_type";
            public const string StoryNavigationActionType = "story_navigation_action_type";
            public const string SurfaceType = "surface_type";
        }

        public class Metric
        {
            public const string ClipsReplaysCount = "clips_replays_count";
            public const string Comments = "comments";
            public const string Follows = "follows";
            public const string IgReelsAggregatedAllPlaysCount = "ig_reels_aggregated_all_plays_count";
            public const string IgReelsAvgWatchTime = "ig_reels_avg_watch_time";
            public const string IgReelsVideoViewTotalTime = "ig_reels_video_view_total_time";
            public const string Impressions = "impressions";
            public const string Likes = "likes";
            public const string Navigation = "navigation";
            public const string Plays = "plays";
            public const string ProfileActivity = "profile_activity";
            public const string ProfileVisits = "profile_visits";
            public const string Reach = "reach";
            public const string Replies = "replies";
            public const string Saved = "saved";
            public const string Shares = "shares";
            public const string TotalInteractions = "total_interactions";
            public const string VideoViews = "video_views";
            public const string Views = "views";
        }

        public class Period
        {
            public const string Day = "day";
            public const string Days28 = "days_28";
            public const string Lifetime = "lifetime";
            public const string Month = "month";
            public const string TotalOverRange = "total_over_range";
            public const string Week = "week";
        }

        public class MetricType
        {
            public const string Default = "default";
            public const string TimeSeries = "time_series";
            public const string TotalValue = "total_value";
        }

        public class Timeframe
        {
            public const string Last14Days = "last_14_days";
            public const string Last30Days = "last_30_days";
            public const string Last90Days = "last_90_days";
            public const string PrevMonth = "prev_month";
            public const string ThisMonth = "this_month";
            public const string ThisWeek = "this_week";
        }

    }
}
