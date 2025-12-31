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
    public class CRMAddress : APINode
    {
        [JsonProperty("city")]
        public string? City { get; set; }

        [JsonProperty("cnpj_tax_id")]
        public string? CnpjTaxId { get; set; }

        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("postal_code")]
        public string? PostalCode { get; set; }

        [JsonProperty("registration_label")]
        public string? RegistrationLabel { get; set; }

        [JsonProperty("registration_number")]
        public string? RegistrationNumber { get; set; }

        [JsonProperty("state")]
        public string? State { get; set; }

        [JsonProperty("street1")]
        public string? Street1 { get; set; }

        [JsonProperty("street2")]
        public string? Street2 { get; set; }

        [JsonProperty("street3")]
        public string? Street3 { get; set; }

        [JsonProperty("street4")]
        public string? Street4 { get; set; }

        [JsonProperty("validation_status")]
        public string? ValidationStatus { get; set; }

        [JsonProperty("vat_tax_id")]
        public string? VatTaxId { get; set; }

        public CRMAddress()
        {
        }

        public CRMAddress(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
