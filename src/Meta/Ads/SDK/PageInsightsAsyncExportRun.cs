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
    public class PageInsightsAsyncExportRun : APINode
    {
        [JsonProperty("data_level")]
        public string? DataLevel { get; set; }

        [JsonProperty("filters")]
        public List<Object>? Filters { get; set; }

        [JsonProperty("format")]
        public string? Format { get; set; }

        [JsonProperty("gen_report_date")]
        public long? GenReportDate { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("report_end_date")]
        public long? ReportEndDate { get; set; }

        [JsonProperty("report_start_date")]
        public long? ReportStartDate { get; set; }

        [JsonProperty("sorters")]
        public List<Object>? Sorters { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        public PageInsightsAsyncExportRun()
        {
        }

        public PageInsightsAsyncExportRun(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
