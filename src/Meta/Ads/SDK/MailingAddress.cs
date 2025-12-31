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
    public class MailingAddress : APINode
    {
        [JsonProperty("city")]
        public string? City { get; set; }

        [JsonProperty("city_page")]
        public Page? CityPage { get; set; }

        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("postal_code")]
        public string? PostalCode { get; set; }

        [JsonProperty("region")]
        public string? Region { get; set; }

        [JsonProperty("street1")]
        public string? Street1 { get; set; }

        [JsonProperty("street2")]
        public string? Street2 { get; set; }

        public MailingAddress()
        {
        }

        public MailingAddress(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
