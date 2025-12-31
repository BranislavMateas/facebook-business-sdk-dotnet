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
    public class AdRuleTrigger : APINode
    {
        [JsonProperty("field")]
        public string? Field { get; set; }

        [JsonProperty("operator")]
        public Operator? Operator { get; set; }

        [JsonProperty("type")]
        public Type? Type { get; set; }

        [JsonProperty("value")]
        public Object? Value { get; set; }

        public AdRuleTrigger()
        {
        }

        public class Operator
        {
            public const string All = "ALL";
            public const string Any = "ANY";
            public const string Contain = "CONTAIN";
            public const string Equal = "EQUAL";
            public const string GreaterThan = "GREATER_THAN";
            public const string In = "IN";
            public const string InRange = "IN_RANGE";
            public const string LessThan = "LESS_THAN";
            public const string None = "NONE";
            public const string NotContain = "NOT_CONTAIN";
            public const string NotEqual = "NOT_EQUAL";
            public const string NotIn = "NOT_IN";
            public const string NotInRange = "NOT_IN_RANGE";
        }

        public class Type
        {
            public const string DeliveryInsightsChange = "DELIVERY_INSIGHTS_CHANGE";
            public const string MetadataCreation = "METADATA_CREATION";
            public const string MetadataUpdate = "METADATA_UPDATE";
            public const string StatsChange = "STATS_CHANGE";
            public const string StatsMilestone = "STATS_MILESTONE";
        }

    }
}
