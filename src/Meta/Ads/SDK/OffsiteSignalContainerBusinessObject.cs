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
    public class OffsiteSignalContainerBusinessObject : APINode
    {
        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_eligible_for_sharing_to_ad_account")]
        public bool? IsEligibleForSharingToAdAccount { get; set; }

        [JsonProperty("is_eligible_for_sharing_to_business")]
        public bool? IsEligibleForSharingToBusiness { get; set; }

        [JsonProperty("is_unavailable")]
        public bool? IsUnavailable { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("primary_container_id")]
        public string? PrimaryContainerId { get; set; }

        public OffsiteSignalContainerBusinessObject()
        {
        }

        public OffsiteSignalContainerBusinessObject(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
