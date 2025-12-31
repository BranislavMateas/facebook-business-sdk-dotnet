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
    public class AdToplineDetail : APINode
    {
        [JsonProperty("active_status")]
        public long? ActiveStatus { get; set; }

        [JsonProperty("ad_account_id")]
        public string? AdAccountId { get; set; }

        [JsonProperty("flight_end_date")]
        public string? FlightEndDate { get; set; }

        [JsonProperty("flight_start_date")]
        public string? FlightStartDate { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("io_number")]
        public long? IoNumber { get; set; }

        [JsonProperty("line_number")]
        public long? LineNumber { get; set; }

        [JsonProperty("price")]
        public double? Price { get; set; }

        [JsonProperty("quantity")]
        public double? Quantity { get; set; }

        [JsonProperty("sf_detail_line_id")]
        public string? SfDetailLineId { get; set; }

        [JsonProperty("subline_id")]
        public string? SublineId { get; set; }

        [JsonProperty("targets")]
        public string? Targets { get; set; }

        [JsonProperty("time_created")]
        public string? TimeCreated { get; set; }

        [JsonProperty("time_updated")]
        public string? TimeUpdated { get; set; }

        public AdToplineDetail()
        {
        }

        public AdToplineDetail(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
