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
    public class AdStudyObjective : APINode
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("is_primary")]
        public bool? IsPrimary { get; set; }

        [JsonProperty("last_updated_results")]
        public string? LastUpdatedResults { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("results")]
        public List<string>? Results { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        public AdStudyObjective()
        {
        }

        public AdStudyObjective(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

        public class Type
        {
            public const string Brand = "BRAND";
            public const string Brandlift = "BRANDLIFT";
            public const string Conversions = "CONVERSIONS";
            public const string Ftl = "FTL";
            public const string Mae = "MAE";
            public const string Mai = "MAI";
            public const string MpcConversion = "MPC_CONVERSION";
            public const string Nonsales = "NONSALES";
            public const string Partner = "PARTNER";
            public const string Sales = "SALES";
            public const string Telco = "TELCO";
        }

        public class Breakdowns
        {
            public const string Age = "age";
            public const string CellId = "cell_id";
            public const string Country = "country";
            public const string Gender = "gender";
        }

    }
}
