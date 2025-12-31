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
    public class BusinessFranchiseConfig : APINode
    {
        [JsonProperty("active_partner_count")]
        public long? ActivePartnerCount { get; set; }

        [JsonProperty("agency_business")]
        public Business? AgencyBusiness { get; set; }

        [JsonProperty("agency_business_asset_group")]
        public BusinessAssetGroup? AgencyBusinessAssetGroup { get; set; }

        [JsonProperty("brand_name")]
        public string? BrandName { get; set; }

        [JsonProperty("business")]
        public Business? Business { get; set; }

        [JsonProperty("business_vertical")]
        public string? BusinessVertical { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("partner_count")]
        public long? PartnerCount { get; set; }

        [JsonProperty("pending_agency_business")]
        public string? PendingAgencyBusiness { get; set; }

        [JsonProperty("program_count")]
        public long? ProgramCount { get; set; }

        [JsonProperty("shared_business_asset_group")]
        public BusinessAssetGroup? SharedBusinessAssetGroup { get; set; }

        [JsonProperty("shared_creative_folder_count")]
        public long? SharedCreativeFolderCount { get; set; }

        [JsonProperty("shared_custom_audience_count")]
        public long? SharedCustomAudienceCount { get; set; }

        public BusinessFranchiseConfig()
        {
        }

        public BusinessFranchiseConfig(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
