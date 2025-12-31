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
    public class ExtendedCreditInvoiceGroup : APINode
    {
        [JsonProperty("auto_enroll")]
        public bool? AutoEnroll { get; set; }

        [JsonProperty("bill_to_address")]
        public CRMAddress? BillToAddress { get; set; }

        [JsonProperty("customer_po_number")]
        public string? CustomerPoNumber { get; set; }

        [JsonProperty("email")]
        public ExtendedCreditEmail? Email { get; set; }

        [JsonProperty("emails")]
        public List<string>? Emails { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("liable_address")]
        public CRMAddress? LiableAddress { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("sold_to_address")]
        public CRMAddress? SoldToAddress { get; set; }

        public ExtendedCreditInvoiceGroup()
        {
        }

        public ExtendedCreditInvoiceGroup(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
