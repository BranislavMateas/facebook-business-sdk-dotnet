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
    public class BusinessRequest : APINode
    {
        [JsonProperty("accessor")]
        public Business? Accessor { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("object_id")]
        public string? ObjectId { get; set; }

        [JsonProperty("object_type")]
        public string? ObjectType { get; set; }

        [JsonProperty("permitted_tasks")]
        public List<string>? PermittedTasks { get; set; }

        [JsonProperty("request_status")]
        public string? RequestStatus { get; set; }

        [JsonProperty("request_type")]
        public string? RequestType { get; set; }

        [JsonProperty("requestor")]
        public string? Requestor { get; set; }

        public BusinessRequest()
        {
        }

        public BusinessRequest(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
