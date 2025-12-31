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
    public class SavedAudience : APINode
    {
        [JsonProperty("account")]
        public AdAccount? Account { get; set; }

        [JsonProperty("approximate_count_lower_bound")]
        public long? ApproximateCountLowerBound { get; set; }

        [JsonProperty("approximate_count_upper_bound")]
        public long? ApproximateCountUpperBound { get; set; }

        [JsonProperty("delete_time")]
        public long? DeleteTime { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("operation_status")]
        public CustomAudienceStatus? OperationStatus { get; set; }

        [JsonProperty("owner_business")]
        public Business? OwnerBusiness { get; set; }

        [JsonProperty("page_deletion_marked_delete_time")]
        public long? PageDeletionMarkedDeleteTime { get; set; }

        [JsonProperty("permission_for_actions")]
        public AudiencePermissionForActions? PermissionForActions { get; set; }

        [JsonProperty("run_status")]
        public string? RunStatus { get; set; }

        [JsonProperty("sentence_lines")]
        public List<object>? SentenceLines { get; set; }

        [JsonProperty("targeting")]
        public Targeting? Targeting { get; set; }

        [JsonProperty("time_created")]
        public string? TimeCreated { get; set; }

        [JsonProperty("time_updated")]
        public string? TimeUpdated { get; set; }

        public SavedAudience()
        {
        }

        public SavedAudience(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
