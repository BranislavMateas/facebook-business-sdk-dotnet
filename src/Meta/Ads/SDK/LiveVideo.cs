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
    public class LiveVideo : APINode
    {
        [JsonProperty("ad_break_config")]
        public LiveVideoAdBreakConfig? AdBreakConfig { get; set; }

        [JsonProperty("ad_break_failure_reason")]
        public string? AdBreakFailureReason { get; set; }

        [JsonProperty("broadcast_start_time")]
        public string? BroadcastStartTime { get; set; }

        [JsonProperty("copyright")]
        public VideoCopyright? Copyright { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("dash_ingest_url")]
        public string? DashIngestUrl { get; set; }

        [JsonProperty("dash_preview_url")]
        public string? DashPreviewUrl { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("embed_html")]
        public Object? EmbedHtml { get; set; }

        [JsonProperty("from")]
        public Object? From { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ingest_streams")]
        public List<LiveVideoInputStream>? IngestStreams { get; set; }

        [JsonProperty("is_manual_mode")]
        public bool? IsManualMode { get; set; }

        [JsonProperty("is_reference_only")]
        public bool? IsReferenceOnly { get; set; }

        [JsonProperty("live_views")]
        public long? LiveViews { get; set; }

        [JsonProperty("permalink_url")]
        public string? PermalinkUrl { get; set; }

        [JsonProperty("planned_start_time")]
        public string? PlannedStartTime { get; set; }

        [JsonProperty("recommended_encoder_settings")]
        public LiveVideoRecommendedEncoderSettings? RecommendedEncoderSettings { get; set; }

        [JsonProperty("seconds_left")]
        public long? SecondsLeft { get; set; }

        [JsonProperty("secure_stream_url")]
        public string? SecureStreamUrl { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("stream_url")]
        public string? StreamUrl { get; set; }

        [JsonProperty("targeting")]
        public LiveVideoTargeting? Targeting { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("total_views")]
        public string? TotalViews { get; set; }

        [JsonProperty("video")]
        public AdVideo? Video { get; set; }

        public LiveVideo()
        {
        }

        public LiveVideo(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Projection
        {
            public const string Cubemap = "CUBEMAP";
            public const string Equirectangular = "EQUIRECTANGULAR";
            public const string HalfEquirectangular = "HALF_EQUIRECTANGULAR";
        }

        public class SpatialAudioFormat
        {
            public const string Ambix4 = "ambiX_4";
        }

        public class Status
        {
            public const string LiveNow = "LIVE_NOW";
            public const string ScheduledCanceled = "SCHEDULED_CANCELED";
            public const string ScheduledLive = "SCHEDULED_LIVE";
            public const string ScheduledUnpublished = "SCHEDULED_UNPUBLISHED";
            public const string Unpublished = "UNPUBLISHED";
        }

        public class StereoscopicMode
        {
            public const string LeftRight = "LEFT_RIGHT";
            public const string Mono = "MONO";
            public const string TopBottom = "TOP_BOTTOM";
        }

        public class StreamType
        {
            public const string Ambient = "AMBIENT";
            public const string Regular = "REGULAR";
        }

        public class BroadcastStatus
        {
            public const string Live = "LIVE";
            public const string LiveStopped = "LIVE_STOPPED";
            public const string Processing = "PROCESSING";
            public const string ScheduledCanceled = "SCHEDULED_CANCELED";
            public const string ScheduledExpired = "SCHEDULED_EXPIRED";
            public const string ScheduledLive = "SCHEDULED_LIVE";
            public const string ScheduledUnpublished = "SCHEDULED_UNPUBLISHED";
            public const string Unpublished = "UNPUBLISHED";
            public const string Vod = "VOD";
        }

        public class Source
        {
            public const string Owner = "owner";
            public const string Target = "target";
        }

        public class LiveCommentModerationSetting
        {
            public const string Default = "DEFAULT";
            public const string Discussion = "DISCUSSION";
            public const string Followed = "FOLLOWED";
            public const string Follower = "FOLLOWER";
            public const string NoHyperlink = "NO_HYPERLINK";
            public const string ProtectedMode = "PROTECTED_MODE";
            public const string Restricted = "RESTRICTED";
            public const string Slow = "SLOW";
            public const string Supporter = "SUPPORTER";
            public const string Tagged = "TAGGED";
        }

        public class PersistentStreamKeyStatus
        {
            public const string Disable = "DISABLE";
            public const string Enable = "ENABLE";
            public const string Regenerate = "REGENERATE";
        }

    }
}
