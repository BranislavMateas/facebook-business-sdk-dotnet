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
    public class VideoCopyrightMatch : APINode
    {
        [JsonProperty("created_date")]
        public string? CreatedDate { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("last_modified_user")]
        public User? LastModifiedUser { get; set; }

        [JsonProperty("match_data")]
        public List<Object>? MatchData { get; set; }

        [JsonProperty("match_status")]
        public string? MatchStatus { get; set; }

        [JsonProperty("notes")]
        public string? Notes { get; set; }

        [JsonProperty("permalink")]
        public string? Permalink { get; set; }

        [JsonProperty("policy_eval_modify_reasons")]
        public List<Object>? PolicyEvalModifyReasons { get; set; }

        [JsonProperty("ugc_content_format")]
        public string? UgcContentFormat { get; set; }

        public VideoCopyrightMatch()
        {
        }

        public VideoCopyrightMatch(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Action
        {
            public const string Block = "BLOCK";
            public const string ClaimAdEarnings = "CLAIM_AD_EARNINGS";
            public const string ManualReview = "MANUAL_REVIEW";
            public const string Monitor = "MONITOR";
            public const string RequestTakedown = "REQUEST_TAKEDOWN";
        }

        public class ActionReason
        {
            public const string Article17Preflagging = "ARTICLE_17_PREFLAGGING";
            public const string ArtistObjection = "ARTIST_OBJECTION";
            public const string ObjectionableContent = "OBJECTIONABLE_CONTENT";
            public const string PremiumMusicVideo = "PREMIUM_MUSIC_VIDEO";
            public const string PrereleaseContent = "PRERELEASE_CONTENT";
            public const string ProductParameters = "PRODUCT_PARAMETERS";
            public const string RestrictedContent = "RESTRICTED_CONTENT";
            public const string UnauthorizedCommercialUse = "UNAUTHORIZED_COMMERCIAL_USE";
        }

        public class MatchContentType
        {
            public const string AudioOnly = "AUDIO_ONLY";
            public const string VideoAndAudio = "VIDEO_AND_AUDIO";
            public const string VideoOnly = "VIDEO_ONLY";
        }

    }
}
