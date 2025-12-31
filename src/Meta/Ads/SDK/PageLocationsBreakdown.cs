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
    public class PageLocationsBreakdown : APINode
    {
        [JsonProperty("location_id")]
        public string? LocationId { get; set; }

        [JsonProperty("location_name")]
        public string? LocationName { get; set; }

        [JsonProperty("location_type")]
        public string? LocationType { get; set; }

        [JsonProperty("num_pages")]
        public long? NumPages { get; set; }

        [JsonProperty("num_pages_eligible_for_store_visit_reporting")]
        public long? NumPagesEligibleForStoreVisitReporting { get; set; }

        [JsonProperty("num_unpublished_or_closed_pages")]
        public long? NumUnpublishedOrClosedPages { get; set; }

        [JsonProperty("parent_country_code")]
        public string? ParentCountryCode { get; set; }

        [JsonProperty("parent_region_id")]
        public long? ParentRegionId { get; set; }

        [JsonProperty("parent_region_name")]
        public string? ParentRegionName { get; set; }

        public PageLocationsBreakdown()
        {
        }

    }
}
