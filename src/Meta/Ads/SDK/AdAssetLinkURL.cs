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
    public class AdAssetLinkURL : APINode
    {
        [JsonProperty("android_deeplink_url")]
        public string? AndroidDeeplinkUrl { get; set; }

        [JsonProperty("carousel_see_more_url")]
        public string? CarouselSeeMoreUrl { get; set; }

        [JsonProperty("deeplink_url")]
        public string? DeeplinkUrl { get; set; }

        [JsonProperty("display_url")]
        public string? DisplayUrl { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ipad_deeplink_url")]
        public string? IpadDeeplinkUrl { get; set; }

        [JsonProperty("iphone_deeplink_url")]
        public string? IphoneDeeplinkUrl { get; set; }

        [JsonProperty("url_tags")]
        public string? UrlTags { get; set; }

        [JsonProperty("website_url")]
        public string? WebsiteUrl { get; set; }

        public AdAssetLinkURL()
        {
        }

    }
}
