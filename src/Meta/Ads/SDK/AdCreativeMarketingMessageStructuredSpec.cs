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
    public class AdCreativeMarketingMessageStructuredSpec : APINode
    {
        [JsonProperty("buttons")]
        public List<Object>? Buttons { get; set; }

        [JsonProperty("footer")]
        public string? Footer { get; set; }

        [JsonProperty("greeting")]
        public string? Greeting { get; set; }

        [JsonProperty("is_optimized_text")]
        public bool? IsOptimizedText { get; set; }

        [JsonProperty("language")]
        public string? Language { get; set; }

        [JsonProperty("referenced_adgroup_id")]
        public string? ReferencedAdgroupId { get; set; }

        [JsonProperty("whats_app_business_phone_number_id")]
        public string? WhatsAppBusinessPhoneNumberId { get; set; }

        public AdCreativeMarketingMessageStructuredSpec()
        {
        }

    }
}
