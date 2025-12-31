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
    public class AdsNamingTemplate : APINode
    {
        [JsonProperty("api_fields")]
        public List<List<Dictionary<string, List<Dictionary<string, string>>>>>? ApiFields { get; set; }

        [JsonProperty("api_version")]
        public string? ApiVersion { get; set; }

        [JsonProperty("field_order")]
        public List<string>? FieldOrder { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("level")]
        public Level? Level { get; set; }

        [JsonProperty("separator")]
        public string? Separator { get; set; }

        [JsonProperty("template_version")]
        public string? TemplateVersion { get; set; }

        [JsonProperty("user_defined_fields")]
        public List<List<Dictionary<string, List<string>>>>? UserDefinedFields { get; set; }

        [JsonProperty("value_separator")]
        public string? ValueSeparator { get; set; }

        public AdsNamingTemplate()
        {
        }

        public AdsNamingTemplate(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Level
        {
            public const string Adgroup = "ADGROUP";
            public const string AdAccount = "AD_ACCOUNT";
            public const string Campaign = "CAMPAIGN";
            public const string CampaignGroup = "CAMPAIGN_GROUP";
            public const string Opportunities = "OPPORTUNITIES";
            public const string PrivacyInfoCenter = "PRIVACY_INFO_CENTER";
            public const string Product = "PRODUCT";
            public const string Topline = "TOPLINE";
            public const string UniqueAdcreative = "UNIQUE_ADCREATIVE";
        }

    }
}
