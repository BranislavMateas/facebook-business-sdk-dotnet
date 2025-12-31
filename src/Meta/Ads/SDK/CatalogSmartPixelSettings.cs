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
    public class CatalogSmartPixelSettings : APINode
    {
        [JsonProperty("allowed_domains")]
        public List<string>? AllowedDomains { get; set; }

        [JsonProperty("available_property_filters")]
        public List<string>? AvailablePropertyFilters { get; set; }

        [JsonProperty("catalog")]
        public ProductCatalog? Catalog { get; set; }

        [JsonProperty("cbb_custom_override_filters")]
        public List<Object>? CbbCustomOverrideFilters { get; set; }

        [JsonProperty("cbb_default_filter")]
        public List<Dictionary<string, List<string>>>? CbbDefaultFilter { get; set; }

        [JsonProperty("defaults")]
        public List<Dictionary<string, string>>? Defaults { get; set; }

        [JsonProperty("filters")]
        public List<Dictionary<string, List<string>>>? Filters { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_cbb_enabled")]
        public bool? IsCbbEnabled { get; set; }

        [JsonProperty("is_create_enabled")]
        public bool? IsCreateEnabled { get; set; }

        [JsonProperty("is_delete_enabled")]
        public bool? IsDeleteEnabled { get; set; }

        [JsonProperty("is_update_enabled")]
        public bool? IsUpdateEnabled { get; set; }

        [JsonProperty("microdata_format_precedence")]
        public List<string>? MicrodataFormatPrecedence { get; set; }

        [JsonProperty("pixel")]
        public AdsPixel? Pixel { get; set; }

        [JsonProperty("property_filter")]
        public List<string>? PropertyFilter { get; set; }

        [JsonProperty("trusted_domains")]
        public List<string>? TrustedDomains { get; set; }

        public CatalogSmartPixelSettings()
        {
        }

        public CatalogSmartPixelSettings(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
