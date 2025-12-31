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
    public class CanvasAdSettings : APINode
    {
        [JsonProperty("is_canvas_collection_eligible")]
        public bool? IsCanvasCollectionEligible { get; set; }

        [JsonProperty("lead_form_created_time")]
        public long? LeadFormCreatedTime { get; set; }

        [JsonProperty("lead_form_name")]
        public string? LeadFormName { get; set; }

        [JsonProperty("lead_gen_form_id")]
        public string? LeadGenFormId { get; set; }

        [JsonProperty("leads_count")]
        public long? LeadsCount { get; set; }

        [JsonProperty("product_set_id")]
        public string? ProductSetId { get; set; }

        [JsonProperty("use_retailer_item_ids")]
        public bool? UseRetailerItemIds { get; set; }

        public CanvasAdSettings()
        {
        }

    }
}
