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
    public class PagePostExperiment : APINode
    {
        [JsonProperty("auto_resolve_settings")]
        public Object? AutoResolveSettings { get; set; }

        [JsonProperty("control_video_id")]
        public string? ControlVideoId { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("creator")]
        public User? Creator { get; set; }

        [JsonProperty("declared_winning_time")]
        public string? DeclaredWinningTime { get; set; }

        [JsonProperty("declared_winning_video_id")]
        public string? DeclaredWinningVideoId { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("experiment_video_ids")]
        public List<string>? ExperimentVideoIds { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("insight_snapshots")]
        public List<Dictionary<string, List<Dictionary<long, Object>>>>? InsightSnapshots { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("optimization_goal")]
        public string? OptimizationGoal { get; set; }

        [JsonProperty("publish_status")]
        public string? PublishStatus { get; set; }

        [JsonProperty("publish_time")]
        public string? PublishTime { get; set; }

        [JsonProperty("scheduled_experiment_timestamp")]
        public string? ScheduledExperimentTimestamp { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        public PagePostExperiment()
        {
        }

        public PagePostExperiment(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class OptimizationGoal
        {
            public const string AutoResolveToControl = "AUTO_RESOLVE_TO_CONTROL";
            public const string AvgTimeWatched = "AVG_TIME_WATCHED";
            public const string Comments = "COMMENTS";
            public const string Impressions = "IMPRESSIONS";
            public const string ImpressionsUnique = "IMPRESSIONS_UNIQUE";
            public const string LinkClicks = "LINK_CLICKS";
            public const string Other = "OTHER";
            public const string Reactions = "REACTIONS";
            public const string ReelsPlays = "REELS_PLAYS";
            public const string Shares = "SHARES";
            public const string VideoViews60s = "VIDEO_VIEWS_60S";
        }

    }
}
