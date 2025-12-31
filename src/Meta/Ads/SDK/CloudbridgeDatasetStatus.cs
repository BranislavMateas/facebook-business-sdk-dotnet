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
    public class CloudbridgeDatasetStatus : APINode
    {
        [JsonProperty("app_redacted_event")]
        public List<string>? AppRedactedEvent { get; set; }

        [JsonProperty("app_sensitive_params")]
        public List<Dictionary<string, List<string>>>? AppSensitiveParams { get; set; }

        [JsonProperty("app_unverified_event")]
        public List<string>? AppUnverifiedEvent { get; set; }

        [JsonProperty("has_app_associated")]
        public bool? HasAppAssociated { get; set; }

        [JsonProperty("is_app_prohibited")]
        public bool? IsAppProhibited { get; set; }

        [JsonProperty("is_dataset")]
        public bool? IsDataset { get; set; }

        public CloudbridgeDatasetStatus()
        {
        }

    }
}
