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
    public class EventExternalTicketInfo : APINode
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("max_sales_price")]
        public CurrencyAmount? MaxSalesPrice { get; set; }

        [JsonProperty("min_sales_price")]
        public CurrencyAmount? MinSalesPrice { get; set; }

        [JsonProperty("sales_status")]
        public string? SalesStatus { get; set; }

        public EventExternalTicketInfo()
        {
        }

        public EventExternalTicketInfo(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
