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
    public class InstagramBusinessAsset : APINode
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ig_user_id")]
        public string? IgUserId { get; set; }

        [JsonProperty("ig_username")]
        public string? IgUsername { get; set; }

        public InstagramBusinessAsset()
        {
        }

        public InstagramBusinessAsset(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class PermittedTasks
        {
            public const string Advertise = "ADVERTISE";
            public const string Analyze = "ANALYZE";
            public const string CommunityActivity = "COMMUNITY_ACTIVITY";
            public const string Content = "CONTENT";
            public const string Messages = "MESSAGES";
        }

        public class Tasks
        {
            public const string Advertise = "ADVERTISE";
            public const string Analyze = "ANALYZE";
            public const string CommunityActivity = "COMMUNITY_ACTIVITY";
            public const string Content = "CONTENT";
            public const string Messages = "MESSAGES";
        }

    }
}
