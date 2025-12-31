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
    public class BrandedContentAdError : APINode
    {
        [JsonProperty("blame_field_spec")]
        public List<string>? BlameFieldSpec { get; set; }

        [JsonProperty("error_code")]
        public long? ErrorCode { get; set; }

        [JsonProperty("error_description")]
        public string? ErrorDescription { get; set; }

        [JsonProperty("error_message")]
        public string? ErrorMessage { get; set; }

        [JsonProperty("error_placement")]
        public string? ErrorPlacement { get; set; }

        [JsonProperty("error_severity")]
        public string? ErrorSeverity { get; set; }

        [JsonProperty("help_center_id")]
        public long? HelpCenterId { get; set; }

        public BrandedContentAdError()
        {
        }

    }
}
