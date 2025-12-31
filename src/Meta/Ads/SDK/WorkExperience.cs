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
    public class WorkExperience : APINode
    {
        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("employer")]
        public Page? Employer { get; set; }

        [JsonProperty("end_date")]
        public string? EndDate { get; set; }

        [JsonProperty("from")]
        public User? From { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("location")]
        public Page? Location { get; set; }

        [JsonProperty("position")]
        public Page? Position { get; set; }

        [JsonProperty("projects")]
        public List<Object>? Projects { get; set; }

        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        [JsonProperty("with")]
        public List<User>? With { get; set; }

        public WorkExperience()
        {
        }

        public WorkExperience(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
