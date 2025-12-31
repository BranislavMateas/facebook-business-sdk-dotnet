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
    public class AdEntityTargetSpend : APINode
    {
        [JsonProperty("amount")]
        public string? Amount { get; set; }

        [JsonProperty("has_error")]
        public bool? HasError { get; set; }

        [JsonProperty("is_accurate")]
        public bool? IsAccurate { get; set; }

        [JsonProperty("is_prorated")]
        public bool? IsProrated { get; set; }

        [JsonProperty("is_updating")]
        public bool? IsUpdating { get; set; }

        public AdEntityTargetSpend()
        {
        }

    }
}
