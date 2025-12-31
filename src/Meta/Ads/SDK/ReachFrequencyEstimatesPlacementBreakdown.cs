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
    public class ReachFrequencyEstimatesPlacementBreakdown : APINode
    {
        [JsonProperty("android")]
        public List<double>? Android { get; set; }

        [JsonProperty("audience_network")]
        public List<double>? AudienceNetwork { get; set; }

        [JsonProperty("desktop")]
        public List<double>? Desktop { get; set; }

        [JsonProperty("facebook_search")]
        public List<double>? FacebookSearch { get; set; }

        [JsonProperty("fb_reels")]
        public List<double>? FbReels { get; set; }

        [JsonProperty("fb_reels_overlay")]
        public List<double>? FbReelsOverlay { get; set; }

        [JsonProperty("ig_android")]
        public List<double>? IgAndroid { get; set; }

        [JsonProperty("ig_ios")]
        public List<double>? IgIos { get; set; }

        [JsonProperty("ig_other")]
        public List<double>? IgOther { get; set; }

        [JsonProperty("ig_reels")]
        public List<double>? IgReels { get; set; }

        [JsonProperty("ig_story")]
        public List<double>? IgStory { get; set; }

        [JsonProperty("instant_articles")]
        public List<double>? InstantArticles { get; set; }

        [JsonProperty("instream_videos")]
        public List<double>? InstreamVideos { get; set; }

        [JsonProperty("ios")]
        public List<double>? Ios { get; set; }

        [JsonProperty("msite")]
        public List<double>? Msite { get; set; }

        [JsonProperty("suggested_videos")]
        public List<double>? SuggestedVideos { get; set; }

        public ReachFrequencyEstimatesPlacementBreakdown()
        {
        }

    }
}
