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
    public class DynamicPriceConfigByDate : APINode
    {
        [JsonProperty("checkin_date")]
        public string? CheckinDate { get; set; }

        [JsonProperty("prices")]
        public string? Prices { get; set; }

        [JsonProperty("prices_pretty")]
        public List<Object>? PricesPretty { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        public DynamicPriceConfigByDate()
        {
        }

        public DynamicPriceConfigByDate(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
