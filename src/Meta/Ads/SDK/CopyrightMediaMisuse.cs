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
    public class CopyrightMediaMisuse : APINode
    {
        [JsonProperty("audio_segments")]
        public List<Object>? AudioSegments { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("disabled_audio_segments")]
        public List<Object>? DisabledAudioSegments { get; set; }

        [JsonProperty("disabled_video_segments")]
        public List<Object>? DisabledVideoSegments { get; set; }

        [JsonProperty("entire_file_issue")]
        public bool? EntireFileIssue { get; set; }

        [JsonProperty("entire_file_issue_reasons")]
        public List<string>? EntireFileIssueReasons { get; set; }

        [JsonProperty("expiration_time")]
        public string? ExpirationTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("media_asset_id")]
        public string? MediaAssetId { get; set; }

        [JsonProperty("reasons")]
        public List<string>? Reasons { get; set; }

        [JsonProperty("requested_audio_segments")]
        public List<Object>? RequestedAudioSegments { get; set; }

        [JsonProperty("requested_video_segments")]
        public List<Object>? RequestedVideoSegments { get; set; }

        [JsonProperty("resolution_type")]
        public string? ResolutionType { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("update_time")]
        public string? UpdateTime { get; set; }

        [JsonProperty("video_copyright")]
        public VideoCopyright? VideoCopyright { get; set; }

        [JsonProperty("video_segments")]
        public List<Object>? VideoSegments { get; set; }

        public CopyrightMediaMisuse()
        {
        }

        public CopyrightMediaMisuse(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
