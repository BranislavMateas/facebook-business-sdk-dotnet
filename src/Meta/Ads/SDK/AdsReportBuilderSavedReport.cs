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
    public class AdsReportBuilderSavedReport : APINode
    {
        [JsonProperty("action_report_time")]
        public string? ActionReportTime { get; set; }

        [JsonProperty("ad_account_id")]
        public string? AdAccountId { get; set; }

        [JsonProperty("attribution_windows")]
        public List<string>? AttributionWindows { get; set; }

        [JsonProperty("comparison_date_interval")]
        public Object? ComparisonDateInterval { get; set; }

        [JsonProperty("creation_source")]
        public string? CreationSource { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("date_interval")]
        public Object? DateInterval { get; set; }

        [JsonProperty("date_preset")]
        public string? DatePreset { get; set; }

        [JsonProperty("default_attribution_windows")]
        public List<string>? DefaultAttributionWindows { get; set; }

        [JsonProperty("dimension_groups")]
        public List<List<string>>? DimensionGroups { get; set; }

        [JsonProperty("dimensions")]
        public List<string>? Dimensions { get; set; }

        [JsonProperty("filtering")]
        public List<object>? Filtering { get; set; }

        [JsonProperty("formatting")]
        public List<Dictionary<string, List<Object>>>? Formatting { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("last_access_by")]
        public Profile? LastAccessBy { get; set; }

        [JsonProperty("last_access_time")]
        public string? LastAccessTime { get; set; }

        [JsonProperty("last_report_snapshot_id")]
        public string? LastReportSnapshotId { get; set; }

        [JsonProperty("last_report_snapshot_time")]
        public string? LastReportSnapshotTime { get; set; }

        [JsonProperty("last_shared_report_expiration")]
        public string? LastSharedReportExpiration { get; set; }

        [JsonProperty("limit")]
        public long? Limit { get; set; }

        [JsonProperty("locked_dimensions")]
        public long? LockedDimensions { get; set; }

        [JsonProperty("metrics")]
        public List<string>? Metrics { get; set; }

        [JsonProperty("report_name")]
        public string? ReportName { get; set; }

        [JsonProperty("report_snapshot_async_percent_completion")]
        public long? ReportSnapshotAsyncPercentCompletion { get; set; }

        [JsonProperty("report_snapshot_async_status")]
        public string? ReportSnapshotAsyncStatus { get; set; }

        [JsonProperty("schedule_frequency")]
        public string? ScheduleFrequency { get; set; }

        [JsonProperty("scope")]
        public string? Scope { get; set; }

        [JsonProperty("show_deprecate_aw_banner")]
        public bool? ShowDeprecateAwBanner { get; set; }

        [JsonProperty("sorting")]
        public List<Object>? Sorting { get; set; }

        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("subscribers")]
        public List<string>? Subscribers { get; set; }

        [JsonProperty("update_by")]
        public Profile? UpdateBy { get; set; }

        [JsonProperty("update_time")]
        public string? UpdateTime { get; set; }

        [JsonProperty("user")]
        public Profile? User { get; set; }

        [JsonProperty("user_dimensions")]
        public List<string>? UserDimensions { get; set; }

        [JsonProperty("user_metrics")]
        public List<string>? UserMetrics { get; set; }

        [JsonProperty("view_type")]
        public string? ViewType { get; set; }

        public AdsReportBuilderSavedReport()
        {
        }

        public AdsReportBuilderSavedReport(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
