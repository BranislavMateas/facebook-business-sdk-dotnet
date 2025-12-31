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
    public class ProductFeedRule : APINode
    {
        [JsonProperty("attribute")]
        public string? Attribute { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("params")]
        public List<Dictionary<string, string>>? Params { get; set; }

        [JsonProperty("rule_type")]
        public string? RuleType { get; set; }

        public ProductFeedRule()
        {
        }

        public ProductFeedRule(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class RuleType
        {
            public const string FallbackRule = "fallback_rule";
            public const string LetterCaseRule = "letter_case_rule";
            public const string MappingRule = "mapping_rule";
            public const string RegexReplaceRule = "regex_replace_rule";
            public const string ValueMappingRule = "value_mapping_rule";
        }

    }
}
