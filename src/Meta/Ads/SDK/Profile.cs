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
    public class Profile : APINode
    {
        [JsonProperty("can_post")]
        public bool? CanPost { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("pic")]
        public string? Pic { get; set; }

        [JsonProperty("pic_crop")]
        public ProfilePictureSource? PicCrop { get; set; }

        [JsonProperty("pic_large")]
        public string? PicLarge { get; set; }

        [JsonProperty("pic_small")]
        public string? PicSmall { get; set; }

        [JsonProperty("pic_square")]
        public string? PicSquare { get; set; }

        [JsonProperty("profile_type")]
        public ProfileType? ProfileType { get; set; }

        [JsonProperty("username")]
        public string? Username { get; set; }

        public Profile()
        {
        }

        public Profile(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class ProfileType
        {
            public const string Application = "application";
            public const string Event = "event";
            public const string Group = "group";
            public const string Page = "page";
            public const string User = "user";
        }

        public class Type
        {
            public const string Angry = "ANGRY";
            public const string Care = "CARE";
            public const string Fire = "FIRE";
            public const string Haha = "HAHA";
            public const string Hundred = "HUNDRED";
            public const string Like = "LIKE";
            public const string Love = "LOVE";
            public const string None = "NONE";
            public const string Pride = "PRIDE";
            public const string Sad = "SAD";
            public const string Thankful = "THANKFUL";
            public const string Wow = "WOW";
        }

    }
}
