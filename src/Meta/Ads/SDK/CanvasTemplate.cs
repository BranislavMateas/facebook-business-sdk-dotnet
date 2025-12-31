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
    public class CanvasTemplate : APINode
    {
        [JsonProperty("channels")]
        public List<Dictionary<string, List<Dictionary<string, string>>>>? Channels { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("document")]
        public Canvas? Document { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_multi_tab_supportable")]
        public bool? IsMultiTabSupportable { get; set; }

        [JsonProperty("is_new")]
        public bool? IsNew { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("objectives")]
        public List<Dictionary<Object, Object>>? Objectives { get; set; }

        [JsonProperty("owner_id")]
        public User? OwnerId { get; set; }

        [JsonProperty("required_capabilities")]
        public List<string>? RequiredCapabilities { get; set; }

        [JsonProperty("snapshot_photo")]
        public Photo? SnapshotPhoto { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("sub_verticals")]
        public List<string>? SubVerticals { get; set; }

        [JsonProperty("verticals")]
        public List<Dictionary<string, string>>? Verticals { get; set; }

        public CanvasTemplate()
        {
        }

        public CanvasTemplate(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
