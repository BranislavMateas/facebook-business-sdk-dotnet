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
    public class AdsQuickViews : APINode
    {
        [JsonProperty("attribution_windows")]
        public List<string>? AttributionWindows { get; set; }

        [JsonProperty("breakdowns")]
        public List<string>? Breakdowns { get; set; }

        [JsonProperty("column_fields")]
        public List<string>? ColumnFields { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("owner")]
        public Profile? Owner { get; set; }

        [JsonProperty("permission")]
        public string? Permission { get; set; }

        [JsonProperty("quick_view_type")]
        public string? QuickViewType { get; set; }

        [JsonProperty("sort")]
        public List<Object>? Sort { get; set; }

        [JsonProperty("time_stamp_last_used_by_owner")]
        public string? TimeStampLastUsedByOwner { get; set; }

        public AdsQuickViews()
        {
        }

        public AdsQuickViews(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
