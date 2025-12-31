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
    public class AdAccountBusinessConstraints : APINode
    {
        [JsonProperty("audience_controls")]
        public Object? AudienceControls { get; set; }

        [JsonProperty("campaigns_with_error")]
        public List<string>? CampaignsWithError { get; set; }

        [JsonProperty("placement_controls")]
        public Object? PlacementControls { get; set; }

        [JsonProperty("status")]
        public Status? Status { get; set; }

        public AdAccountBusinessConstraints()
        {
        }

        public class Status
        {
            public const string Active = "ACTIVE";
            public const string ApplicationInProgress = "APPLICATION_IN_PROGRESS";
            public const string WithCampaignError = "WITH_CAMPAIGN_ERROR";
        }

        public async Task<AdAccountBusinessConstraints> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "account_controls";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreateAccountControlAsync(fields, parameters);
        }

    }
}
