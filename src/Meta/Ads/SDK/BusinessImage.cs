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
    public class BusinessImage : APINode
    {
        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("hash")]
        public string? Hash { get; set; }

        [JsonProperty("height")]
        public long? Height { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("media_library_url")]
        public string? MediaLibraryUrl { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("url_128")]
        public string? Url128 { get; set; }

        [JsonProperty("width")]
        public long? Width { get; set; }

        public BusinessImage()
        {
        }

        public BusinessImage(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class ValidationAdPlacements
        {
            public const string AudienceNetworkInstreamVideo = "AUDIENCE_NETWORK_INSTREAM_VIDEO";
            public const string AudienceNetworkInstreamVideoMobile = "AUDIENCE_NETWORK_INSTREAM_VIDEO_MOBILE";
            public const string AudienceNetworkRewardedVideo = "AUDIENCE_NETWORK_REWARDED_VIDEO";
            public const string DesktopFeedStandard = "DESKTOP_FEED_STANDARD";
            public const string FacebookStoryMobile = "FACEBOOK_STORY_MOBILE";
            public const string FacebookStoryStickerMobile = "FACEBOOK_STORY_STICKER_MOBILE";
            public const string InstagramStandard = "INSTAGRAM_STANDARD";
            public const string InstagramStory = "INSTAGRAM_STORY";
            public const string InstantArticleStandard = "INSTANT_ARTICLE_STANDARD";
            public const string InstreamBannerDesktop = "INSTREAM_BANNER_DESKTOP";
            public const string InstreamBannerMobile = "INSTREAM_BANNER_MOBILE";
            public const string InstreamVideoDesktop = "INSTREAM_VIDEO_DESKTOP";
            public const string InstreamVideoImage = "INSTREAM_VIDEO_IMAGE";
            public const string InstreamVideoMobile = "INSTREAM_VIDEO_MOBILE";
            public const string MessengerMobileInboxMedia = "MESSENGER_MOBILE_INBOX_MEDIA";
            public const string MessengerMobileStoryMedia = "MESSENGER_MOBILE_STORY_MEDIA";
            public const string MobileFeedStandard = "MOBILE_FEED_STANDARD";
            public const string MobileFullwidth = "MOBILE_FULLWIDTH";
            public const string MobileInterstitial = "MOBILE_INTERSTITIAL";
            public const string MobileMediumRectangle = "MOBILE_MEDIUM_RECTANGLE";
            public const string MobileNative = "MOBILE_NATIVE";
            public const string RightColumnStandard = "RIGHT_COLUMN_STANDARD";
            public const string SuggestedVideoMobile = "SUGGESTED_VIDEO_MOBILE";
        }

        public async Task<BusinessImage> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "images";
            return await ((Business)APINode.FromId(parentId, typeof(Business), this.Context)).CreateImageAsync(fields, parameters);
        }

    }
}
