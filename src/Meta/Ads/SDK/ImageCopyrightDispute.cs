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
    public class ImageCopyrightDispute : APINode
    {
        [JsonProperty("appeal_form_data")]
        public string? AppealFormData { get; set; }

        [JsonProperty("dispute_form_data")]
        public string? DisputeFormData { get; set; }

        [JsonProperty("expiration_time")]
        public string? ExpirationTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("match_id")]
        public string? MatchId { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("time_appealed")]
        public string? TimeAppealed { get; set; }

        [JsonProperty("time_created")]
        public string? TimeCreated { get; set; }

        [JsonProperty("time_updated")]
        public string? TimeUpdated { get; set; }

        public ImageCopyrightDispute()
        {
        }

        public ImageCopyrightDispute(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
