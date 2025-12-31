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
    public class AudienceFunnel : APINode
    {
        [JsonProperty("audience_type_param_name")]
        public string? AudienceTypeParamName { get; set; }

        [JsonProperty("audience_type_param_tags")]
        public List<Dictionary<string, string>>? AudienceTypeParamTags { get; set; }

        [JsonProperty("custom_audience_groups_info")]
        public List<Dictionary<string, List<string>>>? CustomAudienceGroupsInfo { get; set; }

        public AudienceFunnel()
        {
        }

    }
}
