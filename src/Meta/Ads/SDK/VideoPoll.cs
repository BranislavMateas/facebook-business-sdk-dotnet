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
    public class VideoPoll : APINode
    {
        [JsonProperty("close_after_voting")]
        public bool? CloseAfterVoting { get; set; }

        [JsonProperty("default_open")]
        public bool? DefaultOpen { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("question")]
        public string? Question { get; set; }

        [JsonProperty("show_gradient")]
        public bool? ShowGradient { get; set; }

        [JsonProperty("show_results")]
        public bool? ShowResults { get; set; }

        [JsonProperty("status")]
        public Status? Status { get; set; }

        public VideoPoll()
        {
        }

        public VideoPoll(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Status
        {
            public const string Closed = "closed";
            public const string ResultsOpen = "results_open";
            public const string VotingOpen = "voting_open";
        }

        public class Action
        {
            public const string AttachToVideo = "ATTACH_TO_VIDEO";
            public const string Close = "CLOSE";
            public const string DeletePoll = "DELETE_POLL";
            public const string ShowResults = "SHOW_RESULTS";
            public const string ShowVoting = "SHOW_VOTING";
        }

    }
}
