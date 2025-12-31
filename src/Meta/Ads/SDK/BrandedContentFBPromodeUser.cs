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
    public class BrandedContentFBPromodeUser : APINode
    {
        [JsonProperty("delegate_page_for_ads_only_id")]
        public string? DelegatePageForAdsOnlyId { get; set; }

        [JsonProperty("is_iabp")]
        public bool? IsIabp { get; set; }

        [JsonProperty("is_managed")]
        public bool? IsManaged { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("profile_picture_url")]
        public string? ProfilePictureUrl { get; set; }

        public BrandedContentFBPromodeUser()
        {
        }

    }
}
