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
    public class LeadGenThankYouPage : APINode
    {
        [JsonProperty("body")]
        public string? Body { get; set; }

        [JsonProperty("business_phone_number")]
        public string? BusinessPhoneNumber { get; set; }

        [JsonProperty("button_text")]
        public string? ButtonText { get; set; }

        [JsonProperty("button_type")]
        public string? ButtonType { get; set; }

        [JsonProperty("country_code")]
        public string? CountryCode { get; set; }

        [JsonProperty("enable_messenger")]
        public bool? EnableMessenger { get; set; }

        [JsonProperty("gated_file")]
        public LeadGenThankYouPageGatedFile? GatedFile { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("lead_gen_use_case")]
        public string? LeadGenUseCase { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("website_url")]
        public string? WebsiteUrl { get; set; }

        public LeadGenThankYouPage()
        {
        }

    }
}
