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
    public class AdCreativeMediaSourcingSpec : APINode
    {
        [JsonProperty("bodies")]
        public List<Object>? Bodies { get; set; }

        [JsonProperty("descriptions")]
        public List<Object>? Descriptions { get; set; }

        [JsonProperty("images")]
        public List<Object>? Images { get; set; }

        [JsonProperty("push_metadata_ids")]
        public List<long>? PushMetadataIds { get; set; }

        [JsonProperty("related_media")]
        public Object? RelatedMedia { get; set; }

        [JsonProperty("titles")]
        public List<Object>? Titles { get; set; }

        [JsonProperty("videos")]
        public List<Object>? Videos { get; set; }

        public AdCreativeMediaSourcingSpec()
        {
        }

    }
}
