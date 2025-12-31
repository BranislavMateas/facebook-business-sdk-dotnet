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
    public class AudiencePermissionForActions : APINode
    {
        [JsonProperty("can_edit")]
        public bool? CanEdit { get; set; }

        [JsonProperty("can_see_insight")]
        public bool? CanSeeInsight { get; set; }

        [JsonProperty("can_share")]
        public bool? CanShare { get; set; }

        [JsonProperty("subtype_supports_lookalike")]
        public bool? SubtypeSupportsLookalike { get; set; }

        [JsonProperty("supports_recipient_lookalike")]
        public bool? SupportsRecipientLookalike { get; set; }

        public AudiencePermissionForActions()
        {
        }

    }
}
