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
    public class CTWAWhatsAppNumbersInfo : APINode
    {
        [JsonProperty("can_manage_wa_flows")]
        public bool? CanManageWaFlows { get; set; }

        [JsonProperty("formatted_whatsapp_number")]
        public string? FormattedWhatsappNumber { get; set; }

        [JsonProperty("is_business_number")]
        public bool? IsBusinessNumber { get; set; }

        [JsonProperty("is_calling_enabled")]
        public bool? IsCallingEnabled { get; set; }

        [JsonProperty("number_country_prefix")]
        public string? NumberCountryPrefix { get; set; }

        [JsonProperty("page_whatsapp_number_id")]
        public string? PageWhatsappNumberId { get; set; }

        [JsonProperty("waba_id")]
        public string? WabaId { get; set; }

        [JsonProperty("whatsapp_number")]
        public string? WhatsappNumber { get; set; }

        [JsonProperty("whatsapp_smb_device")]
        public string? WhatsappSmbDevice { get; set; }

        public CTWAWhatsAppNumbersInfo()
        {
        }

    }
}
