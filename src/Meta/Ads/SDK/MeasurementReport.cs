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
    public class MeasurementReport : APINode
    {
        [JsonProperty("download_urls")]
        public List<string>? DownloadUrls { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }

        [JsonProperty("report_type")]
        public string? ReportType { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        public MeasurementReport()
        {
        }

        public MeasurementReport(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
