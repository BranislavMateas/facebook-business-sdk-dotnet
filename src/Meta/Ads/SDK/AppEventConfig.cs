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
    public class AppEventConfig : APINode
    {
        [JsonProperty("breakdowns_config")]
        public List<Object>? BreakdownsConfig { get; set; }

        [JsonProperty("builtin_fields_config")]
        public List<Object>? BuiltinFieldsConfig { get; set; }

        [JsonProperty("deprecated_events_config")]
        public List<Object>? DeprecatedEventsConfig { get; set; }

        [JsonProperty("events_config")]
        public List<Object>? EventsConfig { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ios_purchase_validation_secret")]
        public string? IosPurchaseValidationSecret { get; set; }

        [JsonProperty("is_any_role_able_to_see_restricted_insights")]
        public bool? IsAnyRoleAbleToSeeRestrictedInsights { get; set; }

        [JsonProperty("is_implicit_purchase_logging_on_android_supported")]
        public bool? IsImplicitPurchaseLoggingOnAndroidSupported { get; set; }

        [JsonProperty("is_implicit_purchase_logging_on_ios_supported")]
        public bool? IsImplicitPurchaseLoggingOnIosSupported { get; set; }

        [JsonProperty("is_track_android_app_uninstall_supported")]
        public bool? IsTrackAndroidAppUninstallSupported { get; set; }

        [JsonProperty("is_track_ios_app_uninstall_supported")]
        public bool? IsTrackIosAppUninstallSupported { get; set; }

        [JsonProperty("journey_backfill_status")]
        public string? JourneyBackfillStatus { get; set; }

        [JsonProperty("journey_conversion_events")]
        public List<string>? JourneyConversionEvents { get; set; }

        [JsonProperty("journey_enabled")]
        public bool? JourneyEnabled { get; set; }

        [JsonProperty("journey_timeout")]
        public string? JourneyTimeout { get; set; }

        [JsonProperty("latest_sdk_versions")]
        public Dictionary<string, string>? LatestSdkVersions { get; set; }

        [JsonProperty("log_android_implicit_purchase_events")]
        public bool? LogAndroidImplicitPurchaseEvents { get; set; }

        [JsonProperty("log_automatic_analytics_events")]
        public bool? LogAutomaticAnalyticsEvents { get; set; }

        [JsonProperty("log_implicit_purchase_events")]
        public bool? LogImplicitPurchaseEvents { get; set; }

        [JsonProperty("prev_journey_conversion_events")]
        public List<string>? PrevJourneyConversionEvents { get; set; }

        [JsonProperty("query_approximation_accuracy_level")]
        public string? QueryApproximationAccuracyLevel { get; set; }

        [JsonProperty("query_currency")]
        public string? QueryCurrency { get; set; }

        [JsonProperty("query_timezone")]
        public string? QueryTimezone { get; set; }

        [JsonProperty("recent_events_update_time")]
        public string? RecentEventsUpdateTime { get; set; }

        [JsonProperty("session_timeout_interval")]
        public long? SessionTimeoutInterval { get; set; }

        [JsonProperty("track_android_app_uninstall")]
        public bool? TrackAndroidAppUninstall { get; set; }

        [JsonProperty("track_ios_app_uninstall")]
        public bool? TrackIosAppUninstall { get; set; }

        public AppEventConfig()
        {
        }

        public AppEventConfig(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
