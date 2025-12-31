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
    public class AudioSubLabel : APINode
    {
        [JsonProperty("expiration_timestamp")]
        public string? ExpirationTimestamp { get; set; }

        [JsonProperty("flagged_timestamp")]
        public string? FlaggedTimestamp { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("label_name")]
        public string? LabelName { get; set; }

        [JsonProperty("last_update_timestamp")]
        public string? LastUpdateTimestamp { get; set; }

        [JsonProperty("num_audio_tracks")]
        public long? NumAudioTracks { get; set; }

        [JsonProperty("state")]
        public string? State { get; set; }

        public AudioSubLabel()
        {
        }

        public AudioSubLabel(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
