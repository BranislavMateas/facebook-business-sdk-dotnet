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
    public class SystemUser : APINode
    {
        [JsonProperty("created_by")]
        public User? CreatedBy { get; set; }

        [JsonProperty("created_time")]
        public string? CreatedTime { get; set; }

        [JsonProperty("finance_permission")]
        public string? FinancePermission { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ip_permission")]
        public string? IpPermission { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        public SystemUser()
        {
        }

        public SystemUser(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Role
        {
            public const string Admin = "ADMIN";
            public const string AdsRightsReviewer = "ADS_RIGHTS_REVIEWER";
            public const string Default = "DEFAULT";
            public const string Developer = "DEVELOPER";
            public const string Employee = "EMPLOYEE";
            public const string FinanceAnalyst = "FINANCE_ANALYST";
            public const string FinanceEdit = "FINANCE_EDIT";
            public const string FinanceEditor = "FINANCE_EDITOR";
            public const string FinanceView = "FINANCE_VIEW";
            public const string Manage = "MANAGE";
            public const string PartnerCenterAdmin = "PARTNER_CENTER_ADMIN";
            public const string PartnerCenterAnalyst = "PARTNER_CENTER_ANALYST";
            public const string PartnerCenterEducation = "PARTNER_CENTER_EDUCATION";
            public const string PartnerCenterMarketing = "PARTNER_CENTER_MARKETING";
            public const string PartnerCenterOperations = "PARTNER_CENTER_OPERATIONS";
        }

        public async Task<SystemUser> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "system_users";
            return await ((Business)APINode.FromId(parentId, typeof(Business), this.Context)).CreateSystemUserAsync(fields, parameters);
        }

    }
}
