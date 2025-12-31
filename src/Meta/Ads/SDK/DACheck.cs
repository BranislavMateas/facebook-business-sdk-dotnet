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
    public class DACheck : APINode
    {
        [JsonProperty("action_uri")]
        public string? ActionUri { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("key")]
        public string? Key { get; set; }

        [JsonProperty("result")]
        public string? Result { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("user_message")]
        public string? UserMessage { get; set; }

        public DACheck()
        {
        }

        public class ConnectionMethod
        {
            public const string All = "ALL";
            public const string App = "APP";
            public const string Browser = "BROWSER";
            public const string Server = "SERVER";
        }

    }
}
