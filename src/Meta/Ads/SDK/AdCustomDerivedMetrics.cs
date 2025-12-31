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
    public class AdCustomDerivedMetrics : APINode
    {
        [JsonProperty("ad_account_id")]
        public string? AdAccountId { get; set; }

        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("creator")]
        public Profile? Creator { get; set; }

        [JsonProperty("custom_derived_metric_type")]
        public string? CustomDerivedMetricType { get; set; }

        [JsonProperty("deletion_time")]
        public string? DeletionTime { get; set; }

        [JsonProperty("deletor")]
        public Profile? Deletor { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("format_type")]
        public string? FormatType { get; set; }

        [JsonProperty("formula")]
        public string? Formula { get; set; }

        [JsonProperty("has_attribution_windows")]
        public bool? HasAttributionWindows { get; set; }

        [JsonProperty("has_inline_attribution_window")]
        public bool? HasInlineAttributionWindow { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("permission")]
        public string? Permission { get; set; }

        [JsonProperty("saved_report_id")]
        public string? SavedReportId { get; set; }

        [JsonProperty("scope")]
        public string? Scope { get; set; }

        public AdCustomDerivedMetrics()
        {
        }

        public AdCustomDerivedMetrics(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Scope
        {
            public const string Account = "ACCOUNT";
            public const string Business = "BUSINESS";
            public const string BusinessAssetGroup = "BUSINESS_ASSET_GROUP";
        }

    }
}
