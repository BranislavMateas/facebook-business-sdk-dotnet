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
    public class AdSavedReport : APINode
    {
        [JsonProperty("app_owner")]
        public Application? AppOwner { get; set; }

        [JsonProperty("breakdowns")]
        public List<string>? Breakdowns { get; set; }

        [JsonProperty("builtin_column_set")]
        public string? BuiltinColumnSet { get; set; }

        [JsonProperty("creation_source")]
        public string? CreationSource { get; set; }

        [JsonProperty("date_interval")]
        public Object? DateInterval { get; set; }

        [JsonProperty("date_preset")]
        public string? DatePreset { get; set; }

        [JsonProperty("format_version")]
        public long? FormatVersion { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("insights_section")]
        public Object? InsightsSection { get; set; }

        [JsonProperty("is_shared_unread")]
        public bool? IsSharedUnread { get; set; }

        [JsonProperty("level")]
        public string? Level { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("normalized_filter")]
        public List<object>? NormalizedFilter { get; set; }

        [JsonProperty("sort")]
        public List<Object>? Sort { get; set; }

        [JsonProperty("user_attribution_windows")]
        public List<string>? UserAttributionWindows { get; set; }

        [JsonProperty("user_columns")]
        public List<string>? UserColumns { get; set; }

        [JsonProperty("user_filter")]
        public List<object>? UserFilter { get; set; }

        [JsonProperty("user_owner")]
        public User? UserOwner { get; set; }

        public AdSavedReport()
        {
        }

        public AdSavedReport(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
