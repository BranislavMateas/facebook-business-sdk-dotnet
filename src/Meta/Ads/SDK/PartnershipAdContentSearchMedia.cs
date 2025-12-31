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
    public class PartnershipAdContentSearchMedia : APINode
    {
        [JsonProperty("ig_ad_code_sponsor_count")]
        public long? IgAdCodeSponsorCount { get; set; }

        [JsonProperty("ig_ad_code_sponsors")]
        public List<FBPageAndInstagramAccount>? IgAdCodeSponsors { get; set; }

        [JsonProperty("ig_media")]
        public IGMedia? IgMedia { get; set; }

        [JsonProperty("ig_media_has_product_tags")]
        public bool? IgMediaHasProductTags { get; set; }

        [JsonProperty("is_ad_code_eligible_for_boosting_by_two_sponsors")]
        public bool? IsAdCodeEligibleForBoostingByTwoSponsors { get; set; }

        [JsonProperty("is_ad_code_entry")]
        public bool? IsAdCodeEntry { get; set; }

        public PartnershipAdContentSearchMedia()
        {
        }

    }
}
