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
    public class ImageReferenceMatch : APINode
    {
        [JsonProperty("conflict_status")]
        public string? ConflictStatus { get; set; }

        [JsonProperty("conflicting_countries")]
        public List<string>? ConflictingCountries { get; set; }

        [JsonProperty("country_resolution_history")]
        public List<Dictionary<string, List<Object>>>? CountryResolutionHistory { get; set; }

        [JsonProperty("creation_time")]
        public string? CreationTime { get; set; }

        [JsonProperty("current_conflict_resolved_countries")]
        public List<Dictionary<string, Object>>? CurrentConflictResolvedCountries { get; set; }

        [JsonProperty("displayed_match_state")]
        public string? DisplayedMatchState { get; set; }

        [JsonProperty("dispute_form_data_entries_with_translations")]
        public List<Object>? DisputeFormDataEntriesWithTranslations { get; set; }

        [JsonProperty("expiration_time")]
        public string? ExpirationTime { get; set; }

        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("match_state")]
        public string? MatchState { get; set; }

        [JsonProperty("matched_reference_copyright")]
        public ImageCopyright? MatchedReferenceCopyright { get; set; }

        [JsonProperty("matched_reference_owner")]
        public Profile? MatchedReferenceOwner { get; set; }

        [JsonProperty("modification_history")]
        public List<Object>? ModificationHistory { get; set; }

        [JsonProperty("reference_copyright")]
        public ImageCopyright? ReferenceCopyright { get; set; }

        [JsonProperty("reference_owner")]
        public Profile? ReferenceOwner { get; set; }

        [JsonProperty("rejection_form_data_entries_with_translations")]
        public List<Object>? RejectionFormDataEntriesWithTranslations { get; set; }

        [JsonProperty("resolution_reason")]
        public string? ResolutionReason { get; set; }

        [JsonProperty("update_time")]
        public string? UpdateTime { get; set; }

        public ImageReferenceMatch()
        {
        }

        public ImageReferenceMatch(string id, APIContext context)
        {
            this.Id = id;
            this.Context = context;
        }

    }
}
