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
    public class CloudGame : APINode
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("owner")]
        public Profile? Owner { get; set; }

        [JsonProperty("playable_ad_file_size")]
        public long? PlayableAdFileSize { get; set; }

        [JsonProperty("playable_ad_orientation")]
        public string? PlayableAdOrientation { get; set; }

        [JsonProperty("playable_ad_package_name")]
        public string? PlayableAdPackageName { get; set; }

        [JsonProperty("playable_ad_reject_reason")]
        public string? PlayableAdRejectReason { get; set; }

        [JsonProperty("playable_ad_status")]
        public string? PlayableAdStatus { get; set; }

        [JsonProperty("playable_ad_upload_time")]
        public string? PlayableAdUploadTime { get; set; }

        public CloudGame()
        {
        }

        public CloudGame(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
