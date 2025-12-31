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
    public class HasLeadAccess : APINode
    {
        [JsonProperty("app_has_leads_permission")]
        public bool? AppHasLeadsPermission { get; set; }

        [JsonProperty("can_access_lead")]
        public bool? CanAccessLead { get; set; }

        [JsonProperty("enabled_lead_access_manager")]
        public bool? EnabledLeadAccessManager { get; set; }

        [JsonProperty("failure_reason")]
        public string? FailureReason { get; set; }

        [JsonProperty("failure_resolution")]
        public string? FailureResolution { get; set; }

        [JsonProperty("is_page_admin")]
        public bool? IsPageAdmin { get; set; }

        [JsonProperty("page_id")]
        public string? PageId { get; set; }

        [JsonProperty("user_has_leads_permission")]
        public bool? UserHasLeadsPermission { get; set; }

        [JsonProperty("user_id")]
        public string? UserId { get; set; }

        public HasLeadAccess()
        {
        }

    }
}
