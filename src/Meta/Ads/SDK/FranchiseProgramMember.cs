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
    public class FranchiseProgramMember : APINode
    {
        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("end_date")]
        public string? EndDate { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("join_date")]
        public string? JoinDate { get; set; }

        [JsonProperty("member_ad_account")]
        public AdAccount? MemberAdAccount { get; set; }

        [JsonProperty("member_user")]
        public User? MemberUser { get; set; }

        [JsonProperty("membership_status")]
        public string? MembershipStatus { get; set; }

        [JsonProperty("page")]
        public Page? Page { get; set; }

        public FranchiseProgramMember()
        {
        }

        public FranchiseProgramMember(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
