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
    public class WearableDevicePublicKey : APINode
    {
        [JsonProperty("base64_encoded_public_key")]
        public string? Base64EncodedPublicKey { get; set; }

        [JsonProperty("creation_time_on_device")]
        public string? CreationTimeOnDevice { get; set; }

        [JsonProperty("device_uuid")]
        public string? DeviceUuid { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("key_type")]
        public string? KeyType { get; set; }

        [JsonProperty("owner_id")]
        public string? OwnerId { get; set; }

        [JsonProperty("product_use_case")]
        public string? ProductUseCase { get; set; }

        [JsonProperty("version")]
        public string? Version { get; set; }

        public WearableDevicePublicKey()
        {
        }

        public WearableDevicePublicKey(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
