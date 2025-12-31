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
    public class LeadGenQuestion : APINode
    {
        [JsonProperty("conditional_questions_choices")]
        public List<LeadGenConditionalQuestionsGroupChoices>? ConditionalQuestionsChoices { get; set; }

        [JsonProperty("conditional_questions_group_id")]
        public string? ConditionalQuestionsGroupId { get; set; }

        [JsonProperty("dependent_conditional_questions")]
        public List<LeadGenConditionalQuestionsGroupQuestions>? DependentConditionalQuestions { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("inline_context")]
        public string? InlineContext { get; set; }

        [JsonProperty("key")]
        public string? Key { get; set; }

        [JsonProperty("label")]
        public string? Label { get; set; }

        [JsonProperty("options")]
        public List<LeadGenQuestionOption>? Options { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        public LeadGenQuestion()
        {
        }

    }
}
