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
    public class AdNetworkAnalyticsSyncQueryResult : APINode
    {
        [JsonProperty("omitted_results")]
        public List<Object>? OmittedResults { get; set; }

        [JsonProperty("query_id")]
        public string? QueryId { get; set; }

        [JsonProperty("results")]
        public List<Object>? Results { get; set; }

        public AdNetworkAnalyticsSyncQueryResult()
        {
        }

        public class AggregationPeriod
        {
            public const string Day = "DAY";
            public const string Total = "TOTAL";
        }

        public class Breakdowns
        {
            public const string AdServerCampaignId = "AD_SERVER_CAMPAIGN_ID";
            public const string AdSpace = "AD_SPACE";
            public const string Age = "AGE";
            public const string App = "APP";
            public const string ClickedViewTag = "CLICKED_VIEW_TAG";
            public const string Country = "COUNTRY";
            public const string Deal = "DEAL";
            public const string DealAd = "DEAL_AD";
            public const string DealPage = "DEAL_PAGE";
            public const string DeliveryMethod = "DELIVERY_METHOD";
            public const string DisplayFormat = "DISPLAY_FORMAT";
            public const string FailReason = "FAIL_REASON";
            public const string Gender = "GENDER";
            public const string InstantArticleId = "INSTANT_ARTICLE_ID";
            public const string InstantArticlePageId = "INSTANT_ARTICLE_PAGE_ID";
            public const string IsDealBackfill = "IS_DEAL_BACKFILL";
            public const string Placement = "PLACEMENT";
            public const string PlacementName = "PLACEMENT_NAME";
            public const string Platform = "PLATFORM";
            public const string Property = "PROPERTY";
            public const string SdkVersion = "SDK_VERSION";
        }

        public class Metrics
        {
            public const string FbAdNetworkBiddingBidRate = "FB_AD_NETWORK_BIDDING_BID_RATE";
            public const string FbAdNetworkBiddingRequest = "FB_AD_NETWORK_BIDDING_REQUEST";
            public const string FbAdNetworkBiddingResponse = "FB_AD_NETWORK_BIDDING_RESPONSE";
            public const string FbAdNetworkBiddingRevenue = "FB_AD_NETWORK_BIDDING_REVENUE";
            public const string FbAdNetworkBiddingWinRate = "FB_AD_NETWORK_BIDDING_WIN_RATE";
            public const string FbAdNetworkClick = "FB_AD_NETWORK_CLICK";
            public const string FbAdNetworkCpm = "FB_AD_NETWORK_CPM";
            public const string FbAdNetworkCtr = "FB_AD_NETWORK_CTR";
            public const string FbAdNetworkFilledRequest = "FB_AD_NETWORK_FILLED_REQUEST";
            public const string FbAdNetworkFillRate = "FB_AD_NETWORK_FILL_RATE";
            public const string FbAdNetworkImp = "FB_AD_NETWORK_IMP";
            public const string FbAdNetworkImpressionRate = "FB_AD_NETWORK_IMPRESSION_RATE";
            public const string FbAdNetworkRequest = "FB_AD_NETWORK_REQUEST";
            public const string FbAdNetworkRevenue = "FB_AD_NETWORK_REVENUE";
            public const string FbAdNetworkShowRate = "FB_AD_NETWORK_SHOW_RATE";
            public const string FbAdNetworkVideoGuaranteeRevenue = "FB_AD_NETWORK_VIDEO_GUARANTEE_REVENUE";
            public const string FbAdNetworkVideoMrc = "FB_AD_NETWORK_VIDEO_MRC";
            public const string FbAdNetworkVideoMrcRate = "FB_AD_NETWORK_VIDEO_MRC_RATE";
            public const string FbAdNetworkVideoView = "FB_AD_NETWORK_VIDEO_VIEW";
            public const string FbAdNetworkVideoViewRate = "FB_AD_NETWORK_VIDEO_VIEW_RATE";
        }

        public class OrderingColumn
        {
            public const string Metric = "METRIC";
            public const string Time = "TIME";
            public const string Value = "VALUE";
        }

        public class OrderingType
        {
            public const string Ascending = "ASCENDING";
            public const string Descending = "DESCENDING";
        }

    }
}
