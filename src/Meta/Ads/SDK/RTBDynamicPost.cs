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
    public class RTBDynamicPost : APINode
    {
        [JsonProperty("child_attachments")]
        public List<DynamicPostChildAttachment>? ChildAttachments { get; set; }

        [JsonProperty("created")]
        public string? Created { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("image_url")]
        public string? ImageUrl { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("message")]
        public string? Message { get; set; }

        [JsonProperty("owner_id")]
        public string? OwnerId { get; set; }

        [JsonProperty("place_id")]
        public string? PlaceId { get; set; }

        [JsonProperty("product_id")]
        public string? ProductId { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        public RTBDynamicPost()
        {
        }

        public RTBDynamicPost(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
