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
    public class AdAccountMatchedSearchApplicationsEdgeData : APINode
    {
        [JsonProperty("app_id")]
        public string? AppId { get; set; }

        [JsonProperty("are_app_events_unavailable")]
        public bool? AreAppEventsUnavailable { get; set; }

        [JsonProperty("icon_url")]
        public string? IconUrl { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("search_source_store")]
        public string? SearchSourceStore { get; set; }

        [JsonProperty("store")]
        public string? Store { get; set; }

        [JsonProperty("unique_id")]
        public string? UniqueId { get; set; }

        [JsonProperty("url")]
        public string? Url { get; set; }

        public AdAccountMatchedSearchApplicationsEdgeData()
        {
        }

        public class AppStore
        {
            public const string AllAppStoresForAndroidAndIos = "ALL_APP_STORES_FOR_ANDROID_AND_IOS";
            public const string AmazonAppStore = "AMAZON_APP_STORE";
            public const string ApkMirror = "APK_MIRROR";
            public const string ApkMonk = "APK_MONK";
            public const string ApkPure = "APK_PURE";
            public const string AptoideA1Store = "APTOIDE_A1_STORE";
            public const string BemobiMobileStore = "BEMOBI_MOBILE_STORE";
            public const string DigitalTurbineStore = "DIGITAL_TURBINE_STORE";
            public const string DoesNotExist = "DOES_NOT_EXIST";
            public const string FbAndroidStore = "FB_ANDROID_STORE";
            public const string FbCanvas = "FB_CANVAS";
            public const string FbGameroom = "FB_GAMEROOM";
            public const string GalaxyStore = "GALAXY_STORE";
            public const string GooglePlay = "GOOGLE_PLAY";
            public const string InstantGame = "INSTANT_GAME";
            public const string Itunes = "ITUNES";
            public const string ItunesIpad = "ITUNES_IPAD";
            public const string NeonAndroidStore = "NEON_ANDROID_STORE";
            public const string None = "NONE";
            public const string OculusAppStore = "OCULUS_APP_STORE";
            public const string Oppo = "OPPO";
            public const string RokuStore = "ROKU_STORE";
            public const string Uptodown = "UPTODOWN";
            public const string Vivo = "VIVO";
            public const string Windows10Store = "WINDOWS_10_STORE";
            public const string WindowsStore = "WINDOWS_STORE";
            public const string Xiaomi = "XIAOMI";
        }

        public class StoresToFilter
        {
            public const string AllAppStoresForAndroidAndIos = "ALL_APP_STORES_FOR_ANDROID_AND_IOS";
            public const string AmazonAppStore = "AMAZON_APP_STORE";
            public const string ApkMirror = "APK_MIRROR";
            public const string ApkMonk = "APK_MONK";
            public const string ApkPure = "APK_PURE";
            public const string AptoideA1Store = "APTOIDE_A1_STORE";
            public const string BemobiMobileStore = "BEMOBI_MOBILE_STORE";
            public const string DigitalTurbineStore = "DIGITAL_TURBINE_STORE";
            public const string DoesNotExist = "DOES_NOT_EXIST";
            public const string FbAndroidStore = "FB_ANDROID_STORE";
            public const string FbCanvas = "FB_CANVAS";
            public const string FbGameroom = "FB_GAMEROOM";
            public const string GalaxyStore = "GALAXY_STORE";
            public const string GooglePlay = "GOOGLE_PLAY";
            public const string InstantGame = "INSTANT_GAME";
            public const string Itunes = "ITUNES";
            public const string ItunesIpad = "ITUNES_IPAD";
            public const string NeonAndroidStore = "NEON_ANDROID_STORE";
            public const string None = "NONE";
            public const string OculusAppStore = "OCULUS_APP_STORE";
            public const string Oppo = "OPPO";
            public const string RokuStore = "ROKU_STORE";
            public const string Uptodown = "UPTODOWN";
            public const string Vivo = "VIVO";
            public const string Windows10Store = "WINDOWS_10_STORE";
            public const string WindowsStore = "WINDOWS_STORE";
            public const string Xiaomi = "XIAOMI";
        }

    }
}
