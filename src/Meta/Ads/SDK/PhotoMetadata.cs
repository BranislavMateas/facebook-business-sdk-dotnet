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
    public class PhotoMetadata : APINode
    {
        [JsonProperty("camera_make")]
        public string? CameraMake { get; set; }

        [JsonProperty("camera_model")]
        public string? CameraModel { get; set; }

        [JsonProperty("datetime_modified")]
        public string? DatetimeModified { get; set; }

        [JsonProperty("datetime_taken")]
        public string? DatetimeTaken { get; set; }

        [JsonProperty("exposure")]
        public string? Exposure { get; set; }

        [JsonProperty("focal_length")]
        public string? FocalLength { get; set; }

        [JsonProperty("fstop")]
        public string? Fstop { get; set; }

        [JsonProperty("iso_speed")]
        public long? IsoSpeed { get; set; }

        [JsonProperty("offline_id")]
        public string? OfflineId { get; set; }

        [JsonProperty("orientation")]
        public string? Orientation { get; set; }

        [JsonProperty("original_height")]
        public string? OriginalHeight { get; set; }

        [JsonProperty("original_width")]
        public string? OriginalWidth { get; set; }

        public PhotoMetadata()
        {
        }

    }
}
