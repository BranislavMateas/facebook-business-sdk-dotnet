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
    public class MessengerAdsPartialAutomatedStepList : APINode
    {
        [JsonProperty("fblead_form")]
        public LeadgenForm? FbleadForm { get; set; }

        [JsonProperty("first_step_id")]
        public string? FirstStepId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("page")]
        public Page? Page { get; set; }

        [JsonProperty("privacy_url")]
        public string? PrivacyUrl { get; set; }

        [JsonProperty("reminder_text")]
        public string? ReminderText { get; set; }

        [JsonProperty("stop_question_message")]
        public string? StopQuestionMessage { get; set; }

        public MessengerAdsPartialAutomatedStepList()
        {
        }

        public MessengerAdsPartialAutomatedStepList(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
