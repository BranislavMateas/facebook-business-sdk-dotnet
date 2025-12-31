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
    public class LeadGenLegalContentCheckbox : APINode
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_checked_by_default")]
        public bool? IsCheckedByDefault { get; set; }

        [JsonProperty("is_required")]
        public bool? IsRequired { get; set; }

        [JsonProperty("key")]
        public string? Key { get; set; }

        [JsonProperty("text")]
        public string? Text { get; set; }

        public LeadGenLegalContentCheckbox()
        {
        }

    }
}
