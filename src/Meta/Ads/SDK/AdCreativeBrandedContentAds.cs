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
    public class AdCreativeBrandedContentAds : APINode
    {
        [JsonProperty("acting_business_id")]
        public string? ActingBusinessId { get; set; }

        [JsonProperty("ad_format")]
        public long? AdFormat { get; set; }

        [JsonProperty("content_search_input")]
        public string? ContentSearchInput { get; set; }

        [JsonProperty("creator_ad_permission_type")]
        public string? CreatorAdPermissionType { get; set; }

        [JsonProperty("deliver_dynamic_partner_content")]
        public bool? DeliverDynamicPartnerContent { get; set; }

        [JsonProperty("facebook_boost_post_access_token")]
        public string? FacebookBoostPostAccessToken { get; set; }

        [JsonProperty("instagram_boost_post_access_token")]
        public string? InstagramBoostPostAccessToken { get; set; }

        [JsonProperty("is_mca_internal")]
        public bool? IsMcaInternal { get; set; }

        [JsonProperty("parent_source_facebook_post_id")]
        public string? ParentSourceFacebookPostId { get; set; }

        [JsonProperty("parent_source_instagram_media_id")]
        public string? ParentSourceInstagramMediaId { get; set; }

        [JsonProperty("partners")]
        public List<AdCreativeBrandedContentAdsPartners>? Partners { get; set; }

        [JsonProperty("product_set_partner_selection_status")]
        public string? ProductSetPartnerSelectionStatus { get; set; }

        [JsonProperty("promoted_page_id")]
        public string? PromotedPageId { get; set; }

        [JsonProperty("testimonial")]
        public string? Testimonial { get; set; }

        [JsonProperty("testimonial_locale")]
        public string? TestimonialLocale { get; set; }

        [JsonProperty("ui_version")]
        public long? UiVersion { get; set; }

        public AdCreativeBrandedContentAds()
        {
        }

    }
}
