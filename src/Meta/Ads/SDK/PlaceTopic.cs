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
    public class PlaceTopic : APINode
    {
        [JsonProperty("count")]
        public long? Count { get; set; }

        [JsonProperty("has_children")]
        public bool? HasChildren { get; set; }

        [JsonProperty("icon_url")]
        public string? IconUrl { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("parent_ids")]
        public List<string>? ParentIds { get; set; }

        [JsonProperty("plural_name")]
        public string? PluralName { get; set; }

        [JsonProperty("top_subtopic_names")]
        public List<string>? TopSubtopicNames { get; set; }

        public PlaceTopic()
        {
        }

        public PlaceTopic(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class IconSize
        {
            public const string 24 = "24";
            public const string 36 = "36";
            public const string 48 = "48";
            public const string 72 = "72";
        }

    }
}
