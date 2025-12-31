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
    public class AdCreativeSourcingSpec : APINode
    {
        [JsonProperty("associated_product_set_id")]
        public string? AssociatedProductSetId { get; set; }

        [JsonProperty("brand")]
        public Object? Brand { get; set; }

        [JsonProperty("destination_screenshot_spec")]
        public Object? DestinationScreenshotSpec { get; set; }

        [JsonProperty("dynamic_site_links_spec")]
        public Object? DynamicSiteLinksSpec { get; set; }

        [JsonProperty("enable_social_feedback_preservation")]
        public bool? EnableSocialFeedbackPreservation { get; set; }

        [JsonProperty("intent")]
        public Object? Intent { get; set; }

        [JsonProperty("pca_spec")]
        public Object? PcaSpec { get; set; }

        [JsonProperty("promotion_metadata_spec")]
        public List<AdCreativePromotionMetadataSpec>? PromotionMetadataSpec { get; set; }

        [JsonProperty("site_links_data_consented")]
        public Object? SiteLinksDataConsented { get; set; }

        [JsonProperty("site_links_spec")]
        public List<AdCreativeSiteLinksSpec>? SiteLinksSpec { get; set; }

        [JsonProperty("source_url")]
        public string? SourceUrl { get; set; }

        [JsonProperty("website_media_spec")]
        public Object? WebsiteMediaSpec { get; set; }

        [JsonProperty("website_summary_spec")]
        public Object? WebsiteSummarySpec { get; set; }

        public AdCreativeSourcingSpec()
        {
        }

    }
}
