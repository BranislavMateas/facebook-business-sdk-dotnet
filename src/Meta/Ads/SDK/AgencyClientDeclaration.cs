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
    public class AgencyClientDeclaration : APINode
    {
        [JsonProperty("agency_representing_client")]
        public long? AgencyRepresentingClient { get; set; }

        [JsonProperty("client_based_in_france")]
        public long? ClientBasedInFrance { get; set; }

        [JsonProperty("client_city")]
        public string? ClientCity { get; set; }

        [JsonProperty("client_country_code")]
        public string? ClientCountryCode { get; set; }

        [JsonProperty("client_email_address")]
        public string? ClientEmailAddress { get; set; }

        [JsonProperty("client_name")]
        public string? ClientName { get; set; }

        [JsonProperty("client_postal_code")]
        public string? ClientPostalCode { get; set; }

        [JsonProperty("client_province")]
        public string? ClientProvince { get; set; }

        [JsonProperty("client_street")]
        public string? ClientStreet { get; set; }

        [JsonProperty("client_street2")]
        public string? ClientStreet2 { get; set; }

        [JsonProperty("has_written_mandate_from_advertiser")]
        public long? HasWrittenMandateFromAdvertiser { get; set; }

        [JsonProperty("is_client_paying_invoices")]
        public long? IsClientPayingInvoices { get; set; }

        public AgencyClientDeclaration()
        {
        }

    }
}
