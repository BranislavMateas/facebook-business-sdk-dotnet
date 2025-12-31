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
    public class AdDraft : APINode
    {
        [JsonProperty("account_id")]
        public string? AccountId { get; set; }

        [JsonProperty("api_version")]
        public string? ApiVersion { get; set; }

        [JsonProperty("async_request_set")]
        public AdAsyncRequestSet? AsyncRequestSet { get; set; }

        [JsonProperty("author_id")]
        public string? AuthorId { get; set; }

        [JsonProperty("created_by")]
        public string? CreatedBy { get; set; }

        [JsonProperty("draft_version")]
        public string? DraftVersion { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_active")]
        public bool? IsActive { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("ownership_type")]
        public string? OwnershipType { get; set; }

        [JsonProperty("publish_status")]
        public Object? PublishStatus { get; set; }

        [JsonProperty("state")]
        public string? State { get; set; }

        [JsonProperty("summary")]
        public string? Summary { get; set; }

        [JsonProperty("time_created")]
        public string? TimeCreated { get; set; }

        [JsonProperty("time_updated")]
        public string? TimeUpdated { get; set; }

        public AdDraft()
        {
        }

        public AdDraft(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
