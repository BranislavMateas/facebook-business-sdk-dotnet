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
    public class InstagramUser : APINode
    {
        [JsonProperty("follow_count")]
        public long? FollowCount { get; set; }

        [JsonProperty("followed_by_count")]
        public long? FollowedByCount { get; set; }

        [JsonProperty("has_profile_picture")]
        public bool? HasProfilePicture { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("ig_user_id")]
        public string? IgUserId { get; set; }

        [JsonProperty("is_private")]
        public bool? IsPrivate { get; set; }

        [JsonProperty("is_published")]
        public bool? IsPublished { get; set; }

        [JsonProperty("media_count")]
        public long? MediaCount { get; set; }

        [JsonProperty("mini_shop_storefront")]
        public Shop? MiniShopStorefront { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("profile_pic")]
        public string? ProfilePic { get; set; }

        [JsonProperty("username")]
        public string? Username { get; set; }

        public InstagramUser()
        {
        }

        public InstagramUser(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
