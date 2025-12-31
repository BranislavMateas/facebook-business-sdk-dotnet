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
    public class PublisherBlockList : APINode
    {
        [JsonProperty("app_publishers")]
        public List<AppPublisher>? AppPublishers { get; set; }

        [JsonProperty("business_owner_id")]
        public string? BusinessOwnerId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_auto_blocking_on")]
        public bool? IsAutoBlockingOn { get; set; }

        [JsonProperty("is_eligible_at_campaign_level")]
        public bool? IsEligibleAtCampaignLevel { get; set; }

        [JsonProperty("last_update_time")]
        public string? LastUpdateTime { get; set; }

        [JsonProperty("last_update_user")]
        public string? LastUpdateUser { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("owner_ad_account_id")]
        public string? OwnerAdAccountId { get; set; }

        [JsonProperty("web_publishers")]
        public List<WebPublisher>? WebPublishers { get; set; }

        public PublisherBlockList()
        {
        }

        public PublisherBlockList(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public async Task<PublisherBlockList> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "publisher_block_lists";
            return await ((AdAccount)APINode.FromId(parentId, typeof(AdAccount), this.Context)).CreatePublisherBlockListAsync(fields, parameters);
        }

    }
}
