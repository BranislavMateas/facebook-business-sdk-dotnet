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
    public class MediaFingerprint : APINode
    {
        [JsonProperty("duration_in_sec")]
        public double? DurationInSec { get; set; }

        [JsonProperty("fingerprint_content_type")]
        public string? FingerprintContentType { get; set; }

        [JsonProperty("fingerprint_type")]
        public string? FingerprintType { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("metadata")]
        public Object? Metadata { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("universal_content_id")]
        public string? UniversalContentId { get; set; }

        public MediaFingerprint()
        {
        }

        public MediaFingerprint(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class FingerprintContentType
        {
            public const string AmSongtrack = "AM_SONGTRACK";
            public const string Episode = "EPISODE";
            public const string Movie = "MOVIE";
            public const string Other = "OTHER";
            public const string Songtrack = "SONGTRACK";
        }

    }
}
