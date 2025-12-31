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
    public class VideoStatus : APINode
    {
        [JsonProperty("copyright_check_status")]
        public VideoCopyrightCheckStatus? CopyrightCheckStatus { get; set; }

        [JsonProperty("processing_phase")]
        public VideoStatusProcessingPhase? ProcessingPhase { get; set; }

        [JsonProperty("processing_progress")]
        public long? ProcessingProgress { get; set; }

        [JsonProperty("publishing_phase")]
        public VideoStatusPublishingPhase? PublishingPhase { get; set; }

        [JsonProperty("uploading_phase")]
        public VideoStatusUploadingPhase? UploadingPhase { get; set; }

        [JsonProperty("video_status")]
        public string? VideoStatus { get; set; }

        public VideoStatus()
        {
        }

    }
}
