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
    public class AdCreativeLinkDataCallToActionValue : APINode
    {
        [JsonProperty("android_url")]
        public string? AndroidUrl { get; set; }

        [JsonProperty("app_destination")]
        public string? AppDestination { get; set; }

        [JsonProperty("app_link")]
        public string? AppLink { get; set; }

        [JsonProperty("application")]
        public string? Application { get; set; }

        [JsonProperty("event_id")]
        public string? EventId { get; set; }

        [JsonProperty("ios_url")]
        public string? IosUrl { get; set; }

        [JsonProperty("land_on_whatsapp_catalog")]
        public long? LandOnWhatsappCatalog { get; set; }

        [JsonProperty("land_on_whatsapp_profile")]
        public long? LandOnWhatsappProfile { get; set; }

        [JsonProperty("lead_gen_form_id")]
        public string? LeadGenFormId { get; set; }

        [JsonProperty("link")]
        public string? Link { get; set; }

        [JsonProperty("link_caption")]
        public string? LinkCaption { get; set; }

        [JsonProperty("link_format")]
        public string? LinkFormat { get; set; }

        [JsonProperty("object_store_urls")]
        public List<string>? ObjectStoreUrls { get; set; }

        [JsonProperty("page")]
        public string? Page { get; set; }

        [JsonProperty("product_link")]
        public string? ProductLink { get; set; }

        [JsonProperty("whatsapp_number")]
        public string? WhatsappNumber { get; set; }

        public AdCreativeLinkDataCallToActionValue()
        {
        }

    }
}
