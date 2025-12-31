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
    public class CatalogItemOverride : APINode
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("local_info")]
        public ProductItemLocalInfo? LocalInfo { get; set; }

        [JsonProperty("override_type")]
        public string? OverrideType { get; set; }

        [JsonProperty("override_value")]
        public string? OverrideValue { get; set; }

        public CatalogItemOverride()
        {
        }

        public CatalogItemOverride(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
