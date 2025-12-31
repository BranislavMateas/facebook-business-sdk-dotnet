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
    public class ProductEventStat : APINode
    {
        [JsonProperty("date_start")]
        public string? DateStart { get; set; }

        [JsonProperty("date_stop")]
        public string? DateStop { get; set; }

        [JsonProperty("device_type")]
        public DeviceType? DeviceType { get; set; }

        [JsonProperty("event")]
        public Event? Event { get; set; }

        [JsonProperty("event_source")]
        public ExternalEventSource? EventSource { get; set; }

        [JsonProperty("total_content_ids_matched_other_catalogs")]
        public long? TotalContentIdsMatchedOtherCatalogs { get; set; }

        [JsonProperty("total_matched_content_ids")]
        public long? TotalMatchedContentIds { get; set; }

        [JsonProperty("total_unmatched_content_ids")]
        public long? TotalUnmatchedContentIds { get; set; }

        [JsonProperty("unique_content_ids_matched_other_catalogs")]
        public long? UniqueContentIdsMatchedOtherCatalogs { get; set; }

        [JsonProperty("unique_matched_content_ids")]
        public long? UniqueMatchedContentIds { get; set; }

        [JsonProperty("unique_unmatched_content_ids")]
        public long? UniqueUnmatchedContentIds { get; set; }

        public ProductEventStat()
        {
        }

        public class DeviceType
        {
            public const string Desktop = "desktop";
            public const string MobileAndroidPhone = "mobile_android_phone";
            public const string MobileAndroidTablet = "mobile_android_tablet";
            public const string MobileIpad = "mobile_ipad";
            public const string MobileIphone = "mobile_iphone";
            public const string MobileIpod = "mobile_ipod";
            public const string MobilePhone = "mobile_phone";
            public const string MobileTablet = "mobile_tablet";
            public const string MobileWindowsPhone = "mobile_windows_phone";
            public const string Unknown = "unknown";
        }

        public class Event
        {
            public const string Addtocart = "AddToCart";
            public const string Addtowishlist = "AddToWishlist";
            public const string Initiatecheckout = "InitiateCheckout";
            public const string Lead = "Lead";
            public const string Purchase = "Purchase";
            public const string Search = "Search";
            public const string Subscribe = "Subscribe";
            public const string Viewcontent = "ViewContent";
        }

        public class Breakdowns
        {
            public const string DeviceType = "DEVICE_TYPE";
        }

    }
}
