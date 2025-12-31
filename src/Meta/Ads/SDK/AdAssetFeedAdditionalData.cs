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
    public class AdAssetFeedAdditionalData : APINode
    {
        [JsonProperty("automated_product_tags")]
        public bool? AutomatedProductTags { get; set; }

        [JsonProperty("brand_page_id")]
        public string? BrandPageId { get; set; }

        [JsonProperty("is_click_to_message")]
        public bool? IsClickToMessage { get; set; }

        [JsonProperty("multi_share_end_card")]
        public bool? MultiShareEndCard { get; set; }

        [JsonProperty("page_welcome_message")]
        public string? PageWelcomeMessage { get; set; }

        [JsonProperty("partner_app_welcome_message_flow_id")]
        public string? PartnerAppWelcomeMessageFlowId { get; set; }

        public AdAssetFeedAdditionalData()
        {
        }

    }
}
