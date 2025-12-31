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
    public class UnifiedThread : APINode
    {
        [JsonProperty("can_reply")]
        public bool? CanReply { get; set; }

        [JsonProperty("folder")]
        public string? Folder { get; set; }

        [JsonProperty("former_participants")]
        public Object? FormerParticipants { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_owner")]
        public bool? IsOwner { get; set; }

        [JsonProperty("is_subscribed")]
        public bool? IsSubscribed { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("linked_group")]
        public Group? LinkedGroup { get; set; }

        [JsonProperty("message_count")]
        public long? MessageCount { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("participants")]
        public Object? Participants { get; set; }

        [JsonProperty("scoped_thread_key")]
        public string? ScopedThreadKey { get; set; }

        [JsonProperty("senders")]
        public Object? Senders { get; set; }

        [JsonProperty("snippet")]
        public string? Snippet { get; set; }

        [JsonProperty("unread_count")]
        public long? UnreadCount { get; set; }

        [JsonProperty("updated_time")]
        public string? UpdatedTime { get; set; }

        [JsonProperty("wallpaper")]
        public string? Wallpaper { get; set; }

        public UnifiedThread()
        {
        }

        public UnifiedThread(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Platform
        {
            public const string Instagram = "INSTAGRAM";
            public const string Messenger = "MESSENGER";
        }

        public class Source
        {
            public const string All = "ALL";
            public const string Participants = "PARTICIPANTS";
        }

    }
}
