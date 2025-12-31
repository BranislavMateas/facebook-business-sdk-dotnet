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
    public class EventTicketTier : APINode
    {
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("end_sales_time")]
        public string? EndSalesTime { get; set; }

        [JsonProperty("end_show_time")]
        public string? EndShowTime { get; set; }

        [JsonProperty("fee_settings")]
        public string? FeeSettings { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("maximum_quantity")]
        public long? MaximumQuantity { get; set; }

        [JsonProperty("metadata")]
        public string? Metadata { get; set; }

        [JsonProperty("minimum_quantity")]
        public long? MinimumQuantity { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("price")]
        public long? Price { get; set; }

        [JsonProperty("priority")]
        public long? Priority { get; set; }

        [JsonProperty("retailer_id")]
        public string? RetailerId { get; set; }

        [JsonProperty("seating_map_image_url")]
        public string? SeatingMapImageUrl { get; set; }

        [JsonProperty("start_sales_time")]
        public string? StartSalesTime { get; set; }

        [JsonProperty("start_show_time")]
        public string? StartShowTime { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("total_quantity")]
        public long? TotalQuantity { get; set; }

        public EventTicketTier()
        {
        }

        public EventTicketTier(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
