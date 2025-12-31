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
    public class CallAdsPhoneData : APINode
    {
        [JsonProperty("call_ads_phone_data_use_case")]
        public string? CallAdsPhoneDataUseCase { get; set; }

        [JsonProperty("callback_variant")]
        public string? CallbackVariant { get; set; }

        [JsonProperty("destination_website_url")]
        public string? DestinationWebsiteUrl { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("page")]
        public Page? Page { get; set; }

        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }

        public CallAdsPhoneData()
        {
        }

        public CallAdsPhoneData(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
