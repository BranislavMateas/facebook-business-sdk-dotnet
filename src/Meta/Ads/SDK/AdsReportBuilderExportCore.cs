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
    public class AdsReportBuilderExportCore : APINode
    {
        [JsonProperty("async_percent_completion")]
        public long? AsyncPercentCompletion { get; set; }

        [JsonProperty("async_report_url")]
        public string? AsyncReportUrl { get; set; }

        [JsonProperty("async_status")]
        public string? AsyncStatus { get; set; }

        [JsonProperty("client_creation_value")]
        public string? ClientCreationValue { get; set; }

        [JsonProperty("expiry_time")]
        public string? ExpiryTime { get; set; }

        [JsonProperty("export_download_time")]
        public string? ExportDownloadTime { get; set; }

        [JsonProperty("export_format")]
        public string? ExportFormat { get; set; }

        [JsonProperty("export_name")]
        public string? ExportName { get; set; }

        [JsonProperty("export_type")]
        public string? ExportType { get; set; }

        [JsonProperty("has_seen")]
        public bool? HasSeen { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_sharing")]
        public bool? IsSharing { get; set; }

        [JsonProperty("link_sharing_expiration_time")]
        public string? LinkSharingExpirationTime { get; set; }

        [JsonProperty("link_sharing_uri")]
        public string? LinkSharingUri { get; set; }

        [JsonProperty("time_completed")]
        public string? TimeCompleted { get; set; }

        [JsonProperty("time_start")]
        public string? TimeStart { get; set; }

        public AdsReportBuilderExportCore()
        {
        }

        public AdsReportBuilderExportCore(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
