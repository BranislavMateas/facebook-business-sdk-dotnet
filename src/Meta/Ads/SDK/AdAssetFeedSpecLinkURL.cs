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
    public class AdAssetFeedSpecLinkURL : APINode
    {
        [JsonProperty("adlabels")]
        public List<AdAssetFeedSpecAssetLabel>? Adlabels { get; set; }

        [JsonProperty("android_url")]
        public string? AndroidUrl { get; set; }

        [JsonProperty("carousel_see_more_url")]
        public string? CarouselSeeMoreUrl { get; set; }

        [JsonProperty("deeplink_url")]
        public string? DeeplinkUrl { get; set; }

        [JsonProperty("display_url")]
        public string? DisplayUrl { get; set; }

        [JsonProperty("ios_url")]
        public string? IosUrl { get; set; }

        [JsonProperty("object_store_urls")]
        public List<string>? ObjectStoreUrls { get; set; }

        [JsonProperty("url_tags")]
        public string? UrlTags { get; set; }

        [JsonProperty("website_url")]
        public string? WebsiteUrl { get; set; }

        public AdAssetFeedSpecLinkURL()
        {
        }

    }
}
