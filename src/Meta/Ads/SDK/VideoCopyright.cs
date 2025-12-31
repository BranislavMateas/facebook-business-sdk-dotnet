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
    public class VideoCopyright : APINode
    {
        [JsonProperty("content_category")]
        public string? ContentCategory { get; set; }

        [JsonProperty("content_protect_protection_disabled_reason")]
        public string? ContentProtectProtectionDisabledReason { get; set; }

        [JsonProperty("copyright_content_id")]
        public string? CopyrightContentId { get; set; }

        [JsonProperty("creator")]
        public User? Creator { get; set; }

        [JsonProperty("disable_protection_by_content_protect_status")]
        public bool? DisableProtectionByContentProtectStatus { get; set; }

        [JsonProperty("excluded_ownership_segments")]
        public List<VideoCopyrightSegment>? ExcludedOwnershipSegments { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("in_conflict")]
        public bool? InConflict { get; set; }

        [JsonProperty("monitoring_status")]
        public string? MonitoringStatus { get; set; }

        [JsonProperty("monitoring_type")]
        public string? MonitoringType { get; set; }

        [JsonProperty("ownership_countries")]
        public VideoCopyrightGeoGate? OwnershipCountries { get; set; }

        [JsonProperty("reference_file")]
        public CopyrightReferenceContainer? ReferenceFile { get; set; }

        [JsonProperty("reference_file_disabled")]
        public bool? ReferenceFileDisabled { get; set; }

        [JsonProperty("reference_file_disabled_by_ops")]
        public bool? ReferenceFileDisabledByOps { get; set; }

        [JsonProperty("reference_owner_id")]
        public string? ReferenceOwnerId { get; set; }

        [JsonProperty("rule_ids")]
        public List<VideoCopyrightRule>? RuleIds { get; set; }

        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }

        [JsonProperty("whitelisted_ids")]
        public List<string>? WhitelistedIds { get; set; }

        public VideoCopyright()
        {
        }

        public VideoCopyright(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class ContentCategory
        {
            public const string Episode = "episode";
            public const string Movie = "movie";
            public const string Web = "web";
        }

        public class MonitoringType
        {
            public const string AudioOnly = "AUDIO_ONLY";
            public const string VideoAndAudio = "VIDEO_AND_AUDIO";
            public const string VideoOnly = "VIDEO_ONLY";
        }

    }
}
