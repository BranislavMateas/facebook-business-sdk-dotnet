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
    public class CalibratorExistingRule : APINode
    {
        [JsonProperty("7d_volume")]
        public long? 7dVolume { get; set; }

        [JsonProperty("creation_source")]
        public string? CreationSource { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("creator")]
        public string? Creator { get; set; }

        [JsonProperty("event_type")]
        public string? EventType { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("rule")]
        public string? Rule { get; set; }

        [JsonProperty("rule_type")]
        public string? RuleType { get; set; }

        [JsonProperty("sample_urls")]
        public List<string>? SampleUrls { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("transforms")]
        public List<string>? Transforms { get; set; }

        public CalibratorExistingRule()
        {
        }

        public CalibratorExistingRule(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
