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
    public class AdvertiserVerificationStatus : APINode
    {
        [JsonProperty("banner_type")]
        public string? BannerType { get; set; }

        [JsonProperty("grace_period_ends_at")]
        public string? GracePeriodEndsAt { get; set; }

        [JsonProperty("ufac_redirect_uri")]
        public string? UfacRedirectUri { get; set; }

        [JsonProperty("verification_status")]
        public string? VerificationStatus { get; set; }

        public AdvertiserVerificationStatus()
        {
        }

    }
}
