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
    public class PrivateLiftStudyInstance : APINode
    {
        [JsonProperty("breakdown_key")]
        public string? BreakdownKey { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("feature_list")]
        public List<string>? FeatureList { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("issuer_certificate")]
        public string? IssuerCertificate { get; set; }

        [JsonProperty("latest_status_update_time")]
        public string? LatestStatusUpdateTime { get; set; }

        [JsonProperty("run_id")]
        public string? RunId { get; set; }

        [JsonProperty("server_hostnames")]
        public List<string>? ServerHostnames { get; set; }

        [JsonProperty("server_ips")]
        public List<string>? ServerIps { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("tier")]
        public string? Tier { get; set; }

        public PrivateLiftStudyInstance()
        {
        }

        public PrivateLiftStudyInstance(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Operation
        {
            public const string Aggregate = "AGGREGATE";
            public const string Cancel = "CANCEL";
            public const string Compute = "COMPUTE";
            public const string IdMatch = "ID_MATCH";
            public const string Next = "NEXT";
            public const string None = "NONE";
        }

    }
}
