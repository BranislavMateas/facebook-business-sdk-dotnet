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
    public class PartnerIntegrationLinked : APINode
    {
        [JsonProperty("ads_pixel")]
        public AdsPixel? AdsPixel { get; set; }

        [JsonProperty("application")]
        public Application? Application { get; set; }

        [JsonProperty("completed_integration_types")]
        public List<string>? CompletedIntegrationTypes { get; set; }

        [JsonProperty("external_business_connection_id")]
        public string? ExternalBusinessConnectionId { get; set; }

        [JsonProperty("external_id")]
        public string? ExternalId { get; set; }

        [JsonProperty("has_oauth_token")]
        public bool? HasOauthToken { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("mbe_app_id")]
        public string? MbeAppId { get; set; }

        [JsonProperty("mbe_asset_id")]
        public string? MbeAssetId { get; set; }

        [JsonProperty("mbe_external_business_id")]
        public string? MbeExternalBusinessId { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("offline_conversion_data_set")]
        public OfflineConversionDataSet? OfflineConversionDataSet { get; set; }

        [JsonProperty("page")]
        public Page? Page { get; set; }

        [JsonProperty("partner")]
        public string? Partner { get; set; }

        [JsonProperty("product_catalog")]
        public ProductCatalog? ProductCatalog { get; set; }

        [JsonProperty("setup_status")]
        public string? SetupStatus { get; set; }

        public PartnerIntegrationLinked()
        {
        }

        public PartnerIntegrationLinked(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
