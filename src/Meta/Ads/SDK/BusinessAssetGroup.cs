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
    public class BusinessAssetGroup : APINode
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        public BusinessAssetGroup()
        {
        }

        public BusinessAssetGroup(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class AdaccountTasks
        {
            public const string AaAnalyze = "AA_ANALYZE";
            public const string Advertise = "ADVERTISE";
            public const string Analyze = "ANALYZE";
            public const string Draft = "DRAFT";
            public const string Manage = "MANAGE";
        }

        public class OfflineConversionDataSetTasks
        {
            public const string AaAnalyze = "AA_ANALYZE";
            public const string Advertise = "ADVERTISE";
            public const string Manage = "MANAGE";
            public const string Upload = "UPLOAD";
            public const string View = "VIEW";
        }

        public class PageTasks
        {
            public const string Advertise = "ADVERTISE";
            public const string Analyze = "ANALYZE";
            public const string CashierRole = "CASHIER_ROLE";
            public const string CreateContent = "CREATE_CONTENT";
            public const string GlobalStructureManagement = "GLOBAL_STRUCTURE_MANAGEMENT";
            public const string Manage = "MANAGE";
            public const string ManageJobs = "MANAGE_JOBS";
            public const string ManageLeads = "MANAGE_LEADS";
            public const string Messaging = "MESSAGING";
            public const string Moderate = "MODERATE";
            public const string ModerateCommunity = "MODERATE_COMMUNITY";
            public const string PagesMessaging = "PAGES_MESSAGING";
            public const string PagesMessagingSubscriptions = "PAGES_MESSAGING_SUBSCRIPTIONS";
            public const string ProfilePlusAdvertise = "PROFILE_PLUS_ADVERTISE";
            public const string ProfilePlusAnalyze = "PROFILE_PLUS_ANALYZE";
            public const string ProfilePlusCreateContent = "PROFILE_PLUS_CREATE_CONTENT";
            public const string ProfilePlusFacebookAccess = "PROFILE_PLUS_FACEBOOK_ACCESS";
            public const string ProfilePlusFullControl = "PROFILE_PLUS_FULL_CONTROL";
            public const string ProfilePlusGlobalStructureManagement = "PROFILE_PLUS_GLOBAL_STRUCTURE_MANAGEMENT";
            public const string ProfilePlusManage = "PROFILE_PLUS_MANAGE";
            public const string ProfilePlusManageLeads = "PROFILE_PLUS_MANAGE_LEADS";
            public const string ProfilePlusMessaging = "PROFILE_PLUS_MESSAGING";
            public const string ProfilePlusModerate = "PROFILE_PLUS_MODERATE";
            public const string ProfilePlusModerateDelegateCommunity = "PROFILE_PLUS_MODERATE_DELEGATE_COMMUNITY";
            public const string ProfilePlusRevenue = "PROFILE_PLUS_REVENUE";
            public const string ReadPageMailboxes = "READ_PAGE_MAILBOXES";
            public const string ViewMonetizationInsights = "VIEW_MONETIZATION_INSIGHTS";
        }

        public class PixelTasks
        {
            public const string AaAnalyze = "AA_ANALYZE";
            public const string Advertise = "ADVERTISE";
            public const string Analyze = "ANALYZE";
            public const string Edit = "EDIT";
            public const string Upload = "UPLOAD";
        }

    }
}
