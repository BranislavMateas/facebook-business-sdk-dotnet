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
    public class ThirdPartyPartnerViewabilityRequest : APINode
    {
        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("ds")]
        public string? Ds { get; set; }

        [JsonProperty("hour")]
        public string? Hour { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("metric")]
        public Metric? Metric { get; set; }

        [JsonProperty("modified_time")]
        public string? ModifiedTime { get; set; }

        [JsonProperty("owner_instance_id")]
        public string? OwnerInstanceId { get; set; }

        [JsonProperty("platform")]
        public Platform? Platform { get; set; }

        [JsonProperty("status")]
        public Status? Status { get; set; }

        [JsonProperty("total_file_count")]
        public long? TotalFileCount { get; set; }

        public ThirdPartyPartnerViewabilityRequest()
        {
        }

        public ThirdPartyPartnerViewabilityRequest(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Metric
        {
            public const string DisplayEvent = "DISPLAY_EVENT";
            public const string Impression = "IMPRESSION";
            public const string VideoEvent = "VIDEO_EVENT";
        }

        public class Platform
        {
            public const string AudienceNetwork = "AUDIENCE_NETWORK";
            public const string Facebook = "FACEBOOK";
            public const string Instagram = "INSTAGRAM";
        }

        public class Status
        {
            public const string Created = "CREATED";
            public const string Failure = "FAILURE";
            public const string InProgress = "IN_PROGRESS";
            public const string Scheduled = "SCHEDULED";
            public const string Success = "SUCCESS";
        }

    }
}
