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
    public class VideoCopyrightRule : APINode
    {
        [JsonProperty("condition_groups")]
        public List<VideoCopyrightConditionGroup>? ConditionGroups { get; set; }

        [JsonProperty("copyrights")]
        public List<string>? Copyrights { get; set; }

        [JsonProperty("created_date")]
        public string? CreatedDate { get; set; }

        [JsonProperty("creator")]
        public User? Creator { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_in_migration")]
        public bool? IsInMigration { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        public VideoCopyrightRule()
        {
        }

        public VideoCopyrightRule(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Source
        {
            public const string MatchSettingsDialog = "MATCH_SETTINGS_DIALOG";
            public const string RulesSelector = "RULES_SELECTOR";
            public const string RulesTab = "RULES_TAB";
        }

    }
}
