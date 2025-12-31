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
    public class BusinessUser : APINode
    {
        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("business_role_request")]
        public BusinessRoleRequest? BusinessRoleRequest { get; set; }

        [JsonProperty("email")]
        public string? Email { get; set; }

        [JsonProperty("finance_permission")]
        public string? FinancePermission { get; set; }

        [JsonProperty("first_name")]
        public string? FirstName { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ip_permission")]
        public string? IpPermission { get; set; }

        [JsonProperty("last_name")]
        public string? LastName { get; set; }

        [JsonProperty("marked_for_removal")]
        public bool? MarkedForRemoval { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("pending_email")]
        public string? PendingEmail { get; set; }

        [JsonProperty("role")]
        public string? Role { get; set; }

        [JsonProperty("tasks")]
        public List<string>? Tasks { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("two_fac_status")]
        public string? TwoFacStatus { get; set; }

        public BusinessUser()
        {
        }

        public BusinessUser(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class InvitedUserType
        {
            public const string Fb = "FB";
            public const string Mwa = "MWA";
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

        public class Tasks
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

        public async Task<BusinessUser> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "business_users";
            return await ((Business)APINode.FromId(parentId, typeof(Business), this.Context)).CreateBusinessUserAsync(fields, parameters);
        }

    }
}
