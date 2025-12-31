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
    public class AdStudyCell : APINode
    {
        [JsonProperty("ad_entities_count")]
        public long? AdEntitiesCount { get; set; }

        [JsonProperty("control_percentage")]
        public double? ControlPercentage { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("treatment_percentage")]
        public double? TreatmentPercentage { get; set; }

        public AdStudyCell()
        {
        }

        public AdStudyCell(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class CreationTemplate
        {
            public const string AutomaticPlacements = "AUTOMATIC_PLACEMENTS";
            public const string BrandAwareness = "BRAND_AWARENESS";
            public const string Facebook = "FACEBOOK";
            public const string FacebookAudienceNetwork = "FACEBOOK_AUDIENCE_NETWORK";
            public const string FacebookInstagram = "FACEBOOK_INSTAGRAM";
            public const string FacebookNewsFeed = "FACEBOOK_NEWS_FEED";
            public const string FacebookNewsFeedInStreamVideo = "FACEBOOK_NEWS_FEED_IN_STREAM_VIDEO";
            public const string HighFrequency = "HIGH_FREQUENCY";
            public const string Instagram = "INSTAGRAM";
            public const string InStreamVideo = "IN_STREAM_VIDEO";
            public const string LowFrequency = "LOW_FREQUENCY";
            public const string MediumFrequency = "MEDIUM_FREQUENCY";
            public const string MobileOptimizedVideo = "MOBILE_OPTIMIZED_VIDEO";
            public const string PagePostEngagement = "PAGE_POST_ENGAGEMENT";
            public const string Reach = "REACH";
            public const string TvCommercial = "TV_COMMERCIAL";
            public const string TvFacebook = "TV_FACEBOOK";
            public const string VideoViewOptimization = "VIDEO_VIEW_OPTIMIZATION";
        }

    }
}
