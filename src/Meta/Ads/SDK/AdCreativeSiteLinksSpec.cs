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
    public class AdCreativeSiteLinksSpec : APINode
    {
        [JsonProperty("is_site_link_sticky")]
        public bool? IsSiteLinkSticky { get; set; }

        [JsonProperty("site_link_classification")]
        public string? SiteLinkClassification { get; set; }

        [JsonProperty("site_link_extra_metadata")]
        public string? SiteLinkExtraMetadata { get; set; }

        [JsonProperty("site_link_hash")]
        public string? SiteLinkHash { get; set; }

        [JsonProperty("site_link_id")]
        public string? SiteLinkId { get; set; }

        [JsonProperty("site_link_image_hash")]
        public string? SiteLinkImageHash { get; set; }

        [JsonProperty("site_link_image_url")]
        public string? SiteLinkImageUrl { get; set; }

        [JsonProperty("site_link_language")]
        public string? SiteLinkLanguage { get; set; }

        [JsonProperty("site_link_recommendation_type")]
        public string? SiteLinkRecommendationType { get; set; }

        [JsonProperty("site_link_title")]
        public string? SiteLinkTitle { get; set; }

        [JsonProperty("site_link_url")]
        public string? SiteLinkUrl { get; set; }

        [JsonProperty("site_link_url_anchor")]
        public string? SiteLinkUrlAnchor { get; set; }

        public AdCreativeSiteLinksSpec()
        {
        }

    }
}
