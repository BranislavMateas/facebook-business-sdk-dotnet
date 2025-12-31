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
    public class BrandedContentShadowIGMediaID : APINode
    {
        [JsonProperty("eligibility_errors")]
        public List<string>? EligibilityErrors { get; set; }

        [JsonProperty("has_permission_for_partnership_ad")]
        public bool? HasPermissionForPartnershipAd { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("linked_products")]
        public List<ProductItem>? LinkedProducts { get; set; }

        [JsonProperty("owner_id")]
        public string? OwnerId { get; set; }

        [JsonProperty("permalink")]
        public string? Permalink { get; set; }

        [JsonProperty("product_suggestions")]
        public List<ProductItem>? ProductSuggestions { get; set; }

        [JsonProperty("recommended_campaign_objectives")]
        public List<string>? RecommendedCampaignObjectives { get; set; }

        public BrandedContentShadowIGMediaID()
        {
        }

        public class MediaRelationship
        {
            public const string IsTagged = "IS_TAGGED";
            public const string Owned = "OWNED";
        }

    }
}
