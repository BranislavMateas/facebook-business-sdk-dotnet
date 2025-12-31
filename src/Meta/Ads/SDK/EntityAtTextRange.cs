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
    public class EntityAtTextRange : APINode
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("length")]
        public long? Length { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("object")]
        public Profile? Object { get; set; }

        [JsonProperty("offset")]
        public long? Offset { get; set; }

        [JsonProperty("type")]
        public Type? Type { get; set; }

        public EntityAtTextRange()
        {
        }

        public class Type
        {
            public const string Application = "application";
            public const string Event = "event";
            public const string Group = "group";
            public const string Page = "page";
            public const string User = "user";
        }

    }
}
