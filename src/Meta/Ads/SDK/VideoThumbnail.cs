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
    public class VideoThumbnail : APINode
    {
        [JsonProperty("height")]
        public long? Height { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_preferred")]
        public bool? IsPreferred { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("scale")]
        public double? Scale { get; set; }

        [JsonProperty("uri")]
        public string? Uri { get; set; }

        [JsonProperty("width")]
        public long? Width { get; set; }

        public VideoThumbnail()
        {
        }

        public async Task<VideoThumbnail> FetchAsync()
        {
            var newInstance = await FetchByIdAsync(this.GetPrefixedId(), this.Context);
            this.CopyFrom(newInstance);
            return this;
        }

        public static async Task<VideoThumbnail> FetchByIdAsync(string id, APIContext context)
        {
            return await new APIRequestGet(id, context)
                .RequestAllFieldsAsync()
                .ExecuteAsync<VideoThumbnail>();
        }

    }
}
