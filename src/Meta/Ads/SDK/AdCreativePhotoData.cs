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
    public class AdCreativePhotoData : APINode
    {
        [JsonProperty("branded_content_shared_to_sponsor_status")]
        public string? BrandedContentSharedToSponsorStatus { get; set; }

        [JsonProperty("branded_content_sponsor_page_id")]
        public string? BrandedContentSponsorPageId { get; set; }

        [JsonProperty("caption")]
        public string? Caption { get; set; }

        [JsonProperty("image_hash")]
        public string? ImageHash { get; set; }

        [JsonProperty("page_welcome_message")]
        public string? PageWelcomeMessage { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        public AdCreativePhotoData()
        {
        }

    }
}
