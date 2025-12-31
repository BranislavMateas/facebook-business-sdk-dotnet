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
    public class ExtendedCreditApplication : APINode
    {
        [JsonProperty("billing_country")]
        public string? BillingCountry { get; set; }

        [JsonProperty("city")]
        public string? City { get; set; }

        [JsonProperty("cnpj")]
        public string? Cnpj { get; set; }

        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("display_currency")]
        public string? DisplayCurrency { get; set; }

        [JsonProperty("duns_number")]
        public string? DunsNumber { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("invoice_email_address")]
        public string? InvoiceEmailAddress { get; set; }

        [JsonProperty("is_umi")]
        public bool? IsUmi { get; set; }

        [JsonProperty("legal_entity_name")]
        public string? LegalEntityName { get; set; }

        [JsonProperty("original_online_limit")]
        public CurrencyAmount? OriginalOnlineLimit { get; set; }

        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }

        [JsonProperty("postal_code")]
        public string? PostalCode { get; set; }

        [JsonProperty("product_types")]
        public List<string>? ProductTypes { get; set; }

        [JsonProperty("proposed_credit_limit")]
        public CurrencyAmount? ProposedCreditLimit { get; set; }

        [JsonProperty("registration_number")]
        public string? RegistrationNumber { get; set; }

        [JsonProperty("run_id")]
        public string? RunId { get; set; }

        [JsonProperty("state")]
        public string? State { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("street1")]
        public string? Street1 { get; set; }

        [JsonProperty("street2")]
        public string? Street2 { get; set; }

        [JsonProperty("submitter")]
        public User? Submitter { get; set; }

        [JsonProperty("tax_exempt_status")]
        public string? TaxExemptStatus { get; set; }

        [JsonProperty("tax_id")]
        public string? TaxId { get; set; }

        [JsonProperty("terms")]
        public string? Terms { get; set; }

        public ExtendedCreditApplication()
        {
        }

        public ExtendedCreditApplication(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
