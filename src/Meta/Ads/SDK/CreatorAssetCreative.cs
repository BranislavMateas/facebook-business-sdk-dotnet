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
    public class CreatorAssetCreative : APINode
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("image_url")]
        public string? ImageUrl { get; set; }

        [JsonProperty("moderation_status")]
        public string? ModerationStatus { get; set; }

        [JsonProperty("product_item_retailer_id")]
        public string? ProductItemRetailerId { get; set; }

        [JsonProperty("product_url")]
        public string? ProductUrl { get; set; }

        [JsonProperty("retailer_id")]
        public string? RetailerId { get; set; }

        [JsonProperty("video_url")]
        public string? VideoUrl { get; set; }

        public CreatorAssetCreative()
        {
        }

        public CreatorAssetCreative(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class ModerationStatus
        {
            public const string Archived = "ARCHIVED";
            public const string Eligible = "ELIGIBLE";
            public const string Expired = "EXPIRED";
            public const string Ineligible = "INELIGIBLE";
            public const string InReview = "IN_REVIEW";
            public const string Paused = "PAUSED";
            public const string Unknown = "UNKNOWN";
        }

    }
}
