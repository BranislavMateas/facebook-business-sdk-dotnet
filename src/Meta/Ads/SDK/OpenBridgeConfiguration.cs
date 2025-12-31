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
    public class OpenBridgeConfiguration : APINode
    {
        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("blocked_event_types")]
        public List<string>? BlockedEventTypes { get; set; }

        [JsonProperty("blocked_websites")]
        public List<string>? BlockedWebsites { get; set; }

        [JsonProperty("browser_agent")]
        public List<string>? BrowserAgent { get; set; }

        [JsonProperty("cloud_provider")]
        public string? CloudProvider { get; set; }

        [JsonProperty("cloud_region")]
        public string? CloudRegion { get; set; }

        [JsonProperty("destination_id")]
        public string? DestinationId { get; set; }

        [JsonProperty("endpoint")]
        public string? Endpoint { get; set; }

        [JsonProperty("event_enrichment_state")]
        public string? EventEnrichmentState { get; set; }

        [JsonProperty("fallback_domain")]
        public string? FallbackDomain { get; set; }

        [JsonProperty("first_party_domain")]
        public string? FirstPartyDomain { get; set; }

        [JsonProperty("host_business_id")]
        public string? HostBusinessId { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("instance_id")]
        public string? InstanceId { get; set; }

        [JsonProperty("instance_version")]
        public string? InstanceVersion { get; set; }

        [JsonProperty("is_sgw_instance")]
        public bool? IsSgwInstance { get; set; }

        [JsonProperty("is_sgw_pixel_from_meta_pixel")]
        public bool? IsSgwPixelFromMetaPixel { get; set; }

        [JsonProperty("partner_name")]
        public string? PartnerName { get; set; }

        [JsonProperty("pixel_id")]
        public string? PixelId { get; set; }

        [JsonProperty("sgw_account_id")]
        public string? SgwAccountId { get; set; }

        [JsonProperty("sgw_instance_url")]
        public string? SgwInstanceUrl { get; set; }

        [JsonProperty("sgw_pixel_id")]
        public string? SgwPixelId { get; set; }

        public OpenBridgeConfiguration()
        {
        }

        public OpenBridgeConfiguration(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class EventEnrichmentState
        {
            public const string No = "NO";
            public const string NotInitialized = "NOT_INITIALIZED";
            public const string Yes = "YES";
        }

        public async Task<OpenBridgeConfiguration> CreateAsync(string parentId, Dictionary<string, object>? fields = null, Dictionary<string, object>? parameters = null)
        {
            var endpoint = "openbridge_configurations";
            return await ((Business)APINode.FromId(parentId, typeof(Business), this.Context)).CreateOpenBridgeConfigurationAsync(fields, parameters);
        }

    }
}
