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
    public class FranchiseProgram : APINode
    {
        [JsonProperty("business_asset_group")]
        public BusinessAssetGroup? BusinessAssetGroup { get; set; }

        [JsonProperty("creator_business")]
        public Business? CreatorBusiness { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("end_date")]
        public string? EndDate { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("program_access_type")]
        public string? ProgramAccessType { get; set; }

        [JsonProperty("program_approval_type")]
        public string? ProgramApprovalType { get; set; }

        [JsonProperty("program_image_link")]
        public string? ProgramImageLink { get; set; }

        [JsonProperty("program_url")]
        public string? ProgramUrl { get; set; }

        [JsonProperty("shared_custom_audience")]
        public CustomAudience? SharedCustomAudience { get; set; }

        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        public FranchiseProgram()
        {
        }

        public FranchiseProgram(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
